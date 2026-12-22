using System.Collections.Generic;
using TaleWorlds.Library;

namespace DellarteDellaGuerra.Integration.SiegeTactics.Mission;

/// <summary>
/// Measures the walkable wall walk around a point from the scene's navmesh, on a half-metre grid:
/// the faces within a radius of it and within a drop of its height, ladder faces left out.
/// </summary>
public class WallSpace
{
    private const float Step = 0.5f;

    public float SquareMetresAround(TaleWorlds.Engine.Scene scene, Vec3 centre, float radius, float drop, ICollection<int> ladderFaceGroups)
    {
        var points = 0;

        for (var x = -radius; x <= radius; x += Step)
        {
            for (var y = -radius; y <= radius; y += Step)
            {
                if (x * x + y * y <= radius * radius && IsWalkable(scene, new Vec3(centre.x + x, centre.y + y, centre.z), drop, ladderFaceGroups))
                {
                    points++;
                }
            }
        }

        return points * Step * Step;
    }

    /// <summary>
    /// The stretch of wall walk through a point along a direction, as far as reach either way: its
    /// middle and its length. A break in the walk longer than bridgedGap ends it.
    /// </summary>
    public (Vec3 Middle, float Length) StretchAlong(TaleWorlds.Engine.Scene scene, Vec3 point, Vec2 along, float reach, float drop,
        ICollection<int> ladderFaceGroups, float bridgedGap)
    {
        var ahead = ReachAlong(scene, point, along, reach, drop, ladderFaceGroups, bridgedGap);
        var behind = ReachAlong(scene, point, -along, reach, drop, ladderFaceGroups, bridgedGap);
        var middle = point + (along * ((ahead - behind) / 2f)).ToVec3();

        return (middle, ahead + behind);
    }

    /// <summary>How far the wall walk runs on from a point in a direction, up to reach.</summary>
    public float ReachAlong(TaleWorlds.Engine.Scene scene, Vec3 point, Vec2 along, float reach, float drop, ICollection<int> ladderFaceGroups,
        float bridgedGap = 0f)
    {
        var distance = 0f;
        var walked = 0f;

        // A gap no longer than bridgedGap, such as a tower door, does not end the walk.
        while (walked + Step <= reach)
        {
            walked += Step;

            if (IsWalkable(scene, point + (along * walked).ToVec3(), drop, ladderFaceGroups))
            {
                distance = walked;
            }
            else if (walked - distance > bridgedGap)
            {
                break;
            }
        }

        return distance;
    }

    private static bool IsWalkable(TaleWorlds.Engine.Scene scene, Vec3 point, float drop, ICollection<int> ladderFaceGroups)
    {
        var record = PathFaceRecord.NullFaceRecord;
        scene.GetNavMeshFaceIndex(ref record, point, true);

        if (!record.IsValid() || ladderFaceGroups.Contains(record.FaceGroupIndex))
        {
            return false;
        }

        var faceCentre = Vec3.Zero;
        scene.GetNavMeshCenterPosition(record.FaceIndex, ref faceCentre);

        return MathF.Abs(faceCentre.z - point.z) <= drop;
    }
}

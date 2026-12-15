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

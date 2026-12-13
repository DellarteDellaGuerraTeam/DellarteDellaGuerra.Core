using System;
using System.Collections.Generic;
using System.Reflection;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.Integration.SiegeTactics.Mission;

/// <summary>
/// The point on a breached wall's outside rubble: the middle of its over-debris-outside navmesh
/// faces, which the breach enables. A breached wall's MiddleFrame lies inside the walls (at Eilan
/// Donan both on inside faces, z 12-19), so a man sent there takes whichever breach is the cheaper
/// way in; from the outside rubble his own breach is the way in. Falls back to the MiddleFrame on
/// a wall with no such faces.
/// </summary>
public class BreachOutsideRubble
{
    private static readonly FieldInfo OverDebrisOutsideField =
        typeof(WallSegment).GetField("_overDebrisOutsideNavmeshID", BindingFlags.Instance | BindingFlags.NonPublic)!;

    private readonly Dictionary<WallSegment, WorldPosition> _rubbleOfWall = new();

    public WorldPosition Of(WallSegment wall)
    {
        if (!_rubbleOfWall.TryGetValue(wall, out var rubble))
        {
            rubble = Find(wall);
            _rubbleOfWall[wall] = rubble;
        }

        return rubble;
    }

    private static WorldPosition Find(WallSegment wall)
    {
        var faceGroup = (int)OverDebrisOutsideField.GetValue(wall);
        var scene = TaleWorlds.MountAndBlade.Mission.Current.Scene;
        var sum = Vec3.Zero;
        var count = 0;

        for (var face = 0; faceGroup > 0 && face < scene.GetNavMeshFaceCount(); face++)
        {
            if (scene.GetNavMeshPathFaceRecord(face).FaceGroupIndex != faceGroup)
            {
                continue;
            }

            var centre = Vec3.Zero;
            scene.GetNavMeshCenterPosition(face, ref centre);
            sum += centre;
            count++;
        }

        return count == 0 ? wall.MiddleFrame.Origin : new WorldPosition(scene, UIntPtr.Zero, sum / count, false);
    }
}

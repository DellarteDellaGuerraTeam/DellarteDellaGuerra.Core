using System.Collections.Generic;
using System.Linq;
using DellarteDellaGuerra.Domain.SiegeTactics;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.Integration.SiegeTactics.Mission;

/// <summary>
/// Where each siege ladder meets the wall walk: the point its lean (see LadderLean) reaches the walk
/// height of the wall it targets, at that height. The highest centre of its navmesh faces, used before,
/// lay 5 m below the walk at Framlingham's L203, whose face runs the ladder's whole length.
/// </summary>
public class LadderTops
{
    private readonly LadderLean _ladderLean = new();

    public Dictionary<string, Vec3> Of(TaleWorlds.MountAndBlade.Mission mission)
    {
        var faceCentres = new LadderFaceCentres(mission.Scene);
        var tops = new Dictionary<string, Vec3>();

        foreach (var ladder in mission.ActiveMissionObjects.OfType<SiegeLadder>().Where(ladder => ladder.OnWallNavMeshId > 0))
        {
            var top = TopOf(ladder, faceCentres);

            if (top != null)
            {
                tops[$"{ladder.WeaponSide}#{ladder.OnWallNavMeshId}"] = top.Value;
            }
        }

        return tops;
    }

    /// <summary>The ladder's top on the walk, or null for a ladder aimed at no wall.</summary>
    public Vec3? TopOf(SiegeLadder ladder, LadderFaceCentres faceCentres)
    {
        if (ladder.TargetCastlePosition is not WallSegment wall)
        {
            return null;
        }

        var walk = wall.MiddleFrame.Origin.GetGroundVec3();
        var foot = ladder.GameEntity.GlobalPosition;
        var lean = _ladderLean.Lean((foot.x, foot.y, foot.z), faceCentres.Of(ladder.OnWallNavMeshId), walk.z);

        return lean == null ? walk : new Vec3(lean.Value.Top.X, lean.Value.Top.Y, walk.z);
    }
}

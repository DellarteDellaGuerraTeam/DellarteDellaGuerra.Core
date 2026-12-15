using System;
using System.Collections.Generic;
using System.Linq;
using DellarteDellaGuerra.Domain.SiegeTactics;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.Integration.SiegeTactics.Mission;

/// <summary>
/// The ground around one raised ladder: the wall walk it leads to, which way is in (the way the
/// ladder leans, see LadderLean), and the waiting places in arcs round its base (see
/// LadderQueueRule) where men stand until their turn to climb.
/// </summary>
public class LadderApproach
{
    // Enough places for a whole lane formation at one ladder.
    private const int PlaceCount = 600;

    // How far out past the base the climbers gather, clear of the ladder itself.
    private const float FootPlacePastBase = 1.5f;

    // How far in past the ladder's top the climbers make for, on the wall walk.
    private const float PastLadderTop = 2f;

    // A man this close below the wall walk's height and this near the ladder's top is up.
    private const float TopHeightMetres = 1.5f;
    private const float OffTheGroundMetres = 0.5f;
    private const float TopReachMetres = 4f;

    // A waiting place this far above or below the ladder's base is on the wall or down a ditch.
    private const float PlaceHeightMetres = 3f;

    // A waiting place reached only round a moat or a rock would park its man far from the ladder.
    private const float DetourFactor = 1.5f;
    private const float DetourMetres = 4f;

    private readonly LadderStormRule _ladderStormRule;
    private readonly IReadOnlyList<Vec2> _otherFeet;
    private readonly IReadOnlyList<int> _ladderFaces;
    private readonly Dictionary<int, WorldPosition?> _placeOnGround = new();
    private readonly float _footHeight;
    private readonly float _walkHeight;

    public LadderApproach(SiegeLadder ladder, WallSegment wall, IReadOnlyList<SiegeLadder> laneLadders, LadderLean ladderLean,
        LadderFaceCentres ladderFaceCentres, LadderStormRule ladderStormRule, LadderQueueRule ladderQueueRule)
    {
        Ladder = ladder;
        _ladderStormRule = ladderStormRule;
        _walkHeight = wall.MiddleFrame.Origin.GetGroundVec3().z;

        var foot = ladder.GameEntity.GlobalPosition;
        var ladderPosition = foot.AsVec2;
        var lean = ladderLean.Lean((foot.x, foot.y, foot.z), ladderFaceCentres.Of(ladder.OnWallNavMeshId), _walkHeight);

        if (lean != null)
        {
            // The ladder's top, where it meets the walk height: the wall's outer edge at this ladder.
            Inward = new Vec2(lean.Value.Inward.X, lean.Value.Inward.Y);
            WallTop = OnWall(new Vec2(lean.Value.Top.X, lean.Value.Top.Y));
        }
        else
        {
            // The wall frame faces one way or the other; the defenders wait inside, which settles it.
            WallTop = wall.MiddleFrame.Origin;
            var forward = wall.MiddleFrame.Rotation.f.AsVec2.Normalized();
            Inward = (wall.DefenseWaitFrame.Origin.AsVec2 - WallTop.AsVec2).DotProduct(forward) >= 0f ? forward : -forward;
        }

        var top = WallTop.AsVec2;
        var alongWallFromLadder = ladderPosition - Inward * (ladderPosition - top).DotProduct(Inward);
        Foot = ladderPosition;
        _footHeight = foot.z;
        FootPlace = AtFootHeight(ladderPosition - Inward * FootPlacePastBase);

        // The wall walk just in from this ladder's top. Two ladders share their wall's middle, and
        // climbers all sent there took Brough's L213, leaving L212 idle.
        ClimbTarget = OnWall(lean != null ? alongWallFromLadder + Inward * PastLadderTop : alongWallFromLadder);

        _otherFeet = laneLadders.Where(other => other != ladder).Select(other => other.GameEntity.GlobalPosition.AsVec2).ToList();
        _ladderFaces = TaleWorlds.MountAndBlade.Mission.Current.ActiveMissionObjects.OfType<SiegeLadder>()
            .Select(each => each.OnWallNavMeshId)
            .ToList();
        Places = ladderQueueRule.ArcPlaces((Foot.x, Foot.y), (-Inward.x, -Inward.y), PlaceCount);
    }

    public SiegeLadder Ladder { get; }

    public WorldPosition WallTop { get; }

    public WorldPosition ClimbTarget { get; }

    public Vec2 Inward { get; }

    public Vec2 Foot { get; }

    /// <summary>Where a climber goes first: just out from the ladder's base.</summary>
    public WorldPosition FootPlace { get; }

    /// <summary>The waiting places round the base, nearest first (see LadderQueueRule).</summary>
    public IReadOnlyList<(float X, float Y, int Arc)> Places { get; }

    /// <summary>
    /// Whether a man stands at this ladder's top: at the wall walk's height, near where the ladder
    /// meets it. The landing at a ladder's top is the ladder's own face group, not an inside one:
    /// Coventry's climbers held to the wall walk stood still on it for 50 s, blocking the ladder.
    /// </summary>
    public bool IsAtTheTop(Agent agent)
    {
        return agent.Position.z >= _walkHeight - TopHeightMetres && agent.Position.AsVec2.Distance(WallTop.AsVec2) <= TopReachMetres;
    }

    /// <summary>
    /// Whether a man is on the ladder itself: on its face, off the ground and not yet at the top.
    /// </summary>
    public bool IsOnTheLadder(Agent agent)
    {
        return agent.GetCurrentNavigationFaceId() == Ladder.OnWallNavMeshId && MetresAboveFoot(agent) > OffTheGroundMetres &&
               !IsAtTheTop(agent);
    }

    public float MetresToFoot(Agent agent)
    {
        return agent.Position.AsVec2.Distance(Foot);
    }

    public float MetresAboveFoot(Agent agent)
    {
        return agent.Position.z - _footHeight;
    }

    /// <summary>
    /// Waiting place number <paramref name="place"/> on the ground, or null when a man cannot stand
    /// there: off the navmesh, on the wall or a ladder, nearer another of the lane's ladders, or
    /// reached only by a detour. Each place is looked at once, the first time it is wanted.
    /// </summary>
    public WorldPosition? PlaceOnGround(int place)
    {
        if (!_placeOnGround.TryGetValue(place, out var position))
        {
            position = FindGround(place);
            _placeOnGround[place] = position;
        }

        return position;
    }

    private WorldPosition? FindGround(int place)
    {
        var spot = new Vec2(Places[place].X, Places[place].Y);

        if (_otherFeet.Any(other => other.Distance(spot) < Foot.Distance(spot)))
        {
            return null;
        }

        var scene = TaleWorlds.MountAndBlade.Mission.Current.Scene;
        var height = scene.GetGroundHeightAtPosition(new Vec3(spot, _footHeight + PlaceHeightMetres));

        if (Math.Abs(height - _footHeight) > PlaceHeightMetres)
        {
            return null;
        }

        var ground = new WorldPosition(scene, UIntPtr.Zero, new Vec3(spot, height), false);
        var navMesh = ground.GetNavMesh();

        if (navMesh == UIntPtr.Zero)
        {
            return null;
        }

        var faceGroup = scene.GetPathFaceRecordFromNavMeshFacePointer(navMesh).FaceGroupIndex;

        if (_ladderStormRule.IsInside(faceGroup) || _ladderFaces.Contains(faceGroup))
        {
            return null;
        }

        var start = FootPlace;
        var straight = Foot.Distance(spot);

        return scene.GetPathDistanceBetweenPositions(ref start, ref ground, 0.1f, out var path) &&
               path <= straight * DetourFactor + DetourMetres
            ? ground
            : null;
    }

    private WorldPosition OnWall(Vec2 place)
    {
        var scene = TaleWorlds.MountAndBlade.Mission.Current.Scene;
        return new WorldPosition(scene, UIntPtr.Zero, new Vec3(place, _walkHeight), false);
    }

    // At the ladder's own height, not the ground height found there: Carisbrooke's left feet stand at
    // z34, and climbers sent to the ground height stopped at z28 to z30, 5 to 10 m short of them.
    private WorldPosition AtFootHeight(Vec2 place)
    {
        var scene = TaleWorlds.MountAndBlade.Mission.Current.Scene;
        return new WorldPosition(scene, UIntPtr.Zero, new Vec3(place, _footHeight), false);
    }
}

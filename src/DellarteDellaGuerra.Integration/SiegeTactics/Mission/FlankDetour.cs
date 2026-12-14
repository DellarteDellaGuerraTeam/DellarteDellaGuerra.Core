using System;
using System.Collections.Generic;
using DellarteDellaGuerra.Domain.SiegeTactics;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.Integration.SiegeTactics.Mission;

/// <summary>
/// A place inside the walls for a flank party to go by when its goal's shortest walk runs through
/// the fight (FlankPartyRule.WaypointsAround). The waypoints are tried a few per check, so the path
/// searches are spread over several checks instead of falling on one frame.
/// </summary>
public class FlankDetour
{
    private const int WaypointsPerCheck = 12;

    private readonly FlankPartyRule _flankPartyRule;
    private readonly LadderStormRule _ladderStormRule;

    private IReadOnlyList<(float X, float Y)> _waypoints = Array.Empty<(float X, float Y)>();
    private Vec3 _goal;
    private int _next;

    public FlankDetour(FlankPartyRule flankPartyRule, LadderStormRule ladderStormRule)
    {
        _flankPartyRule = flankPartyRule;
        _ladderStormRule = ladderStormRule;
    }

    public void Reset()
    {
        _waypoints = Array.Empty<(float X, float Y)>();
    }

    /// <summary>
    /// The next waypoint whose two legs go round the fight, or null when this check found none. The
    /// search starts over once every waypoint has been tried or the goal moves.
    /// </summary>
    public Vec3? Find(Agent rear, Agent front, Vec3 goal)
    {
        if (_waypoints.Count == 0 || _next >= _waypoints.Count || goal.DistanceSquared(_goal) > 1f)
        {
            _waypoints = _flankPartyRule.WaypointsAround(goal.x, goal.y);
            _goal = goal;
            _next = 0;
        }

        var scene = TaleWorlds.MountAndBlade.Mission.Current.Scene;
        var goalPosition = new WorldPosition(scene, UIntPtr.Zero, goal, false);
        var rearPosition = rear.GetWorldPosition();
        var frontPosition = front.GetWorldPosition();
        var toFront = Path(rearPosition, frontPosition);
        var frontToGoal = Path(frontPosition, goalPosition);
        var last = Math.Min(_next + WaypointsPerCheck, _waypoints.Count);

        for (; _next < last; _next++)
        {
            if (Inside(new Vec3(_waypoints[_next].X, _waypoints[_next].Y, goal.z)) is not { } waypoint)
            {
                continue;
            }

            var toWaypoint = Path(rearPosition, waypoint);
            var frontToWaypoint = Path(frontPosition, waypoint);

            if (!_flankPartyRule.GoesAroundTheFight(toWaypoint, toFront, frontToWaypoint, canWalkBack: true) ||
                !_flankPartyRule.GoesAroundTheFight(Path(waypoint, goalPosition), frontToWaypoint, frontToGoal, canWalkBack: true) ||
                Path(waypoint, rearPosition) == float.MaxValue || Path(goalPosition, waypoint) == float.MaxValue)
            {
                continue;
            }

            _next++;
            return waypoint.GetGroundVec3();
        }

        return null;
    }

    // A waypoint on the navmesh inside the walls, never on the ground outside.
    private WorldPosition? Inside(Vec3 point)
    {
        var scene = TaleWorlds.MountAndBlade.Mission.Current.Scene;
        var position = new WorldPosition(scene, UIntPtr.Zero, point, false);
        var navMesh = position.GetNavMesh();

        if (navMesh == UIntPtr.Zero)
        {
            return null;
        }

        var faceGroup = scene.GetPathFaceRecordFromNavMeshFacePointer(navMesh).FaceGroupIndex;
        return _ladderStormRule.IsInside(faceGroup) ? position : null;
    }

    private static float Path(WorldPosition from, WorldPosition to)
    {
        return TaleWorlds.MountAndBlade.Mission.Current.Scene.GetPathDistanceBetweenPositions(ref from, ref to, 0.1f, out var distance)
            ? distance
            : float.MaxValue;
    }
}

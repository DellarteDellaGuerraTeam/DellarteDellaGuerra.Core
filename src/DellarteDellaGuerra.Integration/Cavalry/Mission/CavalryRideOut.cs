using DellarteDellaGuerra.Domain.Cavalry;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace DellarteDellaGuerra.Integration.Cavalry.Mission;

/// <summary>
/// Where a cavalry formation rides out of a charge to reform. The way out is chosen once, when the
/// ride-out starts: straight away from the target, or veering up to about 70 degrees, whichever reaches
/// furthest on walkable ground inside the mission boundary. It is then kept. Turning it again whenever
/// the target moves sent the reform point circling the target, and the riders after it, so they never
/// got clear.
///
/// The reform point keeps its distance from the target rather than its place on the map, so infantry
/// chasing the riders drags it along. Near the boundary it comes in along the same line instead.
///
/// The point must be on the navmesh as well as inside the boundary: vanilla swaps a navmeshless order
/// position for an alternate one near the formation, which stopped a 150 m ride-out dead at 90 m.
/// </summary>
public class CavalryRideOut
{
    private const float ThroughTargetDistance = 5f;
    private const float ReachStep = 10f;
    private const float MinimumReach = 40f;
    private const float StragglerAllowance = 20f;

    // Straight out first, then veering either way; never turned back past the target's flank.
    private static readonly float[] Turns = { 0f, 0.6f, -0.6f, 1.2f, -1.2f };

    private Vec2 _direction = Vec2.Invalid;
    private float _reach = CavalryChargeCycle.WithdrawDistance;

    public Vec2 Direction => _direction;

    /// <summary>How far the reform point currently is from the target.</summary>
    public float Reach => _reach;

    /// <summary>The chosen veer in radians, for the log.</summary>
    public float Turn { get; private set; }

    /// <summary>
    /// How far from the target a rider must be to count as out: the full run-up, or nearly the whole
    /// ride-out when the boundary cuts it short, so the formation is not left waiting for riders who
    /// cannot get any further.
    /// </summary>
    public float RunUpDistance => MathF.Min(CavalryChargeCycle.RunUpDistance, _reach - StragglerAllowance);

    // Ride out on the side the formation already stands, which after a pass is the far side and when
    // stuck in front is straight back out. A formation sitting on the target's centre has no such side,
    // so it rides on through along its charge.
    public void Choose(Vec2 formationPosition, WorldPosition targetPosition, Vec2 chargeDirection)
    {
        var away = formationPosition - targetPosition.AsVec2;
        var straight = away.Length > ThroughTargetDistance || !chargeDirection.IsValid
            ? away.Normalized()
            : chargeDirection;

        _reach = -1f;

        foreach (var turn in Turns)
        {
            var turned = straight;
            turned.RotateCCW(turn);
            var reach = ReachAlong(targetPosition, turned);

            if (reach > _reach)
            {
                _reach = reach;
                _direction = turned;
                Turn = turn;
            }
        }
    }

    public WorldPosition ReformPositionFrom(WorldPosition targetPosition)
    {
        _reach = ReachAlong(targetPosition, _direction);

        var reformPosition = targetPosition;
        reformPosition.SetVec2(targetPosition.AsVec2 + _direction * _reach);
        return reformPosition;
    }

    private static float ReachAlong(WorldPosition origin, Vec2 direction)
    {
        for (var reach = CavalryChargeCycle.WithdrawDistance; reach > MinimumReach; reach -= ReachStep)
        {
            if (IsReachable(origin, origin.AsVec2 + direction * reach))
            {
                return reach;
            }
        }

        return MinimumReach;
    }

    private static bool IsReachable(WorldPosition origin, Vec2 point)
    {
        if (!TaleWorlds.MountAndBlade.Mission.Current.IsPositionInsideBoundaries(point))
        {
            return false;
        }

        var position = origin;
        position.SetVec2(point);
        return position.GetNavMesh() != System.UIntPtr.Zero;
    }
}

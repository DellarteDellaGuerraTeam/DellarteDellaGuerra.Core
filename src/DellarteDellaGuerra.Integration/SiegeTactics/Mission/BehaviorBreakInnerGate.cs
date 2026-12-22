using System;
using System.Linq;
using DellarteDellaGuerra.Domain.Common.Logging.Port;
using DellarteDellaGuerra.Domain.SiegeTactics;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.Integration.SiegeTactics.Mission;

/// <summary>
/// Sends an attacker formation that the shut inner gate keeps out at that gate (see GateCourtRule).
/// Vanilla never does: BehaviorAssaultWalls only attacks gates from the gate lane, and a breach
/// formation only tries to open the inner gate from inside, which it cannot reach from the court.
/// The weight is 0 everywhere else, so the formation keeps its vanilla behaviour.
///
/// At the gate the weight has to beat BehaviorCharge, which the defenders massed behind it keep
/// pulling up: up to about 2, and 4 once it is the active behaviour. At Eilan Donan a flat 1 lost
/// to it with the gate at 343 of 1500 hp, and the formation stood at the gate for 260 s.
/// </summary>
public class BehaviorBreakInnerGate : BehaviorComponent
{
    // Above BehaviorCharge at its strongest, and BehaviorAssaultWalls' 0.75 once breached.
    private const float CourtWeight = 10f;

    // Paths are costly: a few per formation every couple of seconds is enough to follow a walk.
    private const float PathRefreshSeconds = 2f;

    // Distances along the gate axis, either side of the inner gate, that the paths are measured to.
    // Several, because a single point can fall on a patch with no path to it: at Eilan Donan the
    // point 4 m out did, while 2 m and 10 m out were reachable.
    private static readonly float[] GateSideOffsets = { 2f, 6f, 10f };

    // How much longer than the way to the gate a walk to its far side may be and still count as a way
    // round it. Any walk counted: once the ladder lanes were taken, the way round over Coventry's walls
    // was enough, and the gate-lane formation left the inner gate at 923 of 1000 hp (run 47).
    private const float WayRoundMetres = 40f;

    private readonly GateCourtRule _gateCourtRule;
    private readonly ILogger _logger;

    private bool _wasBreaking;
    private float _nextPathTime;
    private float _pathToCourtSide = float.MaxValue;
    private float _pathToInnerSide = float.MaxValue;

    public BehaviorBreakInnerGate(Formation formation, GateCourtRule gateCourtRule, ILogger logger)
        : base(formation)
    {
        _gateCourtRule = gateCourtRule;
        _logger = logger;
        BehaviorCoherence = 0f;
        CurrentOrder = MovementOrder.MovementOrderStop;
    }

    public override float NavmeshlessTargetPositionPenalty => 1f;

    public override void TickOccasionally()
    {
        CalculateCurrentOrder();
        Formation.SetMovementOrder(CurrentOrder);
        Formation.SetFacingOrder(FacingOrder.FacingOrderLookAtEnemy);
    }

    protected override void CalculateCurrentOrder()
    {
        var innerGate = InnerGateToBreak();

        CurrentOrder = innerGate == null
            ? MovementOrder.MovementOrderCharge
            : MovementOrder.MovementOrderAttackEntity(GameEntity.CreateFromWeakEntity(innerGate.GameEntity), surroundEntity: false);
    }

    protected override void OnBehaviorActivatedAux()
    {
        CalculateCurrentOrder();
        Formation.SetMovementOrder(CurrentOrder);
        Formation.SetArrangementOrder(ArrangementOrder.ArrangementOrderLine);
        Formation.SetFiringOrder(FiringOrder.FiringOrderFireAtWill);
    }

    protected override float GetAiWeight()
    {
        var isBreaking = InnerGateToBreak() != null;

        if (isBreaking != _wasBreaking)
        {
            _wasBreaking = isBreaking;
            LogChange(isBreaking);
        }

        return isBreaking ? CourtWeight : 0f;
    }

    private void LogChange(bool isBreaking)
    {
        var median = Formation.CachedMedianPosition.AsVec2;
        var innerGate = (Formation.Team?.TeamAI as TeamAISiegeComponent)?.InnerGate;
        var gateText = innerGate == null
            ? "none"
            : $"{innerGate.State} hp={innerGate.GameEntity.GetFirstScriptOfType<DestructableComponent>()?.HitPoint:F0} " +
              $"d={median.Distance(innerGate.GameEntity.GlobalPosition.AsVec2):F1}";

        _logger.Info($"[siege-ai] inner gate court {(isBreaking ? "entered" : "left")}: " +
                     $"{Formation.FormationIndex}[n={Formation.CountOfUnits}] side={Formation.AI.Side} " +
                     $"median=({median.x:F0},{median.y:F0}) pathOuter={PathText(_pathToCourtSide)} " +
                     $"pathInner={PathText(_pathToInnerSide)} active={Formation.AI.ActiveBehavior?.GetType().Name} " +
                     $"gate={gateText}");
    }

    private static string PathText(float path)
    {
        return path == float.MaxValue ? "none" : path.ToString("F1");
    }

    // The inner gate, when it is shut and standing and it is what keeps this formation out.
    private CastleGate? InnerGateToBreak()
    {
        if (Formation.Team?.TeamAI is not TeamAISiegeComponent siegeAi || Formation.CountOfUnits == 0)
        {
            return null;
        }

        var innerGate = siegeAi.InnerGate;
        var outerGate = siegeAi.OuterGate;

        if (innerGate == null || outerGate == null || innerGate.IsGateOpen || innerGate.IsDestroyed)
        {
            return null;
        }

        RefreshPaths(innerGate.GameEntity.GlobalPosition, outerGate.GameEntity.GlobalPosition);
        var lane = TeamAISiegeComponent.SiegeLanes?.FirstOrDefault(l => l.LaneSide == Formation.AI.Side);
        var shouldBreak = _gateCourtRule.ShouldBreakInnerGate(
            lane is { IsBreach: true }, lane is { HasGate: true }, outerGate.IsGateOpen || outerGate.IsDestroyed,
            _pathToCourtSide < float.MaxValue, HasAWayRound(), Formation.AI.ActiveBehavior == this);

        return shouldBreak ? innerGate : null;
    }

    private bool HasAWayRound()
    {
        return _pathToInnerSide < float.MaxValue && (_pathToCourtSide == float.MaxValue || _pathToInnerSide <= _pathToCourtSide + WayRoundMetres);
    }

    // Walking distances from the formation to either side of the inner gate; MaxValue when the
    // navmesh has no path there.
    private void RefreshPaths(Vec3 innerGate, Vec3 outerGate)
    {
        var now = TaleWorlds.MountAndBlade.Mission.Current.CurrentTime;

        if (now < _nextPathTime)
        {
            return;
        }

        _nextPathTime = now + PathRefreshSeconds;
        var start = NearestUnitTo(innerGate);

        if (start == null)
        {
            _pathToCourtSide = float.MaxValue;
            _pathToInnerSide = float.MaxValue;
            return;
        }

        var toOuter = (outerGate - innerGate).AsVec2.Normalized().ToVec3();
        var from = start.GetWorldPosition();

        _pathToCourtSide = GateSideOffsets.Min(offset => PathTo(from, innerGate + toOuter * offset));
        _pathToInnerSide = GateSideOffsets.Min(offset => PathTo(from, innerGate - toOuter * offset));
    }

    // Paths start from a soldier, never from the formation's median, which can lie off the navmesh:
    // at Eilan Donan both medians did, and every path from them failed.
    private Agent? NearestUnitTo(Vec3 point)
    {
        Agent? nearest = null;
        var nearestDistance = float.MaxValue;

        Formation.ApplyActionOnEachUnit(agent =>
        {
            var distance = agent.Position.DistanceSquared(point);

            if (distance < nearestDistance)
            {
                nearest = agent;
                nearestDistance = distance;
            }
        });

        return nearest;
    }

    private static float PathTo(WorldPosition from, Vec3 point)
    {
        var scene = TaleWorlds.MountAndBlade.Mission.Current.Scene;
        var target = new WorldPosition(scene, UIntPtr.Zero, point, false);

        return scene.GetPathDistanceBetweenPositions(ref from, ref target, 0.1f, out var distance)
            ? distance
            : float.MaxValue;
    }
}

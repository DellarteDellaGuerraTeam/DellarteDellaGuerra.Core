using DellarteDellaGuerra.Domain.Cavalry;
using DellarteDellaGuerra.Domain.Common.Logging.Port;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.Integration.Cavalry.Mission;

/// <summary>
/// BehaviorTacticalCharge with its cavalry branch replaced. Native ChargeToTarget rides cavalry through
/// its target but turns about 50 m out, too close to get back to a gallop, and turns as a formation while
/// stragglers are still riding out. Here a cavalry formation follows <see cref="CavalryChargeCycle"/>:
/// - it charges;
/// - it rides out to <see cref="CavalryChargeCycle.WithdrawDistance"/> once through or bogged down;
/// - it waits there for its riders;
/// - it charges back with a full run-up.
/// Infantry, archers and horse archers keep the vanilla behaviour.
///
/// Being a subclass is what wires it in: every tactic weights cavalry through
/// SetBehaviorWeight&lt;BehaviorTacticalCharge&gt;, which weights the first behaviour in the list that
/// is one. <see cref="CavalryChargeCycleMissionLogic"/> puts this one ahead of the vanilla instance.
///
/// A formation under a player's Charge order is not AI controlled, so its AI never runs this behaviour.
/// <see cref="CavalryChargeCycleMissionLogic"/> drives it through <see cref="TickUnderPlayerCharge"/>
/// instead, until the player gives the formation another movement order.
/// </summary>
public class CavalryChargeCycleBehavior : BehaviorTacticalCharge
{
    private const float ApproachDistance = 20f;

    private readonly CavalryChargeCycle _cavalryChargeCycle;
    private readonly CavalryRideOut _cavalryRideOut;
    private readonly ILogger _logger;

    private Vec2 _chargeDirection = Vec2.Invalid;
    private WorldPosition _reformPosition;
    private int _cycles;
    private bool _followsPlayerCharge;

    public CavalryChargeCycleBehavior(Formation formation, CavalryChargeCycle cavalryChargeCycle,
        CavalryRideOut cavalryRideOut, ILogger logger)
        : base(formation)
    {
        _cavalryChargeCycle = cavalryChargeCycle;
        _cavalryRideOut = cavalryRideOut;
        _logger = logger;
    }

    /// <summary>Whether the formation is riding out to reform, which it does at full gallop.</summary>
    public bool IsRidingOut => _cavalryChargeCycle.Phase == CavalryChargePhase.Withdrawing &&
                               (Formation.IsAIControlled ? Formation.AI.ActiveBehavior == this : _followsPlayerCharge);

    /// <summary>A player's Charge order starts a fresh cycle; any other movement order ends it.</summary>
    public void FollowPlayerCharge(bool follows)
    {
        _followsPlayerCharge = follows;

        if (follows)
        {
            _cavalryChargeCycle.Restart(TaleWorlds.MountAndBlade.Mission.Current.CurrentTime);
        }
    }

    /// <summary>Runs the cycle for a cavalry formation the player has ordered to charge.</summary>
    public void TickUnderPlayerCharge()
    {
        var target = Formation.CachedClosestEnemyFormation;

        if (!_followsPlayerCharge || Formation.IsAIControlled || target == null ||
            !Formation.QuerySystem.IsCavalryFormation)
        {
            return;
        }

        Advance(target);
        IssueOrderFor(_cavalryChargeCycle.Phase, target);
        Formation.SetMovementOrder(CurrentOrder);
        Formation.SetFacingOrder(CurrentFacingOrder);
    }

    protected override void CalculateCurrentOrder()
    {
        var target = Formation.CachedClosestEnemyFormation;

        if (target == null || !Formation.QuerySystem.IsCavalryFormation)
        {
            base.CalculateCurrentOrder();
            return;
        }

        // FindBestBehavior precalculates every candidate's order each AI tick. Only the active behaviour
        // of an AI formation advances the cycle, so a candidate that is merely weighed neither changes
        // phase nor logs, and a player's formation advances only through TickUnderPlayerCharge.
        if (Formation.IsAIControlled && Formation.AI.ActiveBehavior == this)
        {
            Advance(target);
        }

        IssueOrderFor(_cavalryChargeCycle.Phase, target);
    }

    private void Advance(FormationQuerySystem target)
    {
        var time = TaleWorlds.MountAndBlade.Mission.Current.CurrentTime;
        var situation = SituationAgainst(target, time);
        var contactSeconds = _cavalryChargeCycle.ContactSeconds(time);
        var previous = _cavalryChargeCycle.Phase;

        var phase = _cavalryChargeCycle.Advance(situation);

        if (phase == previous)
        {
            return;
        }

        if (phase == CavalryChargePhase.Withdrawing)
        {
            _cycles++;
            _cavalryRideOut.Choose(Formation.CachedAveragePosition, target.Formation.CachedMedianPosition,
                _chargeDirection);
        }

        _logger.Info($"[cavalry-ai t={time:F1}] {Formation.Team.Side} {Formation.FormationIndex} " +
                     $"n={Formation.CountOfUnits} {previous}->{phase} cycle={_cycles} " +
                     $"dist={situation.DistanceToTarget:F1} speed={situation.SpeedRatio:F2} " +
                     $"runUp={situation.RunUpRatio:F2} enemyNear={situation.EnemyNear} " +
                     $"contact={contactSeconds:F1}s reach={_cavalryRideOut.Reach:F0} " +
                     $"turn={_cavalryRideOut.Turn:F1} " +
                     $"toReform={Formation.CachedAveragePosition.Distance(_reformPosition.AsVec2):F0} " +
                     $"target={target.Formation.PhysicalClass} targetN={target.Formation.CountOfUnits}");
    }

    private CavalryChargeSituation SituationAgainst(FormationQuerySystem target, float time)
    {
        var targetPosition = target.Formation.CachedMedianPosition.AsVec2;
        var distance = Formation.CachedAveragePosition.Distance(targetPosition);
        var topSpeed = Formation.QuerySystem.MovementSpeedMaximum;
        var speedRatio = topSpeed > 0f ? Formation.CachedCurrentVelocity.Length / topSpeed : 0f;
        var targetIsMounted = target.IsCavalryFormation || target.IsRangedCavalryFormation;
        var enemyNear = TaleWorlds.MountAndBlade.Mission.Current.GetNearbyEnemyAgentCount(Formation.Team,
            Formation.CachedAveragePosition, CavalryChargeCycle.EnemyNearDistance) > 0;

        return new CavalryChargeSituation(time, distance, speedRatio, targetIsMounted, RunUpRatio(targetPosition),
            enemyNear);
    }

    private float RunUpRatio(Vec2 targetPosition)
    {
        var riders = 0;
        var withRunUp = 0;

        Formation.ApplyActionOnEachUnit(agent =>
        {
            riders++;

            if (agent.Position.AsVec2.Distance(targetPosition) >= _cavalryRideOut.RunUpDistance)
            {
                withRunUp++;
            }
        });

        return riders > 0 ? (float)withRunUp / riders : 0f;
    }

    private void IssueOrderFor(CavalryChargePhase phase, FormationQuerySystem target)
    {
        if (phase == CavalryChargePhase.Withdrawing)
        {
            _reformPosition = _cavalryRideOut.ReformPositionFrom(target.Formation.CachedMedianPosition);
            CurrentOrder = MovementOrder.MovementOrderMove(_reformPosition);
            CurrentFacingOrder = FacingOrder.FacingOrderLookAtDirection(_cavalryRideOut.Direction);
            return;
        }

        if (phase == CavalryChargePhase.Reforming)
        {
            CurrentOrder = MovementOrder.MovementOrderMove(_reformPosition);
            CurrentFacingOrder = FacingOrder.FacingOrderLookAtEnemy;
            return;
        }

        // The heading is only meaningful while closing in; inside the melee it points anywhere.
        var toTarget = target.Formation.CachedMedianPosition.AsVec2 - Formation.CachedAveragePosition;

        if (toTarget.Length > ApproachDistance)
        {
            _chargeDirection = toTarget.Normalized();
        }

        CurrentOrder = MovementOrder.MovementOrderChargeToTarget(target.Formation);
        CurrentFacingOrder = FacingOrder.FacingOrderLookAtEnemy;
    }
}

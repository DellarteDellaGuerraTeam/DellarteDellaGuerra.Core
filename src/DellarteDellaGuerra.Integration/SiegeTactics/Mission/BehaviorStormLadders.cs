using System.Collections.Generic;
using System.Linq;
using DellarteDellaGuerra.Domain.Common.Logging.Port;
using DellarteDellaGuerra.Domain.SiegeTactics;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.Integration.SiegeTactics.Mission;

/// <summary>
/// Sends a ladder lane's formation over the wall as soon as one of its ladders is up, instead of
/// vanilla's march to the wall's middle position, which parks the rear ranks at the ladder feet
/// and the climbers at the ladder tops (see LadderStormRule). Every man charges the nearest enemy,
/// the defenders on the wall, so each one paths up the nearest raised ladder. It is vanilla's own
/// TakeControl order, given before the wall is taken rather than after. Ladders still down, or
/// pushed back, keep being raised by the formation as BehaviorAssaultWalls does.
///
/// The charge is at the enemy formation nearest the lane's own ladders, and each man still outside
/// is held to one of his own lane's ladders until he is over the wall (LaneLadderSplit), where the
/// ladder's own queue lines him up. A free charge took Brough's left formation over to the right
/// ladders, so about 570 men queued at two ladders while the other two stood empty.
///
/// The split is lifted as soon as the formation leaves AI control: a player's order to follow him
/// or fall back must not leave his men barred from ladders.
/// </summary>
public class BehaviorStormLadders : BehaviorComponent
{
    // Above BehaviorAssaultWalls' 0.25, and 0.75 once the castle is breached.
    private const float StormWeight = 1f;

    private const float ClimberLogSeconds = 15f;

    private readonly LadderStormRule _ladderStormRule;
    private readonly ILogger _logger;
    private readonly LaneLadderSplit _laneLadderSplit;

    private bool _wasStorming;
    private float _lastDefendedTime;
    private float _nextClimberLogTime;

    public BehaviorStormLadders(Formation formation, LadderStormRule ladderStormRule, ILogger logger)
        : base(formation)
    {
        _ladderStormRule = ladderStormRule;
        _logger = logger;
        _laneLadderSplit = new LaneLadderSplit(ladderStormRule);
        BehaviorCoherence = 0f;
        CurrentOrder = MovementOrder.MovementOrderCharge;
    }

    public override float NavmeshlessTargetPositionPenalty => 1f;

    public override void TickOccasionally()
    {
        RaiseLaddersThatAreDown();
        SteerClimbers();
        CalculateCurrentOrder();
        Formation.SetMovementOrder(CurrentOrder);
        Formation.SetFacingOrder(FacingOrder.FacingOrderLookAtEnemy);
    }

    public override void OnBehaviorCanceled()
    {
        _laneLadderSplit.ReleaseAll();
    }

    public override void OnLostAIControl()
    {
        _laneLadderSplit.ReleaseAll();
    }

    private void SteerClimbers()
    {
        var lane = Lane();

        if (lane == null)
        {
            _laneLadderSplit.ReleaseAll();
            return;
        }

        _laneLadderSplit.Steer(Formation, Ladders(lane).ToList());
        var now = TaleWorlds.MountAndBlade.Mission.Current.CurrentTime;

        if (now >= _nextClimberLogTime)
        {
            _nextClimberLogTime = now + ClimberLogSeconds;
            _logger.Info($"[siege-ai] ladder storm split: {Formation.FormationIndex}[n={Formation.CountOfUnits}] " +
                         $"side={Formation.AI.Side} outside={_laneLadderSplit.ShareStillOutside(Formation):P0} | {_laneLadderSplit.Describe()}");
        }
    }

    protected override void CalculateCurrentOrder()
    {
        var lane = Lane();
        var target = lane == null ? null : EnemyNearest(LaddersCentre(lane));

        CurrentOrder = target == null
            ? MovementOrder.MovementOrderCharge
            : MovementOrder.MovementOrderChargeToTarget(target);
    }

    private Formation? EnemyNearest(Vec2 point)
    {
        return TaleWorlds.MountAndBlade.Mission.Current.Teams
            .Where(team => team.IsEnemyOf(Formation.Team))
            .SelectMany(team => team.FormationsIncludingEmpty)
            .Where(formation => formation.CountOfUnits > 0)
            .OrderBy(formation => formation.CachedMedianPosition.AsVec2.DistanceSquared(point))
            .FirstOrDefault();
    }

    private static Vec2 LaddersCentre(SiegeLane lane)
    {
        var ladders = Ladders(lane).ToList();

        if (ladders.Count == 0)
        {
            return Vec2.Zero;
        }

        var sum = ladders.Aggregate(Vec2.Zero, (total, ladder) => total + ladder.GameEntity.GlobalPosition.AsVec2);
        return sum * (1f / ladders.Count);
    }

    protected override void OnBehaviorActivatedAux()
    {
        CalculateCurrentOrder();
        Formation.SetMovementOrder(CurrentOrder);
        Formation.SetArrangementOrder(ArrangementOrder.ArrangementOrderLoose);
        Formation.SetFiringOrder(FiringOrder.FiringOrderFireAtWill);
    }

    protected override float GetAiWeight()
    {
        var lane = Lane();
        var now = TaleWorlds.MountAndBlade.Mission.Current.CurrentTime;

        if (lane == null || lane.IsDefended())
        {
            _lastDefendedTime = now;
        }

        var outerGateIsOpen = TaleWorlds.MountAndBlade.Mission.Current.GetMissionBehavior<AttackersThroughOpenGateMissionLogic>()?.IsOuterGateOpenForGood == true;
        var isStorming = lane != null && _ladderStormRule.ShouldStorm(
            lane.HasGate, lane.IsBreach, outerGateIsOpen,
            Ladders(lane).Count(ladder => ladder.HasCompletedAction()), now - _lastDefendedTime,
            _laneLadderSplit.ShareStillOutside(Formation));

        if (isStorming != _wasStorming)
        {
            _wasStorming = isStorming;

            _logger.Info($"[siege-ai] ladder storm {(isStorming ? "started" : "stopped")}: " +
                         $"{Formation.FormationIndex}[n={Formation.CountOfUnits}] side={Formation.AI.Side} " +
                         $"ladders up={(lane == null ? 0 : Ladders(lane).Count(ladder => ladder.HasCompletedAction()))} " +
                         $"defended={lane?.IsDefended()} outside={_laneLadderSplit.ShareStillOutside(Formation):P0}");

            if (!isStorming)
            {
                _laneLadderSplit.ReleaseAll();
            }
        }

        return isStorming ? StormWeight : 0f;
    }

    private void RaiseLaddersThatAreDown()
    {
        var lane = Lane();

        if (lane == null)
        {
            return;
        }

        foreach (var ladder in Ladders(lane).Where(l => !l.HasCompletedAction() && !l.IsUsedByFormation(Formation)))
        {
            Formation.StartUsingMachine(ladder);
        }
    }

    private SiegeLane? Lane()
    {
        return Formation.CountOfUnits == 0
            ? null
            : TeamAISiegeComponent.SiegeLanes?.FirstOrDefault(lane => lane.LaneSide == Formation.AI.Side);
    }

    private static IEnumerable<SiegeLadder> Ladders(SiegeLane lane)
    {
        return lane.PrimarySiegeWeapons.OfType<SiegeLadder>().Where(ladder => !ladder.IsDeactivated);
    }
}

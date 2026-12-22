using System;
using System.Collections.Generic;
using System.Linq;
using DellarteDellaGuerra.Domain.Common.Logging.Port;
using DellarteDellaGuerra.Domain.SiegeTactics;
using TaleWorlds.Engine;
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
/// The charge is at the enemy formation nearest the lane's own ladders that the men over the wall
/// can reach (StormTarget), and each man still outside
/// is held to one of his own lane's ladders until he is over the wall (LaneLadderSplit), where the
/// ladder's own queue lines him up. A free charge took Brough's left formation over to the right
/// ladders, so about 570 men queued at two ladders while the other two stood empty.
///
/// Once over the wall, men send a few of their number to open the gates (GateOpeners), and a
/// stalled formation sends part of its idle men round the fight when a way round exists (FlankParty).
///
/// Before any of the lane's ladders is up, the formation marches each man straight to his waiting
/// place (LadderStormRule.ShouldMarchToRanks, LaneLadderSplit.March) instead of vanilla's walk to the
/// ladders in one block. While the ladders are held (LadderHold) the men wait there, behind the
/// barricades, and no one raises a ladder until they are released.
///
/// The split is lifted as soon as the formation leaves AI control: a player's order to follow him
/// or fall back must not leave his men barred from ladders.
/// </summary>
public class BehaviorStormLadders : BehaviorComponent
{
    // Above BehaviorAssaultWalls' 0.25, and 0.75 once the castle is breached.
    private const float StormWeight = 1f;
    // Above vanilla's BehaviorWaitForLadders, 1 while the ladders are held: left to it, the lane's
    // men stood in one block in the open at Coventry while the ram rolled to the gate.
    private const float MarchWhileHeldWeight = 1.5f;

    private const float ClimberLogSeconds = 15f;

    private readonly LadderStormRule _ladderStormRule;
    private readonly ILogger _logger;
    private readonly LaneLadderSplit _laneLadderSplit;
    private readonly GateOpeners _gateOpeners;
    private readonly StormTarget _stormTarget;
    private readonly FlankParty _flankParty;

    private bool _wasStorming;
    private bool _isMarching;
    private float _lastDefendedTime;
    private float _nextClimberLogTime;

    public BehaviorStormLadders(Formation formation, LadderStormRule ladderStormRule, GateOpeningRule gateOpeningRule,
        StormTargetRule stormTargetRule, FlankPartyRule flankPartyRule, ILogger logger)
        : base(formation)
    {
        _ladderStormRule = ladderStormRule;
        _logger = logger;
        _laneLadderSplit = new LaneLadderSplit(ladderStormRule);
        _gateOpeners = new GateOpeners(gateOpeningRule, logger);
        _stormTarget = new StormTarget(stormTargetRule, ladderStormRule, logger);
        _flankParty = new FlankParty(flankPartyRule, ladderStormRule, logger);
        BehaviorCoherence = 0f;
        CurrentOrder = MovementOrder.MovementOrderCharge;
    }

    public override float NavmeshlessTargetPositionPenalty => 1f;

    public override void TickOccasionally()
    {
        RaiseLaddersThatAreDown();
        SteerClimbers();
        _gateOpeners.Tick(Formation);
        _flankParty.Tick(Formation);
        CalculateCurrentOrder();
        Formation.SetMovementOrder(CurrentOrder);
        Formation.SetFacingOrder(FacingOrder.FacingOrderLookAtEnemy);
    }

    public override void OnBehaviorCanceled()
    {
        _laneLadderSplit.ReleaseAll();
        _gateOpeners.ReleaseAll(Formation);
        _flankParty.LetGo(Formation, "storm_stopped");
    }

    public override void OnLostAIControl()
    {
        _laneLadderSplit.ReleaseAll();
        _gateOpeners.ReleaseAll(Formation);
        _flankParty.LetGo(Formation, "player_control");
    }

    private void SteerClimbers()
    {
        var lane = Lane();

        if (lane == null)
        {
            _laneLadderSplit.ReleaseAll();
            return;
        }

        if (_isMarching)
        {
            _laneLadderSplit.March(Formation, Ladders(lane).ToList(), AreLaddersReleased());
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

        if (_isMarching && _laneLadderSplit.RanksFront is { } front)
        {
            var ranks = new WorldPosition(TaleWorlds.MountAndBlade.Mission.Current.Scene, UIntPtr.Zero, front, false);
            CurrentOrder = MovementOrder.MovementOrderMove(ranks);
            return;
        }

        // Vanilla's CancelChargeOrder takes the formation off both gates whenever its charge target
        // changes. At York the defenders' small formations swapped places every 1-12 s, and the gate
        // openers were recalled ten times without one man reaching the inner gate (run 100).
        if (_gateOpeners.AreOpening(Formation) && IsStillCharging())
        {
            return;
        }

        var target = lane == null ? null : _stormTarget.Choose(Formation, LaddersCentre(lane));

        CurrentOrder = target == null
            ? MovementOrder.MovementOrderCharge
            : MovementOrder.MovementOrderChargeToTarget(target);
    }

    private bool IsStillCharging()
    {
        if (CurrentOrder.OrderEnum == MovementOrder.MovementOrderEnum.Charge)
        {
            return true;
        }

        return CurrentOrder.OrderEnum == MovementOrder.MovementOrderEnum.ChargeToTarget
               && CurrentOrder.TargetFormation?.CountOfUnits > 0;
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

        var wayInIsOpen = TaleWorlds.MountAndBlade.Mission.Current.GetMissionBehavior<AttackersThroughOpenGateMissionLogic>()?.IsWayInOpenForGood == true;
        var laddersUp = lane == null ? 0 : Ladders(lane).Count(ladder => ladder.HasCompletedAction());
        var shareStillOutside = _laneLadderSplit.ShareStillOutside(Formation);
        var isStorming = lane != null && _ladderStormRule.ShouldStorm(
            lane.HasGate, lane.IsBreach, wayInIsOpen, laddersUp, now - _lastDefendedTime, shareStillOutside);
        var isMarching = lane != null && !isStorming && TaleWorlds.MountAndBlade.Mission.Current.IsDeploymentFinished &&
                         _ladderStormRule.ShouldMarchToRanks(
            lane.HasGate, lane.IsBreach, wayInIsOpen, Ladders(lane).Any(ladder => ladder.InitialWaitPosition != null),
            laddersUp, shareStillOutside);

        if (isMarching != _isMarching)
        {
            _isMarching = isMarching;
            _logger.Info($"[siege-ai] ladder march {(isMarching ? "started" : "stopped")}: " +
                         $"{Formation.FormationIndex}[n={Formation.CountOfUnits}] side={Formation.AI.Side} ladders up={laddersUp}");

            if (!isMarching && !isStorming)
            {
                _laneLadderSplit.ReleaseAll();
            }
        }

        if (isStorming != _wasStorming)
        {
            _wasStorming = isStorming;

            _logger.Info($"[siege-ai] ladder storm {(isStorming ? "started" : "stopped")}: " +
                         $"{Formation.FormationIndex}[n={Formation.CountOfUnits}] side={Formation.AI.Side} " +
                         $"ladders up={(lane == null ? 0 : Ladders(lane).Count(ladder => ladder.HasCompletedAction()))} " +
                         $"defended={lane?.IsDefended()} outside={_laneLadderSplit.ShareStillOutside(Formation):P0}");

            if (!isStorming && !isMarching)
            {
                _laneLadderSplit.ReleaseAll();
            }
        }

        if (isMarching && !AreLaddersReleased())
        {
            return MarchWhileHeldWeight;
        }

        return isStorming || isMarching ? StormWeight : 0f;
    }

    private void RaiseLaddersThatAreDown()
    {
        var lane = Lane();

        if (lane == null || !AreLaddersReleased())
        {
            return;
        }

        foreach (var ladder in Ladders(lane).Where(l => !l.HasCompletedAction() && !l.IsUsedByFormation(Formation)))
        {
            Formation.StartUsingMachine(ladder);
        }
    }

    // Until then the lane's men wait in their places and no ladder is raised (LadderHold).
    private bool AreLaddersReleased()
    {
        return Formation.Team.TeamAI is TeamAISiegeComponent { AreLaddersReady: true };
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

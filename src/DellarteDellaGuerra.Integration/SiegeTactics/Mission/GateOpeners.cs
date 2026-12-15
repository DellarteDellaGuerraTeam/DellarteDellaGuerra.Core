using System.Linq;
using DellarteDellaGuerra.Domain.Common.Logging.Port;
using DellarteDellaGuerra.Domain.SiegeTactics;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.Integration.SiegeTactics.Mission;

/// <summary>
/// A storming formation's men sent to open the gates from inside (GateOpeningRule). It is
/// vanilla's own mechanism, from BehaviorAssaultWalls.TickOccasionally: the formation starts using
/// the gate as a machine, and the gate's AI takes a few of its men to the gate's opening points.
/// The rest of the formation keeps fighting on the wall.
///
/// Defenders may shut an opened gate again, as in vanilla (BehaviorDefendCastleKeyPosition shuts
/// any open gate), but neither side uses a gate while an enemy stands at it
/// (GateFightsFirstMissionLogic).
/// </summary>
public class GateOpeners
{
    private readonly GateOpeningRule _gateOpeningRule;
    private readonly ILogger _logger;
    private readonly GateWalkers _gateWalkers;
    private const float SendLogSeconds = 10f;

    private float _nextSendLogTime;

    public GateOpeners(GateOpeningRule gateOpeningRule, ILogger logger)
    {
        _gateOpeningRule = gateOpeningRule;
        _logger = logger;
        _gateWalkers = new GateWalkers(logger);
    }

    public void Tick(Formation formation)
    {
        if (formation.Team?.TeamAI is not TeamAISiegeComponent siegeAi)
        {
            return;
        }

        var innerGate = siegeAi.InnerGate;
        var outerGate = siegeAi.OuterGate;
        _gateWalkers.Tick(formation, innerGate);
        _gateWalkers.Tick(formation, outerGate);
        var menInside = formation.QuerySystem.InsideCastleUnitCountIncludingUnpositioned;
        var gate = _gateOpeningRule.GateFor(menInside, IsShut(innerGate), IsShut(outerGate)) switch
        {
            GateToOpen.Inner => innerGate,
            GateToOpen.Outer => outerGate,
            _ => null
        };

        // A defender at the gate must be killed first (GateFightsFirstMissionLogic).
        if (gate == null || gate.StandingPoints.All(point => point.IsDeactivated) ||
            gate.IsDisabledForBattleSideAI(formation.Team.Side))
        {
            return;
        }

        if (gate.IsUsedByFormation(formation))
        {
            SendNearestMan(formation, gate);
            return;
        }

        formation.StartUsingMachine(gate);
        _logger.Info($"[siege-ai] gate openers sent: {formation.FormationIndex}[n={formation.CountOfUnits}] " +
                     $"side={formation.AI.Side} inside={menInside} gate={(gate == innerGate ? "inner" : "outer")}");
    }

    public bool AreOpening(Formation formation)
    {
        if (formation.Team?.TeamAI is not TeamAISiegeComponent siegeAi)
        {
            return false;
        }

        return siegeAi.InnerGate?.IsUsedByFormation(formation) == true
               || siegeAi.OuterGate?.IsUsedByFormation(formation) == true;
    }

    public void ReleaseAll(Formation formation)
    {
        if (formation.Team?.TeamAI is not TeamAISiegeComponent siegeAi)
        {
            return;
        }

        StopUsing(formation, siegeAi.InnerGate);
        StopUsing(formation, siegeAi.OuterGate);
    }

    // The gate's AI never picks an opener by itself: vanilla's DetachmentManager waits until it has
    // scored every detachable man of every formation using the gate (DetachmentData.IsPrecalculated).
    // At Norwich 40 men inside could be assigned while the open lever stayed vacant until the ram broke
    // the gate (run 101). The openers hand the nearest such man to the lever themselves.
    private void SendNearestMan(Formation formation, CastleGate gate)
    {
        if (gate.StandingPoints.Any(point => point.HasUser || point.HasAIMovingTo))
        {
            return;
        }

        var slot = gate.StandingPoints.FindIndex(point => !point.IsDeactivated);
        var lever = gate.StandingPoints[slot].GameEntity.GlobalPosition;
        IDetachment detachment = gate;
        Agent? nearest = null;
        var nearestDistance = float.MaxValue;
        formation.ApplyActionOnEachUnit(agent =>
        {
            var distance = agent.Position.DistanceSquared(lever);

            if (distance < nearestDistance && !_gateWalkers.HasGivenUp(agent) &&
                detachment.IsSlotAtIndexAvailableForAgent(slot, agent))
            {
                nearestDistance = distance;
                nearest = agent;
            }
        });

        if (nearest == null)
        {
            LogNobody(formation, gate);
            return;
        }

        gate.AddAgentAtSlotIndex(nearest, slot);
    }

    private void LogNobody(Formation formation, CastleGate gate)
    {
        var now = TaleWorlds.MountAndBlade.Mission.Current.CurrentTime;

        if (now < _nextSendLogTime)
        {
            return;
        }

        _nextSendLogTime = now + SendLogSeconds;
        _logger.Info($"[siege-ai] gate opener none eligible: {formation.FormationIndex}[n={formation.CountOfUnits}] " +
                     $"gate={(gate.GameEntity.HasTag(CastleGate.InnerGateTag) ? "inner" : "outer")} state={gate.State} " +
                     $"inside={formation.QuerySystem.InsideCastleUnitCountIncludingUnpositioned} gaveUp={_gateWalkers.GaveUpCount}");
    }

    private static void StopUsing(Formation formation, CastleGate? gate)
    {
        if (gate != null && formation.Detachments.Contains(gate))
        {
            formation.StopUsingMachine(gate);
        }
    }

    private static bool IsShut(CastleGate? gate)
    {
        return gate != null && !gate.IsGateOpen && !gate.IsDestroyed;
    }
}

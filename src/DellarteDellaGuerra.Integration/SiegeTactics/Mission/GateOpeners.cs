using System.Collections.Generic;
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
/// A gate the openers opened is then closed to every AI (UsableMachine.SetIsDisabledForAI). A
/// formation leaves a machine whose action is done, and the defenders' behaviour starts using any
/// open gate to shut it again: Coventry's, Norwich's and Lincoln's inner gates opened and shut
/// every 3.5 s, and Clun's inner gate 17 times in 130 s, while its storm stopped and started with
/// them. A player can still use the gate.
/// </summary>
public class GateOpeners
{
    private readonly GateOpeningRule _gateOpeningRule;
    private readonly ILogger _logger;
    private readonly HashSet<CastleGate> _sentTo = new();

    public GateOpeners(GateOpeningRule gateOpeningRule, ILogger logger)
    {
        _gateOpeningRule = gateOpeningRule;
        _logger = logger;
    }

    public void Tick(Formation formation)
    {
        if (formation.Team?.TeamAI is not TeamAISiegeComponent siegeAi)
        {
            return;
        }

        var innerGate = siegeAi.InnerGate;
        var outerGate = siegeAi.OuterGate;
        KeepOpen(formation, innerGate);
        KeepOpen(formation, outerGate);
        var menInside = formation.QuerySystem.InsideCastleUnitCountIncludingUnpositioned;
        var gate = _gateOpeningRule.GateFor(menInside, IsShut(innerGate), IsShut(outerGate)) switch
        {
            GateToOpen.Inner => innerGate,
            GateToOpen.Outer => outerGate,
            _ => null
        };

        if (gate == null || gate.IsUsedByFormation(formation))
        {
            return;
        }

        formation.StartUsingMachine(gate);
        _sentTo.Add(gate);
        _logger.Info($"[siege-ai] gate openers sent: {formation.FormationIndex}[n={formation.CountOfUnits}] " +
                     $"side={formation.AI.Side} inside={menInside} gate={(gate == innerGate ? "inner" : "outer")}");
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

    // A gate this formation's openers opened stays open: no AI may use it again.
    private void KeepOpen(Formation formation, CastleGate? gate)
    {
        if (gate == null || !_sentTo.Contains(gate) || !gate.IsGateOpen || gate.IsDisabledForAI)
        {
            return;
        }

        gate.SetIsDisabledForAI(true);
        _logger.Info($"[siege-ai] gate kept open: {formation.FormationIndex}[n={formation.CountOfUnits}] " +
                     $"side={formation.AI.Side} gate={(gate.GameEntity.HasTag(CastleGate.InnerGateTag) ? "inner" : "outer")}");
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

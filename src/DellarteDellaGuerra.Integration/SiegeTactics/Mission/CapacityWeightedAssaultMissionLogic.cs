using DellarteDellaGuerra.Domain.Common.Logging.Port;
using DellarteDellaGuerra.Domain.SiegeTactics;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.Integration.SiegeTactics.Mission;

public class CapacityWeightedAssaultMissionLogic : MissionLogic
{
    private readonly ILoggerFactory _loggerFactory;
    private readonly UnmannedOpenLaneRule _unmannedOpenLaneRule;
    private readonly GateCourtRule _gateCourtRule;
    private readonly LadderStormRule _ladderStormRule;
    private readonly StarvedLadderLaneRule _starvedLadderLaneRule;

    public CapacityWeightedAssaultMissionLogic(ILoggerFactory loggerFactory, UnmannedOpenLaneRule unmannedOpenLaneRule,
        GateCourtRule gateCourtRule, LadderStormRule ladderStormRule, StarvedLadderLaneRule starvedLadderLaneRule)
    {
        _loggerFactory = loggerFactory;
        _unmannedOpenLaneRule = unmannedOpenLaneRule;
        _gateCourtRule = gateCourtRule;
        _ladderStormRule = ladderStormRule;
        _starvedLadderLaneRule = starvedLadderLaneRule;
    }

    // MissionCombatantsLogic.EarlyStart gives the attacker team a TacticBreachWalls option. Swapping
    // it for the subclass here, before any team AI tick has run, means the first MakeDecision picks
    // ours - no ResetTactic and no Harmony patch needed. RemoveTacticOption compares GetType()
    // exactly, so it drops the vanilla instance and leaves the subclass alone.
    public override void AfterStart()
    {
        base.AfterStart();

        var attackers = Mission.AttackerTeam;
        if (attackers?.TeamAI is not TeamAISiegeComponent) return;

        attackers.RemoveTacticOption(typeof(TacticBreachWalls));
        attackers.AddTacticOption(new CapacityWeightedBreachWallsTactic(
            attackers, _loggerFactory.CreateLogger<CapacityWeightedBreachWallsTactic>(), _unmannedOpenLaneRule,
            _gateCourtRule, _ladderStormRule, _starvedLadderLaneRule));
    }
}

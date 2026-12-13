using DellarteDellaGuerra.Domain.PrisonBreak.Missions;
using DellarteDellaGuerra.Domain.PrisonBreak.Prisoner;
using DellarteDellaGuerra.PrisonBreak.Guards;
using DellarteDellaGuerra.PrisonBreak.Noise;
using DellarteDellaGuerra.PrisonBreak.Prisoner;
using TaleWorlds.CampaignSystem;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.PrisonBreak.Missions
{
    /// <summary>
    /// Builds a prison break's controller and the logic that ends it, with the prisoner and guard state they share for
    /// that one mission.
    /// </summary>
    public sealed class PrisonBreakControllerFactory
    {
        private readonly PrisonBreakPrisonerAgent _prisonBreakPrisonerAgent;
        private readonly PrisonBreakPrisonerSide _prisonBreakPrisonerSide;
        private readonly PrisonBreakGuardAgents _prisonBreakGuardAgents;
        private readonly PrisonBreakReinforcementSpawner _prisonBreakReinforcementSpawner;
        private readonly PrisonBreakStoneHintNotice _prisonBreakStoneHintNotice;
        private readonly PrisonBreakExitDoors _prisonBreakExitDoors;
        private readonly PrisonBreakOutcome _prisonBreakOutcome;

        public PrisonBreakControllerFactory(PrisonBreakPrisonerAgent prisonBreakPrisonerAgent,
            PrisonBreakPrisonerSide prisonBreakPrisonerSide, PrisonBreakGuardAgents prisonBreakGuardAgents,
            PrisonBreakReinforcementSpawner prisonBreakReinforcementSpawner, PrisonBreakStoneHintNotice prisonBreakStoneHintNotice,
            PrisonBreakExitDoors prisonBreakExitDoors, PrisonBreakOutcome prisonBreakOutcome)
        {
            _prisonBreakPrisonerAgent = prisonBreakPrisonerAgent;
            _prisonBreakPrisonerSide = prisonBreakPrisonerSide;
            _prisonBreakGuardAgents = prisonBreakGuardAgents;
            _prisonBreakReinforcementSpawner = prisonBreakReinforcementSpawner;
            _prisonBreakStoneHintNotice = prisonBreakStoneHintNotice;
            _prisonBreakExitDoors = prisonBreakExitDoors;
            _prisonBreakOutcome = prisonBreakOutcome;
        }

        public MissionBehavior[] Create(CharacterObject prisonerCharacter)
        {
            PrisonBreakPrisonerEscort prisonBreakPrisonerEscort = new PrisonBreakPrisonerEscort(_prisonBreakPrisonerAgent,
                _prisonBreakPrisonerSide, new PrisonBreakWeaponFetch());
            PrisonBreakGuardRoster prisonBreakGuardRoster = new PrisonBreakGuardRoster(_prisonBreakGuardAgents,
                _prisonBreakReinforcementSpawner);

            return new MissionBehavior[]
            {
                new PrisonBreakMissionController(prisonerCharacter, prisonBreakPrisonerEscort,
                    new PrisonBreakPrisonerFocusText(prisonBreakPrisonerEscort), prisonBreakGuardRoster,
                    _prisonBreakStoneHintNotice, _prisonBreakExitDoors),
                new PrisonBreakMissionEnd(prisonBreakPrisonerEscort, _prisonBreakOutcome)
            };
        }
    }
}

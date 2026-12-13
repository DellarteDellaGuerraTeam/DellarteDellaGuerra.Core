using DellarteDellaGuerra.Domain.PrisonBreak.Missions;
using DellarteDellaGuerra.PrisonBreak.Prisoner;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.PrisonBreak.Missions
{
    /// <summary>
    /// How the prison break ends. As in 1.5, the only way out is the dungeon door: Tab only ends the mission once the
    /// player is down. The mission then hands over to the prison break's success or failure menu
    /// (<see cref="PrisonBreakOutcome"/>).
    /// </summary>
    public sealed class PrisonBreakMissionEnd : MissionLogic
    {
        private readonly PrisonBreakPrisonerEscort _prisonBreakPrisonerEscort;
        private readonly PrisonBreakOutcome _prisonBreakOutcome;

        public PrisonBreakMissionEnd(PrisonBreakPrisonerEscort prisonBreakPrisonerEscort, PrisonBreakOutcome prisonBreakOutcome)
        {
            _prisonBreakPrisonerEscort = prisonBreakPrisonerEscort;
            _prisonBreakOutcome = prisonBreakOutcome;
        }

        public override InquiryData? OnEndMissionRequest(out bool canLeave)
        {
            canLeave = !IsActive(Agent.Main);

            if (!canLeave)
            {
                MBInformationManager.AddQuickInformation(GameTexts.FindText("str_can_not_retreat"));
            }

            return null;
        }

        protected override void OnEndMission()
        {
            PrisonBreakResult result = _prisonBreakOutcome.For(IsActive(Agent.Main), IsActive(_prisonBreakPrisonerEscort.PrisonerAgent));

            GameMenu.SwitchToMenu(EndMenuId(result));
            Campaign.Current.GameMenuManager.NextLocation = null;
            Campaign.Current.GameMenuManager.PreviousLocation = null;
        }

        private static string EndMenuId(PrisonBreakResult result) =>
            result == PrisonBreakResult.PlayerUnconscious ? "settlement_prison_break_fail_player_unconscious" :
            result == PrisonBreakResult.PrisonerUnconscious ? "settlement_prison_break_fail_prisoner_unconscious" :
            "settlement_prison_break_success";

        private static bool IsActive(Agent? agent) => agent != null && agent.IsActive();
    }
}

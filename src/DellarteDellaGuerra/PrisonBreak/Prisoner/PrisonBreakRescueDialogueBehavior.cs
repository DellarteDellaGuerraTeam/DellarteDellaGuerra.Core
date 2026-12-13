using DellarteDellaGuerra.PrisonBreak.Missions;
using TaleWorlds.CampaignSystem;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.PrisonBreak.Prisoner
{
    /// <summary>
    /// What the prisoner and the player say when the player reaches the cell. Either answer frees the prisoner, who
    /// then follows the player or waits in the cell; the prisoner's follow or wait interaction only works afterwards.
    /// The prisoner is freed once the conversation closes, so their orders do not change in the middle of it.
    /// </summary>
    public sealed class PrisonBreakRescueDialogueBehavior : CampaignBehaviorBase
    {
        private const string RescueState = "dadg_prison_break_rescue";
        private const string FollowState = "dadg_prison_break_rescue_follow";
        private const string WaitState = "dadg_prison_break_rescue_wait";

        public override void RegisterEvents() =>
            CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, OnSessionLaunched);

        public override void SyncData(IDataStore dataStore)
        {
        }

        private void OnSessionLaunched(CampaignGameStarter starter)
        {
            starter.AddDialogLine("dadg_prison_break_rescue_met", "start", RescueState,
                "{=9Op9k7V1}{PLAYER.NAME}? By all the saints... Have you come to get me out of here?",
                () => IsAwaitingRescue() && Hero.OneToOneConversationHero.HasMet, null, 200);
            starter.AddDialogLine("dadg_prison_break_rescue_stranger", "start", RescueState,
                "{=knZeQvLw}You're no gaoler... Whoever you are, have you come to get me out of here?",
                () => IsAwaitingRescue() && !Hero.OneToOneConversationHero.HasMet, null, 200);

            starter.AddPlayerLine("dadg_prison_break_rescue_follow_me", RescueState, FollowState,
                "{=ZfQp6CsN}I have. Stay close behind me and keep quiet.", null, null);
            starter.AddPlayerLine("dadg_prison_break_rescue_wait_here", RescueState, WaitState,
                "{=HBQ4H3V3}I have, but wait here until I have cleared the way.", null, null);

            starter.AddDialogLine("dadg_prison_break_rescue_following", FollowState, "close_window",
                "{=idhalYK9}Lead the way. I'll be right behind you.", null, () => FreeOnConversationEnd(true));
            starter.AddDialogLine("dadg_prison_break_rescue_waiting", WaitState, "close_window",
                "{=LMyTtnwU}Don't keep me waiting long.", null, () => FreeOnConversationEnd(false));
        }

        private static PrisonBreakMissionController? Controller() =>
            Mission.Current?.GetMissionBehavior<PrisonBreakMissionController>();

        private static bool IsAwaitingRescue()
        {
            Hero? hero = Hero.OneToOneConversationHero;
            return hero != null && Controller()?.IsAwaitingRescue(hero) == true;
        }

        private static void FreeOnConversationEnd(bool isFollowing)
        {
            PrisonBreakMissionController? controller = Controller();
            if (controller != null)
            {
                Campaign.Current.ConversationManager.ConversationEndOneShot += () => controller.FreePrisoner(isFollowing);
            }
        }
    }
}

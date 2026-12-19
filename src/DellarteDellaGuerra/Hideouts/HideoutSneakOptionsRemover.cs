using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameMenus;

namespace DellarteDellaGuerra.Hideouts
{
    /// <summary>
    /// Removes vanilla's "Sneak in" options and the wait for nightfall from the bandit hideout menus.
    /// </summary>
    public sealed class HideoutSneakOptionsRemover : CampaignBehaviorBase
    {
        public override void RegisterEvents()
        {
            // Vanilla adds the hideout menus on session launch, so they exist by now.
            CampaignEvents.OnAfterSessionLaunchedEvent.AddNonSerializedListener(this, OnAfterSessionLaunched);
        }

        public override void SyncData(IDataStore dataStore)
        {
        }

        private void OnAfterSessionLaunched(CampaignGameStarter starter)
        {
            Hide("hideout_place", "attack");
            Hide("hideout_after_wait", "attack");

            // "Wait until nightfall to sneak in" by day, "Wait until morning to begin the assault" by night.
            Hide("hideout_place", "wait");
        }

        private static void Hide(string menuId, string optionId)
        {
            GameMenuOption? option = Campaign.Current.GameMenuManager.GetGameMenu(menuId)?.MenuOptions
                .FirstOrDefault(menuOption => menuOption.IdString == optionId);

            if (option != null)
            {
                option.OnCondition = _ => false;
            }
        }
    }
}

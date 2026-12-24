using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;

namespace DellarteDellaGuerra.Diplomacy
{
    /// <summary>
    /// Puts the stored stance of a constant-war pair back to war when a campaign starts. A save made
    /// before the pair was bound may hold them at peace: the game would then treat them as enemies
    /// while their kingdom screens listed no war between them. It asks the game which pairs are bound,
    /// so <see cref="DadgDiplomacyModel"/> stays the one place that decides it.
    /// </summary>
    public class ConstantWarCampaignBehavior : CampaignBehaviorBase
    {
        public override void RegisterEvents()
        {
            CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, OnSessionLaunched);
        }

        public override void SyncData(IDataStore dataStore)
        {
        }

        private void OnSessionLaunched(CampaignGameStarter campaignGameStarter)
        {
            for (int index = 0; index < Kingdom.All.Count; index++)
            {
                for (int otherIndex = index + 1; otherIndex < Kingdom.All.Count; otherIndex++)
                {
                    ResumeWar(Kingdom.All[index], Kingdom.All[otherIndex]);
                }
            }
        }

        private void ResumeWar(Kingdom kingdom, Kingdom otherKingdom)
        {
            if (!kingdom.IsAtConstantWarWith(otherKingdom))
            {
                return;
            }

            if (kingdom.GetStanceWith(otherKingdom).IsAtWar)
            {
                return;
            }

            DeclareWarAction.ApplyByDefault(kingdom, otherKingdom);
        }
    }
}

using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;

namespace DellarteDellaGuerra.Integration.Hideouts;

[Obsolete("Existing-save compatibility: can be removed in the next breaking change update.")]
internal sealed class AddedHideoutVisibilityCampaignBehavior : CampaignBehaviorBase
{
    public override void RegisterEvents()
    {
        CampaignEvents.OnGameLoadedEvent.AddNonSerializedListener(this, OnGameLoaded);
    }

    public override void SyncData(IDataStore dataStore)
    {
    }

    private void OnGameLoaded(CampaignGameStarter starter)
    {
        foreach (var hideout in Hideout.All)
        {
            // Added settlements skip Hideout.OnInit in existing saves. Vanilla hides every empty camp,
            // so occupied camps keep their discovery state.
            if (hideout.Settlement.Parties.Count == 0)
                hideout.Settlement.IsVisible = false;
        }
    }
}

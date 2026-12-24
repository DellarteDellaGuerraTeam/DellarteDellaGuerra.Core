using System.Collections.Generic;
using DellarteDellaGuerra.Domain.SiegeOutfit;
using TaleWorlds.CampaignSystem;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.Integration.SiegeOutfit;

/// <summary>
/// Offers the siege outfit tutorial to the game's tutorial system until the player has seen it, and keeps that in
/// the save. The box itself is <see cref="SiegeOutfitTutorialItem" />.
/// </summary>
public class SiegeOutfitTutorialCampaignBehavior : CampaignBehaviorBase
{
    private readonly SiegeOutfitTutorial _siegeOutfitTutorial;
    private readonly CampaignTutorial _campaignTutorial = new(SiegeOutfitTutorial.Id, 100);

    public SiegeOutfitTutorialCampaignBehavior(SiegeOutfitTutorial siegeOutfitTutorial)
    {
        _siegeOutfitTutorial = siegeOutfitTutorial;
    }

    public override void RegisterEvents()
    {
        CampaignEvents.CollectAvailableTutorialsEvent.AddNonSerializedListener(this, OnTutorialsCollected);
        CampaignEvents.OnTutorialCompletedEvent.AddNonSerializedListener(this, _siegeOutfitTutorial.Complete);
    }

    public override void SyncData(IDataStore dataStore)
    {
        bool isSeen = _siegeOutfitTutorial.IsSeen;
        dataStore.SyncData("dadg_siege_outfit_tutorial_seen", ref isSeen);

        _siegeOutfitTutorial.Restore(isSeen);
    }

    // The tutorial system asks on every frame it has no tutorial on screen.
    private void OnTutorialsCollected(List<CampaignTutorial> campaignTutorials)
    {
        if (_siegeOutfitTutorial.IsOwed(BannerlordConfig.EnableTutorialHints))
        {
            campaignTutorials.Add(_campaignTutorial);
        }
    }
}

using Bannerlord.Affinities.UI;
using TaleWorlds.CampaignSystem;

namespace Bannerlord.Affinities.Behaviours;

/// <summary>
/// Puts the affinity lines into the map's hover over parties and settlements once a campaign is
/// running. The game registered its own builders when it loaded, so registering here, later,
/// is what makes ours the ones it uses.
/// </summary>
public sealed class MapHoverCampaignBehavior : CampaignBehaviorBase
{
    private readonly MapTooltipLines _mapTooltipLines;

    public MapHoverCampaignBehavior(MapTooltipLines mapTooltipLines)
    {
        _mapTooltipLines = mapTooltipLines;
    }

    public override void RegisterEvents()
    {
        CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, OnSessionLaunched);
    }

    public override void SyncData(IDataStore dataStore)
    {
    }

    private void OnSessionLaunched(CampaignGameStarter starter)
    {
        _mapTooltipLines.Register();
    }
}

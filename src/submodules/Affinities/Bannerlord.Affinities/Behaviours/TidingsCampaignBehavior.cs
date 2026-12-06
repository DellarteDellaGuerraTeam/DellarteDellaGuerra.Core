using Bannerlord.Affinities.Affairs;
using TaleWorlds.CampaignSystem;

namespace Bannerlord.Affinities.Behaviours;

/// <summary>
/// Tells, at each tick of the campaign, a consequence such as a rise in degree whose cause was
/// never told, so that it waits for its cause within one call and never longer.
/// </summary>
public sealed class TidingsCampaignBehavior : CampaignBehaviorBase
{
    private readonly Notifier _notifier;

    public TidingsCampaignBehavior(Notifier notifier)
    {
        _notifier = notifier;
    }

    public override void RegisterEvents()
    {
        CampaignEvents.TickEvent.AddNonSerializedListener(this, OnTick);
    }

    public override void SyncData(IDataStore dataStore)
    {
    }

    private void OnTick(float dt)
    {
        _notifier.TellConsequences();
    }
}

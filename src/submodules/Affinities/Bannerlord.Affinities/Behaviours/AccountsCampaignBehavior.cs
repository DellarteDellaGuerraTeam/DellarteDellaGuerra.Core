using Bannerlord.Affinities.Domain.Accounts;
using TaleWorlds.CampaignSystem;

namespace Bannerlord.Affinities.Behaviours;

/// <summary>
/// Closes the books at the end of each day's round, after the manors, offices and affinities have
/// been reviewed, so the clan finances read accounts that match the world.
/// </summary>
public sealed class AccountsCampaignBehavior : CampaignBehaviorBase
{
    private readonly Muster _muster;
    private readonly CloseDayUseCase _closeDayUseCase;

    public AccountsCampaignBehavior(Muster muster, CloseDayUseCase closeDayUseCase)
    {
        _muster = muster;
        _closeDayUseCase = closeDayUseCase;
    }

    public override void RegisterEvents()
    {
        CampaignEvents.DailyTickEvent.AddNonSerializedListener(this, OnDailyTick);
    }

    public override void SyncData(IDataStore dataStore)
    {
    }

    private void OnDailyTick()
    {
        if (_muster.IsReady)
        {
            _closeDayUseCase.Execute();
        }
    }
}

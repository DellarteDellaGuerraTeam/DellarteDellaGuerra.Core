using System.Collections.Generic;
using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Duties;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;

namespace Bannerlord.Affinities.Behaviours;

/// <summary>
/// The round of the player's duties: each day it lays, warns of and lapses them. A fight won does
/// a duty of the field through the deeds behaviour, so that one fight earns one reward.
/// </summary>
public sealed class DutyRoundCampaignBehavior : CampaignBehaviorBase
{
    private readonly Muster _muster;
    private readonly CampaignLookup _campaignLookup;
    private readonly DutyRoundUseCase _dutyRoundUseCase;
    private readonly DutyTidings _dutyTidings;

    public DutyRoundCampaignBehavior(
        Muster muster,
        CampaignLookup campaignLookup,
        DutyRoundUseCase dutyRoundUseCase,
        DutyTidings dutyTidings)
    {
        _muster = muster;
        _campaignLookup = campaignLookup;
        _dutyRoundUseCase = dutyRoundUseCase;
        _dutyTidings = dutyTidings;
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
        if (!_muster.IsReady || _campaignLookup.PlayerHeroId is null || _campaignLookup.PlayerClanId is null)
        {
            return;
        }

        IReadOnlyList<DutyEvent> dutyEvents = _dutyRoundUseCase.Execute(
            _campaignLookup.PlayerHeroId, _campaignLookup.PlayerClanId, _campaignLookup.Today);
        _dutyTidings.Tell(dutyEvents);
    }
}

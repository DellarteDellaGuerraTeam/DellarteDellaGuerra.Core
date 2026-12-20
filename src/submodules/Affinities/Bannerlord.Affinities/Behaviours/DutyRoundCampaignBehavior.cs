using System.Collections.Generic;
using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Duties;
using Bannerlord.Affinities.Domain.Jurisdiction;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.Core;

namespace Bannerlord.Affinities.Behaviours;

/// <summary>
/// The round of the player's duties: each day it lays, warns of and lapses them; after each fight
/// the player wins it does the duties of the field in the shire where the fight was, a fight won
/// over bandits as the "peace kept" deed reads one, or over a realm at war with his.
/// </summary>
public sealed class DutyRoundCampaignBehavior : CampaignBehaviorBase
{
    private readonly Muster _muster;
    private readonly CampaignLookup _campaignLookup;
    private readonly Whereabouts _whereabouts;
    private readonly DutyRoundUseCase _dutyRoundUseCase;
    private readonly DutyTidings _dutyTidings;
    private readonly DutyAffairs _dutyAffairs;
    private readonly Notifier _notifier;

    public DutyRoundCampaignBehavior(
        Muster muster,
        CampaignLookup campaignLookup,
        Whereabouts whereabouts,
        DutyRoundUseCase dutyRoundUseCase,
        DutyTidings dutyTidings,
        DutyAffairs dutyAffairs,
        Notifier notifier)
    {
        _muster = muster;
        _campaignLookup = campaignLookup;
        _whereabouts = whereabouts;
        _dutyRoundUseCase = dutyRoundUseCase;
        _dutyTidings = dutyTidings;
        _dutyAffairs = dutyAffairs;
        _notifier = notifier;
    }

    public override void RegisterEvents()
    {
        CampaignEvents.DailyTickEvent.AddNonSerializedListener(this, OnDailyTick);
        CampaignEvents.OnPlayerBattleEndEvent.AddNonSerializedListener(this, OnPlayerBattleEnd);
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

    private void OnPlayerBattleEnd(MapEvent mapEvent)
    {
        if (!_muster.IsReady || !mapEvent.HasWinner || mapEvent.WinningSide != mapEvent.PlayerSide || _campaignLookup.PlayerHeroId is null)
        {
            return;
        }

        BattleSideEnum enemySide = mapEvent.PlayerSide == BattleSideEnum.Attacker ? BattleSideEnum.Defender : BattleSideEnum.Attacker;
        IFaction? enemy = mapEvent.GetMapEventSide(enemySide).MapFaction;
        bool bandits = enemy?.IsBanditFaction == true;
        bool enemies = enemy is not null && !bandits && Hero.MainHero.MapFaction is { } own
                       && FactionManager.IsAtWarAgainstFaction(own, enemy);
        Shire? shire = _whereabouts.ShireAt(mapEvent.Position.ToVec2());

        if (shire is null || (!bandits && !enemies))
        {
            return;
        }

        foreach (string done in _dutyAffairs.FoughtIn(shire.Id, bandits, enemies))
        {
            _notifier.Announce(done);
        }
    }
}

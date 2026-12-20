using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Estates;
using Bannerlord.Affinities.Domain.Retaining.Port;
using Bannerlord.Affinities.Domain.Talk;
using Microsoft.Extensions.Logging;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Settlements;

namespace Bannerlord.Affinities.Behaviours;

/// <summary>
/// The round of the manors: each day the demesnes follow their lords and forfeitures fall due;
/// each week the richest lords go to the land market. A demesne also follows its lord the moment
/// a seat changes hands, so the new lord holds it at once; the daily look stays as the safety net.
/// </summary>
public sealed class EstateRoundCampaignBehavior : CampaignBehaviorBase
{
    private const int BuyersPerWeek = 6;

    private readonly CampaignLookup _campaignLookup;
    private readonly Muster _muster;
    private readonly IOverlords _overlords;
    private readonly ReviewManorsUseCase _reviewManorsUseCase;
    private readonly LordsBuyManorsUseCase _lordsBuyManorsUseCase;
    private readonly Notifier _notifier;
    private readonly ILogger<EstateRoundCampaignBehavior> _logger;
    private readonly RoundGossip _roundGossip;

    public EstateRoundCampaignBehavior(
        CampaignLookup campaignLookup,
        Muster muster,
        IOverlords overlords,
        ReviewManorsUseCase reviewManorsUseCase,
        LordsBuyManorsUseCase lordsBuyManorsUseCase,
        Notifier notifier,
        ILogger<EstateRoundCampaignBehavior> logger,
        RoundGossip roundGossip)
    {
        _campaignLookup = campaignLookup;
        _muster = muster;
        _overlords = overlords;
        _reviewManorsUseCase = reviewManorsUseCase;
        _lordsBuyManorsUseCase = lordsBuyManorsUseCase;
        _notifier = notifier;
        _logger = logger;
        _roundGossip = roundGossip;
    }

    public override void RegisterEvents()
    {
        CampaignEvents.DailyTickEvent.AddNonSerializedListener(this, OnDailyTick);
        CampaignEvents.WeeklyTickEvent.AddNonSerializedListener(this, OnWeeklyTick);
        CampaignEvents.OnSettlementOwnerChangedEvent.AddNonSerializedListener(this, OnSettlementOwnerChanged);
    }

    public override void SyncData(IDataStore dataStore)
    {
    }

    private void OnDailyTick()
    {
        _muster.Run();

        if (!_muster.IsReady)
        {
            return;
        }

        foreach (Manor manor in _reviewManorsUseCase.Execute(_campaignLookup.Today))
        {
            if (manor.HolderClanId == _campaignLookup.PlayerClanId)
            {
                _notifier.Announce(manor.Name + " is forfeit: you stayed at war with the lord of its village too long.");
            }
        }
    }

    private void OnSettlementOwnerChanged(
        Settlement settlement,
        bool openToClaim,
        Hero newOwner,
        Hero oldOwner,
        Hero capturerHero,
        ChangeOwnerOfSettlementAction.ChangeOwnerOfSettlementDetail detail)
    {
        if (!_muster.IsReady)
        {
            return;
        }

        _reviewManorsUseCase.FollowTheLords();
    }

    private void OnWeeklyTick()
    {
        if (!_muster.IsReady)
        {
            return;
        }

        string? playerClanId = _campaignLookup.PlayerClanId;

        List<string> buyers = _overlords.GetHouses()
            .Where(clanId => clanId != playerClanId)
            .OrderByDescending(clanId => _campaignLookup.Clan(clanId)?.Leader?.Gold ?? 0)
            .Take(BuyersPerWeek)
            .ToList();

        IReadOnlyList<Manor> bought = _lordsBuyManorsUseCase.Execute(buyers, playerClanId);
        _logger.LogInformation("Affinities week: {Bought} manors bought by lords.", bought.Count);
        _roundGossip.OfManorsBought(bought, _campaignLookup.Today);
    }
}

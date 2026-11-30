using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Domain.Retaining.Port;
using Microsoft.Extensions.Logging;
using TaleWorlds.CampaignSystem;

namespace Bannerlord.Affinities.Behaviours;

/// <summary>
/// The round of the affinities: each week lords who cannot show a week of their fees are thought
/// the worse of, retainers leave lords who lost their name for good lordship or their realm, houses
/// that serve nobody look for a lord, and a few change livery for a lord with a clearly better
/// name. The player is told when his fees go unpaid, when a house leaves his own service or enters
/// it, and when more houses than the week before would take his fee.
/// </summary>
public sealed class AffinityRoundCampaignBehavior : CampaignBehaviorBase
{
    private readonly CampaignLookup _campaignLookup;
    private readonly Muster _muster;
    private readonly IOverlords _overlords;
    private readonly JudgeUnpaidFeesUseCase _judgeUnpaidFeesUseCase;
    private readonly ReviewAffinitiesUseCase _reviewAffinitiesUseCase;
    private readonly LordsRetainUseCase _lordsRetainUseCase;
    private readonly Suitors _suitors;
    private readonly GoodLordship _goodLordship;
    private readonly Notifier _notifier;
    private readonly Names _names;
    private readonly ILogger<AffinityRoundCampaignBehavior> _logger;
    private int _suitorsLastWeek;

    public AffinityRoundCampaignBehavior(
        CampaignLookup campaignLookup,
        Muster muster,
        IOverlords overlords,
        JudgeUnpaidFeesUseCase judgeUnpaidFeesUseCase,
        ReviewAffinitiesUseCase reviewAffinitiesUseCase,
        LordsRetainUseCase lordsRetainUseCase,
        Suitors suitors,
        GoodLordship goodLordship,
        Notifier notifier,
        Names names,
        ILogger<AffinityRoundCampaignBehavior> logger)
    {
        _campaignLookup = campaignLookup;
        _muster = muster;
        _overlords = overlords;
        _judgeUnpaidFeesUseCase = judgeUnpaidFeesUseCase;
        _reviewAffinitiesUseCase = reviewAffinitiesUseCase;
        _lordsRetainUseCase = lordsRetainUseCase;
        _suitors = suitors;
        _goodLordship = goodLordship;
        _notifier = notifier;
        _names = names;
        _logger = logger;
    }

    public override void RegisterEvents()
    {
        CampaignEvents.WeeklyTickEvent.AddNonSerializedListener(this, OnWeeklyTick);
    }

    public override void SyncData(IDataStore dataStore)
    {
    }

    private void OnWeeklyTick()
    {
        if (!_muster.IsReady)
        {
            return;
        }

        string? playerClanId = _campaignLookup.PlayerClanId;
        IReadOnlyList<string> unpaid = _judgeUnpaidFeesUseCase.Execute();
        AffinityReview review = _reviewAffinitiesUseCase.Execute(playerClanId);
        RetainingRound round = _lordsRetainUseCase.Execute(_overlords.GetHouses(), playerClanId, _campaignLookup.Today);
        _logger.LogInformation("Affinities week: {Unpaid} lords judged for fees unpaid.", unpaid.Count);
        _logger.LogInformation(
            "Affinities week: {Ended} indentures ended for a poor name and {Parted} for a lord of another realm, "
            + "{Sealed} sealed, {Changed} of them by houses changing lords.",
            review.NameSunk.Count, review.RealmParted.Count, round.Sealed.Count, round.Left.Count);

        if (playerClanId is not null && unpaid.Contains(playerClanId))
        {
            _notifier.Announce("Your retainers' fees go unpaid. Your name for good lordship falls to "
                               + _goodLordship.ScoreOf(playerClanId) + ".");
        }

        TellOfHousesLost(review, playerClanId);

        foreach (Indenture indenture in round.Left.Where(left => left.LordClanId == playerClanId))
        {
            string newLordClanId = round.Sealed.First(sealedIndenture =>
                sealedIndenture.RetainerClanId == indenture.RetainerClanId).LordClanId;
            _notifier.Announce(_names.Patron(indenture.RetainerClanId) + " leave your service for the livery of "
                               + _names.Patron(newLordClanId) + ", whose name for good lordship stands higher.");
        }

        foreach (Indenture indenture in round.Sealed)
        {
            if (indenture.LordClanId == playerClanId)
            {
                _notifier.Announce(_names.Patron(indenture.RetainerClanId) + " take your fee and join your affinity.");
            }
        }

        TellOfNewSuitors(playerClanId);
    }

    private void TellOfHousesLost(AffinityReview review, string? playerClanId)
    {
        foreach (Indenture indenture in review.RealmParted.Where(ended => ended.LordClanId == playerClanId))
        {
            _notifier.Announce(_names.Patron(indenture.RetainerClanId)
                               + " leave your service: you are no longer of their realm.");
        }

        foreach (Indenture indenture in review.NameSunk.Where(ended => ended.LordClanId == playerClanId))
        {
            _notifier.Announce(_names.Patron(indenture.RetainerClanId)
                               + " leave your service: your name for good lordship has sunk too low.");
        }
    }

    /// <summary>The count of last week is kept in memory only, so the first week after a load speaks afresh.</summary>
    private void TellOfNewSuitors(string? playerClanId)
    {
        int suitors = playerClanId is null ? 0 : _suitors.Of(playerClanId).Count;

        if (suitors > 0 && suitors > _suitorsLastWeek)
        {
            _notifier.Announce(suitors == 1 ? "1 house would take your fee." : suitors + " houses would take your fee.");
        }

        _suitorsLastWeek = suitors;
    }
}

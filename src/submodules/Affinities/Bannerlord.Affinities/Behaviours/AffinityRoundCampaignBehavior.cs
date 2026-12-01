using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Domain.Retaining.Port;
using Bannerlord.Affinities.Domain.Standing;
using Microsoft.Extensions.Logging;
using TaleWorlds.CampaignSystem;

namespace Bannerlord.Affinities.Behaviours;

/// <summary>
/// The round of the affinities: each week lords who cannot show a week of their fees are thought
/// the worse of, retainers leave lords who lost their name for good lordship or their realm or whom
/// they have outgrown, lords dub the esquires of their livery who won a battle at their side,
/// fees are re-rated to each retainer's degree, houses that serve nobody look
/// for a lord, and a few change livery for a lord with a clearly better name. The player is told
/// when his fees go unpaid, when a house leaves his own service or enters it or draws a new fee,
/// and when more houses than the week before would take his fee.
/// </summary>
public sealed class AffinityRoundCampaignBehavior : CampaignBehaviorBase
{
    private readonly CampaignLookup _campaignLookup;
    private readonly Muster _muster;
    private readonly IOverlords _overlords;
    private readonly JudgeUnpaidFeesUseCase _judgeUnpaidFeesUseCase;
    private readonly ReviewAffinitiesUseCase _reviewAffinitiesUseCase;
    private readonly LordsDubUseCase _lordsDubUseCase;
    private readonly ReRateFeesUseCase _reRateFeesUseCase;
    private readonly LordsRetainUseCase _lordsRetainUseCase;
    private readonly Suitors _suitors;
    private readonly GoodLordship _goodLordship;
    private readonly DignityRoll _dignityRoll;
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
        LordsDubUseCase lordsDubUseCase,
        ReRateFeesUseCase reRateFeesUseCase,
        LordsRetainUseCase lordsRetainUseCase,
        Suitors suitors,
        GoodLordship goodLordship,
        DignityRoll dignityRoll,
        Notifier notifier,
        Names names,
        ILogger<AffinityRoundCampaignBehavior> logger)
    {
        _campaignLookup = campaignLookup;
        _muster = muster;
        _overlords = overlords;
        _judgeUnpaidFeesUseCase = judgeUnpaidFeesUseCase;
        _reviewAffinitiesUseCase = reviewAffinitiesUseCase;
        _lordsDubUseCase = lordsDubUseCase;
        _reRateFeesUseCase = reRateFeesUseCase;
        _lordsRetainUseCase = lordsRetainUseCase;
        _suitors = suitors;
        _goodLordship = goodLordship;
        _dignityRoll = dignityRoll;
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
        IReadOnlyList<Indenture> dubbed = _lordsDubUseCase.Execute(playerClanId, _campaignLookup.Today);
        IReadOnlyList<Indenture> reRated = _reRateFeesUseCase.Execute();
        RetainingRound round = _lordsRetainUseCase.Execute(_overlords.GetHouses(), playerClanId, _campaignLookup.Today);
        _logger.LogInformation(
            "Affinities week: {Unpaid} lords judged for fees unpaid, {Dubbed} esquires dubbed by their lords, "
            + "{ReRated} fees re-rated to the retainer's degree.",
            unpaid.Count, dubbed.Count, reRated.Count);
        _logger.LogInformation(
            "Affinities week: {Ended} indentures ended for a poor name, {Parted} for a lord of another realm and "
            + "{Outgrown} for a retainer above his lord, {Sealed} sealed, {Changed} of them by houses changing lords.",
            review.NameSunk.Count, review.RealmParted.Count, review.Outgrown.Count, round.Sealed.Count, round.Left.Count);

        if (playerClanId is not null && unpaid.Contains(playerClanId))
        {
            _notifier.Announce("Your retainers' fees go unpaid. Your name for good lordship falls to "
                               + _goodLordship.ScoreOf(playerClanId) + ".");
        }

        TellOfHousesLost(review, playerClanId);
        TellOfFeesReRated(reRated, playerClanId);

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

        foreach (Indenture indenture in review.Outgrown.Where(ended => ended.LordClanId == playerClanId))
        {
            _notifier.Announce(_names.Patron(indenture.RetainerClanId) + " leave your service: they stand above you now.");
        }

        foreach (Indenture indenture in review.NameSunk.Where(ended => ended.LordClanId == playerClanId))
        {
            _notifier.Announce(_names.Patron(indenture.RetainerClanId)
                               + " leave your service: your name for good lordship has sunk too low.");
        }
    }

    private void TellOfFeesReRated(IReadOnlyList<Indenture> reRated, string? playerClanId)
    {
        foreach (Indenture indenture in reRated.Where(each => each.LordClanId == playerClanId))
        {
            string degree = _names.ADegree(_dignityRoll.Of(indenture.RetainerClanId));
            _notifier.Announce(_names.Patron(indenture.RetainerClanId) + " are " + degree + "'s house now and draw "
                               + degree + "'s fee of " + indenture.AnnualFee + " a year.");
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

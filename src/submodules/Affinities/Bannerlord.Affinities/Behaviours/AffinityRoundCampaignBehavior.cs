using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Offices;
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
/// for a lord, and a few change livery for a lord with a clearly better name. An indenture also
/// ends when the lord's house or the retainer's is no more. The player is told when his fees go
/// unpaid, when a house leaves his own service, with the offices of his gift it gives up, or
/// enters it or draws a new fee, when his own indenture is ended, and when more houses than the
/// week before would take his fee: that count waits for the first hour after the weekly tick, so
/// that it sees the week's changes made by every round, as the ledger does.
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
    private readonly IIndentureRepository _indentureRepository;
    private readonly FeeWords _feeWords;
    private readonly RetainersPaidWords _retainersPaidWords;
    private readonly LordsRetainUseCase _lordsRetainUseCase;
    private readonly SuitorTidings _suitorTidings;
    private readonly OfficesGivenBack _officesGivenBack;
    private readonly GoodLordship _goodLordship;
    private readonly DignityRoll _dignityRoll;
    private readonly ReviewTidings _reviewTidings;
    private readonly Notifier _notifier;
    private readonly Names _names;
    private readonly ILogger<AffinityRoundCampaignBehavior> _logger;

    public AffinityRoundCampaignBehavior(
        CampaignLookup campaignLookup,
        Muster muster,
        IOverlords overlords,
        JudgeUnpaidFeesUseCase judgeUnpaidFeesUseCase,
        ReviewAffinitiesUseCase reviewAffinitiesUseCase,
        LordsDubUseCase lordsDubUseCase,
        ReRateFeesUseCase reRateFeesUseCase,
        IIndentureRepository indentureRepository,
        FeeWords feeWords,
        RetainersPaidWords retainersPaidWords,
        LordsRetainUseCase lordsRetainUseCase,
        SuitorTidings suitorTidings,
        OfficesGivenBack officesGivenBack,
        GoodLordship goodLordship,
        DignityRoll dignityRoll,
        ReviewTidings reviewTidings,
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
        _indentureRepository = indentureRepository;
        _feeWords = feeWords;
        _retainersPaidWords = retainersPaidWords;
        _lordsRetainUseCase = lordsRetainUseCase;
        _suitorTidings = suitorTidings;
        _officesGivenBack = officesGivenBack;
        _goodLordship = goodLordship;
        _dignityRoll = dignityRoll;
        _reviewTidings = reviewTidings;
        _notifier = notifier;
        _names = names;
        _logger = logger;
    }

    public override void RegisterEvents()
    {
        CampaignEvents.WeeklyTickEvent.AddNonSerializedListener(this, OnWeeklyTick);
        CampaignEvents.HourlyTickEvent.AddNonSerializedListener(this, OnHourlyTick);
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

        // The round empties the offices a leaving house held of the player, so they are noted first.
        IReadOnlyDictionary<string, IReadOnlyList<Office>> giftsNoted = _officesGivenBack.Note(playerClanId);
        IReadOnlyList<string> unpaid = _judgeUnpaidFeesUseCase.Execute();
        AffinityReview review = _reviewAffinitiesUseCase.Execute(playerClanId);
        IReadOnlyList<Indenture> dubbed = _lordsDubUseCase.Execute(playerClanId, _campaignLookup.Today);
        int? playerFee = playerClanId is null ? null : _indentureRepository.FindByRetainer(playerClanId)?.AnnualFee;
        IReadOnlyList<Indenture> reRated = _reRateFeesUseCase.Execute();
        RetainingRound round = _lordsRetainUseCase.Execute(_overlords.GetHouses(), playerClanId, _campaignLookup.Today);
        _logger.LogInformation(
            "Affinities week: {Unpaid} lords judged for fees unpaid, {Dubbed} esquires dubbed by their lords, "
            + "{ReRated} fees re-rated to the retainer's degree.",
            unpaid.Count, dubbed.Count, reRated.Count);
        _logger.LogInformation(
            "Affinities week: {Ended} indentures ended for a poor name, {Parted} for a lord of another realm, "
            + "{Outgrown} for a retainer above his lord and {Gone} for a house that is no more, {Sealed} sealed, "
            + "{Changed} of them by houses changing lords.",
            review.NameSunk.Count, review.RealmParted.Count, review.Outgrown.Count, review.HouseGone.Count,
            round.Sealed.Count, round.Left.Count);

        if (playerClanId is not null && unpaid.Contains(playerClanId))
        {
            _notifier.Announce("Your retainers' fees go unpaid. Your name for good lordship falls to "
                               + _goodLordship.ScoreOf(playerClanId) + ".");
        }

        _reviewTidings.Tell(review, giftsNoted);
        TellOfFeesReRated(reRated, playerClanId);
        TellOfOwnFeeReRated(reRated, playerClanId, playerFee);

        foreach (Indenture indenture in round.Left.Where(left => left.LordClanId == playerClanId))
        {
            string newLordClanId = round.Sealed.First(sealedIndenture =>
                sealedIndenture.RetainerClanId == indenture.RetainerClanId).LordClanId;
            _notifier.Announce(_names.Patron(indenture.RetainerClanId) + " leaves your service for the livery of "
                               + _names.Patron(newLordClanId) + ", whose name for good lordship stands higher.");
            _officesGivenBack.Tell(giftsNoted, indenture.RetainerClanId);
        }

        foreach (Indenture indenture in round.Sealed)
        {
            if (indenture.LordClanId == playerClanId)
            {
                _notifier.Announce(_names.Patron(indenture.RetainerClanId) + " takes your fee and joins your affinity.");
            }
        }

        TellOfRetainersPaid(playerClanId, unpaid, review, round);
        _suitorTidings.CountWhenTheWeekIsDone();
    }

    private void TellOfRetainersPaid(
        string? playerClanId, IReadOnlyList<string> unpaid, AffinityReview review, RetainingRound round)
    {
        if (playerClanId is null)
        {
            return;
        }

        bool anyLeft = review.NameSunk.Concat(review.RealmParted).Concat(review.Outgrown).Concat(review.HouseGone)
            .Concat(round.Left)
            .Any(indenture => indenture.LordClanId == playerClanId);
        IReadOnlyList<Indenture> kept = _indentureRepository.GetByLord(playerClanId)
            .Where(indenture => indenture.RetainerClanId != playerClanId)
            .ToList();
        string? tidings = _retainersPaidWords.ForTheWeek(kept, unpaid.Contains(playerClanId), anyLeft);

        if (tidings is not null)
        {
            _notifier.Announce(tidings);
        }
    }

    private void OnHourlyTick()
    {
        if (!_muster.IsReady)
        {
            return;
        }

        _suitorTidings.TellIfDue(_campaignLookup.PlayerClanId);
    }

    private void TellOfFeesReRated(IReadOnlyList<Indenture> reRated, string? playerClanId)
    {
        foreach (Indenture indenture in reRated.Where(each => each.LordClanId == playerClanId))
        {
            string degree = _names.ADegree(_dignityRoll.Of(indenture.RetainerClanId));
            _notifier.Announce(_names.Patron(indenture.RetainerClanId) + " is " + degree + "'s house now and draws "
                               + degree + "'s fee of " + indenture.AnnualFee + " a year.");
        }
    }

    private void TellOfOwnFeeReRated(IReadOnlyList<Indenture> reRated, string? playerClanId, int? previousFee)
    {
        Indenture? own = reRated.FirstOrDefault(each => each.RetainerClanId == playerClanId);

        if (own is null || previousFee is null)
        {
            return;
        }

        string? tidings = _feeWords.ToTheRetainer(own, previousFee.Value, _dignityRoll.Of(own.RetainerClanId));

        if (tidings is not null)
        {
            _notifier.Announce(tidings);
        }
    }
}

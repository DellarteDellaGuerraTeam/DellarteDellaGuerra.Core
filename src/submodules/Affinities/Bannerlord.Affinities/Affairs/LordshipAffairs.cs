using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Offices.Port;
using Bannerlord.Affinities.Domain.Patronage;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Domain.Retaining.Port;
using Bannerlord.Affinities.Domain.Talk;
using Bannerlord.Affinities.Domain.Talk.Port;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// What the player does as a lord: retaining a house that would take his fee, and dismissing one
/// that wears his livery.
/// </summary>
public sealed class LordshipAffairs
{
    private readonly CampaignLookup _campaignLookup;
    private readonly IOfficeRepository _officeRepository;
    private readonly Affinity _affinity;
    private readonly Suitors _suitors;
    private readonly GoodLordship _goodLordship;
    private readonly SealIndentureUseCase _sealIndentureUseCase;
    private readonly RetainSuitorUseCase _retainSuitorUseCase;
    private readonly BreakIndentureUseCase _breakIndentureUseCase;
    private readonly PromiseBond _promiseBond;
    private readonly OfficesGivenBack _officesGivenBack;
    private readonly Names _names;
    private readonly IRumourMill _rumourMill;

    public LordshipAffairs(
        CampaignLookup campaignLookup,
        IOfficeRepository officeRepository,
        Affinity affinity,
        Suitors suitors,
        GoodLordship goodLordship,
        SealIndentureUseCase sealIndentureUseCase,
        RetainSuitorUseCase retainSuitorUseCase,
        BreakIndentureUseCase breakIndentureUseCase,
        PromiseBond promiseBond,
        OfficesGivenBack officesGivenBack,
        Names names,
        IRumourMill rumourMill)
    {
        _campaignLookup = campaignLookup;
        _officeRepository = officeRepository;
        _affinity = affinity;
        _suitors = suitors;
        _goodLordship = goodLordship;
        _sealIndentureUseCase = sealIndentureUseCase;
        _retainSuitorUseCase = retainSuitorUseCase;
        _breakIndentureUseCase = breakIndentureUseCase;
        _promiseBond = promiseBond;
        _officesGivenBack = officesGivenBack;
        _names = names;
        _rumourMill = rumourMill;
    }

    /// <summary>The houses that would take the player's fee today, the greatest first.</summary>
    public IReadOnlyList<string> SuitorClanIds() => _suitors.Of(_campaignLookup.PlayerClanId!);

    /// <summary>The yearly fee the house would be retained for.</summary>
    public int FeeOf(string clanId) => _sealIndentureUseCase.AnnualFeeOf(clanId);

    public Outcome Retain(string clanId)
    {
        string? oldLordClanId = _affinity.LordOf(clanId);
        int officesOfOldLord = _officeRepository.HeldBy(clanId).Count(office => office.GrantedByPatronId == oldLordClanId);
        RetainSuitorResult result = _retainSuitorUseCase.Execute(
            clanId, _campaignLookup.PlayerClanId!, _campaignLookup.Today);

        if (result != RetainSuitorResult.Retained)
        {
            return new Outcome(false, Refusal(result, clanId));
        }

        if (oldLordClanId is null)
        {
            _rumourMill.Spread(RumourKind.LiveryTaken, _campaignLookup.Today, clanId, _campaignLookup.PlayerClanId);
        }
        else
        {
            _rumourMill.Spread(RumourKind.LiveryChanged, _campaignLookup.Today, clanId, _campaignLookup.PlayerClanId, thingId: oldLordClanId);
        }

        return new Outcome(true, _names.Patron(clanId) + " takes your fee of " + FeeOf(clanId)
                                 + " a year and wears your livery." + GivenBack(oldLordClanId, officesOfOldLord));
    }

    /// <summary>Why the lord could not retain the house now, in the words the retain reply would use, or null when he could.</summary>
    public string? WhyNotRetain(string clanId, string lordClanId) =>
        _retainSuitorUseCase.Refusal(clanId, lordClanId) is { } refusal ? Refusal(refusal, clanId) : null;

    /// <summary>
    /// What the retain reply adds about a house that comes over from another lord: his livery and
    /// the offices of his gift go back. Empty for a house that served nobody.
    /// </summary>
    public string GivenBack(string? oldLordClanId, int offices)
    {
        if (oldLordClanId is null)
        {
            return "";
        }

        // The house is "they" here as when it is cast off, and its old lord is named, not "he": he is a house too.
        string oldLord = _names.Patron(oldLordClanId);

        return " They give back the livery of " + oldLord
               + (offices == 0 ? "." :
                   offices == 1 ? " and the office " + oldLord + " gave them." :
                   " and the " + offices + " offices " + oldLord + " gave them.");
    }

    /// <summary>Whether the player's open word of a barony holds the house, so that he cannot cast it off.</summary>
    public bool IsHeldByYourWord(string clanId) => _promiseBond.Holds(clanId);

    public Outcome Dismiss(string clanId)
    {
        string playerClanId = _campaignLookup.PlayerClanId!;

        if (_affinity.LordOf(clanId) != playerClanId)
        {
            return new Outcome(false, "That house does not wear your livery.");
        }

        if (IsHeldByYourWord(clanId))
        {
            return new Outcome(false, "Your word to " + _names.Patron(clanId) + " stands. Take it back before you cast them off.");
        }

        int nameBefore = _goodLordship.ScoreOf(playerClanId);
        List<Office> gifts = _officeRepository.HeldBy(clanId).Where(office => office.GrantedByPatronId == playerClanId).ToList();
        _breakIndentureUseCase.Execute(clanId, dismissedByLord: true, _campaignLookup.Today);
        _rumourMill.Spread(RumourKind.CastOff, _campaignLookup.Today, clanId, playerClanId);

        return new Outcome(true, "You cast off " + _names.Patron(clanId) + ". " + _officesGivenBack.WithTheLivery(gifts) + " "
                                 + "Your name for good lordship falls from " + nameBefore + " to "
                                 + _goodLordship.ScoreOf(playerClanId) + ".");
    }

    private string Refusal(RetainSuitorResult result, string clanId) =>
        result == RetainSuitorResult.CannotPay ? "You cannot show them a season's fee: " + _retainSuitorUseCase.SeasonFeeOf(clanId) + " denars." :
        result == RetainSuitorResult.AlreadyYours ? "They wear your livery already." :
        result == RetainSuitorResult.OtherRealm ? "They are not of your realm." :
        result == RetainSuitorResult.Unfit ? "You cannot retain them: a lord retains gentle houses of lesser degree than his own, and neither an enemy nor a lord he follows." :
        result == RetainSuitorResult.LiveryFull ? "Your livery is full. A man of your degree fees no more houses." :
        "They will not take your fee: they do not think well enough of your name.";
}

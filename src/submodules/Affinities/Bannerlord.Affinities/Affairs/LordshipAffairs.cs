using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Offices.Port;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Domain.Retaining.Port;
using Bannerlord.Affinities.Domain.Standing;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// What the player does as a lord: retaining a house that would take his fee, and dismissing one
/// that wears his livery.
/// </summary>
public sealed class LordshipAffairs
{
    private readonly CampaignLookup _campaignLookup;
    private readonly IRealms _realms;
    private readonly IOfficeRepository _officeRepository;
    private readonly Affinity _affinity;
    private readonly Suitors _suitors;
    private readonly GoodLordship _goodLordship;
    private readonly DignityRoll _dignityRoll;
    private readonly RetainingRules _retainingRules;
    private readonly SealIndentureUseCase _sealIndentureUseCase;
    private readonly RetainSuitorUseCase _retainSuitorUseCase;
    private readonly BreakIndentureUseCase _breakIndentureUseCase;
    private readonly Names _names;

    public LordshipAffairs(
        CampaignLookup campaignLookup,
        IRealms realms,
        IOfficeRepository officeRepository,
        Affinity affinity,
        Suitors suitors,
        GoodLordship goodLordship,
        DignityRoll dignityRoll,
        RetainingRules retainingRules,
        SealIndentureUseCase sealIndentureUseCase,
        RetainSuitorUseCase retainSuitorUseCase,
        BreakIndentureUseCase breakIndentureUseCase,
        Names names)
    {
        _campaignLookup = campaignLookup;
        _realms = realms;
        _officeRepository = officeRepository;
        _affinity = affinity;
        _suitors = suitors;
        _goodLordship = goodLordship;
        _dignityRoll = dignityRoll;
        _retainingRules = retainingRules;
        _sealIndentureUseCase = sealIndentureUseCase;
        _retainSuitorUseCase = retainSuitorUseCase;
        _breakIndentureUseCase = breakIndentureUseCase;
        _names = names;
    }

    /// <summary>The houses that would take the player's fee today, the greatest first.</summary>
    public IReadOnlyList<string> SuitorClanIds() => _suitors.Of(_campaignLookup.PlayerClanId!);

    /// <summary>The yearly fee the house would be retained for.</summary>
    public int FeeOf(string clanId) => _sealIndentureUseCase.AnnualFeeOf(clanId);

    /// <summary>Why no house would take the player's fee today.</summary>
    public string WhyNoSuitors()
    {
        string playerClanId = _campaignLookup.PlayerClanId!;

        if (_realms.RealmOf(playerClanId) is null)
        {
            return "You belong to no realm. A house takes the fee of a lord of its own realm.";
        }

        if (!_suitors.HasRoom(playerClanId))
        {
            Dignity degree = _dignityRoll.Of(playerClanId);
            int most = _retainingRules.MostRetainersFor(degree);

            return "Your livery is full: " + _names.ADegree(degree) + " fees " + most
                   + (most == 1 ? " house" : " houses") + " at most.";
        }

        int name = _goodLordship.ScoreOf(playerClanId);

        if (name < _retainingRules.LeaveBelowGoodLordship)
        {
            return "Your name for good lordship stands at " + name + ". A house that serves nobody will not take the fee of a lord "
                   + "whose name is below " + _retainingRules.LeaveBelowGoodLordship
                   + ", and a house that serves a lord leaves him only for a clearly better one.";
        }

        return "No house of lesser degree in your realm would take your fee today. A house that serves a lord "
               + "leaves him only for one whose name for good lordship stands clearly higher.";
    }

    public Outcome Retain(string clanId)
    {
        string? oldLordClanId = _affinity.LordOf(clanId);
        int officesOfOldLord = _officeRepository.HeldBy(clanId).Count(office => office.GrantedByPatronId == oldLordClanId);
        RetainSuitorResult result = _retainSuitorUseCase.Execute(
            clanId, _campaignLookup.PlayerClanId!, _campaignLookup.Today);

        if (result == RetainSuitorResult.CannotPay)
        {
            return new Outcome(false, "You cannot show them a season's fee: "
                                      + _retainSuitorUseCase.SeasonFeeOf(clanId) + " denars.");
        }

        if (result != RetainSuitorResult.Retained)
        {
            return new Outcome(false, Refusal(result));
        }

        return new Outcome(true, _names.Patron(clanId) + " take your fee of " + FeeOf(clanId)
                                 + " a year and wear your livery." + GivenBack(oldLordClanId, officesOfOldLord));
    }

    private string GivenBack(string? oldLordClanId, int offices)
    {
        if (oldLordClanId is null)
        {
            return "";
        }

        return " They give back the livery of " + _names.Patron(oldLordClanId)
               + (offices == 0 ? "." : offices == 1 ? ", and the office he gave them." : ", and the " + offices + " offices he gave them.");
    }

    public Outcome Dismiss(string clanId)
    {
        string playerClanId = _campaignLookup.PlayerClanId!;

        if (_affinity.LordOf(clanId) != playerClanId)
        {
            return new Outcome(false, "That house does not wear your livery.");
        }

        int nameBefore = _goodLordship.ScoreOf(playerClanId);
        _breakIndentureUseCase.Execute(clanId, dismissedByLord: true);

        return new Outcome(true, "You cast off " + _names.Patron(clanId) + ". They give back your livery and any office you gave them. "
                                 + "Your name for good lordship falls from " + nameBefore + " to "
                                 + _goodLordship.ScoreOf(playerClanId) + ".");
    }

    private static string Refusal(RetainSuitorResult result) =>
        result == RetainSuitorResult.AlreadyYours ? "They wear your livery already." :
        result == RetainSuitorResult.OtherRealm ? "They are not of your realm." :
        result == RetainSuitorResult.Unfit ? "You cannot retain them: a lord retains gentle houses of lesser degree than his own, and neither an enemy nor a lord he follows." :
        result == RetainSuitorResult.LiveryFull ? "Your livery is full. A man of your degree fees no more houses." :
        "They will not take your fee: they do not think well enough of your name.";
}

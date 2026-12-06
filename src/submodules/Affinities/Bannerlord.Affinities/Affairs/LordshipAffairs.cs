using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Offices.Port;
using Bannerlord.Affinities.Domain.Patronage;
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
    private const int IllWilledNamed = 3;

    private const string HowANameRises =
        " A name rises with battles and wars won, a seat taken, a word kept and your own men rewarded.";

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
    private readonly PromiseBond _promiseBond;
    private readonly OfficesGivenBack _officesGivenBack;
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
        PromiseBond promiseBond,
        OfficesGivenBack officesGivenBack,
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
        _promiseBond = promiseBond;
        _officesGivenBack = officesGivenBack;
        _names = names;
    }

    /// <summary>The houses that would take the player's fee today, the greatest first.</summary>
    public IReadOnlyList<string> SuitorClanIds() => _suitors.Of(_campaignLookup.PlayerClanId!);

    /// <summary>The yearly fee the house would be retained for.</summary>
    public int FeeOf(string clanId) => _sealIndentureUseCase.AnnualFeeOf(clanId);

    /// <summary>Why no house would take the player's fee today.</summary>
    public string WhyNoSuitors() => WhyNoSuitorsOf(_campaignLookup.PlayerClanId!);

    /// <summary>Why no house would take the fee of the house today, as its head would be told.</summary>
    public string WhyNoSuitorsOf(string playerClanId)
    {
        if (_realms.RealmOf(playerClanId) is null)
        {
            return "You belong to no realm. A house takes the fee of a lord of its own realm.";
        }

        Dignity degree = _dignityRoll.Of(playerClanId);

        // A man below a knight with no gentle house beneath him retains nobody, so his name is beside the point.
        if (degree < Dignity.Knight && !_suitors.HasHousesBeneath(playerClanId))
        {
            return "A lord retains gentle houses of lesser degree than his own, and no house of your realm stands below "
                   + _names.ADegree(degree) + "'s. A knight may retain an esquire's house.";
        }

        if (!_suitors.HasRoom(playerClanId))
        {
            int most = _retainingRules.MostRetainersFor(degree);

            return "Your livery is full: " + _names.ADegree(degree) + " fees " + most
                   + (most == 1 ? " house" : " houses") + " at most.";
        }

        int name = _goodLordship.ScoreOf(playerClanId);

        if (name < _retainingRules.LeaveBelowGoodLordship)
        {
            return "Your name for good lordship stands at " + name + ". No house takes the fee of a lord whose name is below "
                   + _retainingRules.LeaveBelowGoodLordship + ".";
        }

        IReadOnlyList<string> illWilled = _suitors.KeptAwayByIllWill(playerClanId);

        // Named, and what would mend it, in few enough words for two lines of the ledger.
        if (illWilled.Count > 0)
        {
            return _names.Patrons(illWilled, IllWilledNamed) + (illWilled.Count == 1 ? " thinks" : " think")
                   + " too ill of you: their " + (illWilled.Count == 1 ? "head's" : "heads'")
                   + " relation with you must rise to " + _retainingRules.WillingnessRelation + " or more.";
        }

        return WhereTheNameStands(playerClanId, name);
    }

    /// <summary>
    /// What moves the house's name for good lordship, for its own row on the Affinity page, or null
    /// when the house could retain nobody, so that its name is beside the point.
    /// </summary>
    public string? NameForGoodLordshipOf(string clanId)
    {
        if (_dignityRoll.Of(clanId) < Dignity.Knight && !_suitors.HasHousesBeneath(clanId))
        {
            return null;
        }

        return "Houses weigh it before they take your fee." + HowANameRises
               + " It falls with battles lost, captivity, a broken word, an office taken back and fees unpaid.";
    }

    /// <summary>
    /// Where the player's name stands, the name that would win him a house today when a better
    /// name alone would, and what raises a name.
    /// </summary>
    private string WhereTheNameStands(string playerClanId, int name)
    {
        int? winningName = _suitors.LowestNameThatWinsAHouse(playerClanId);
        string standing = winningName is null
            ? "No house of lesser degree in your realm would take your fee today. Your name for good lordship stands at "
              + name + "."
            : "Your name for good lordship stands at " + name
              + ": a house that serves a lord would leave him for you at " + winningName + ".";

        return standing + HowANameRises;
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

        return new Outcome(true, _names.Patron(clanId) + " takes your fee of " + FeeOf(clanId)
                                 + " a year and wears your livery." + GivenBack(oldLordClanId, officesOfOldLord));
    }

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

        return new Outcome(true, "You cast off " + _names.Patron(clanId) + ". " + _officesGivenBack.WithTheLivery(gifts) + " "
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

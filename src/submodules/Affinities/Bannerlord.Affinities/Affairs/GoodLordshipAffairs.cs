using System.Collections.Generic;
using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Domain.Retaining.Port;
using Bannerlord.Affinities.Domain.Standing;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// What the player is told of his name for good lordship and of the houses that would not take
/// his fee: why none would, and what moves the name.
/// </summary>
public sealed class GoodLordshipAffairs
{
    private const int IllWilledNamed = 3;

    private const string HowANameRises =
        " A name rises with battles and wars won, a seat taken, a word kept and your own men rewarded.";

    private readonly CampaignLookup _campaignLookup;
    private readonly IRealms _realms;
    private readonly Suitors _suitors;
    private readonly GoodLordship _goodLordship;
    private readonly DignityRoll _dignityRoll;
    private readonly RetainingRules _retainingRules;
    private readonly Names _names;

    public GoodLordshipAffairs(
        CampaignLookup campaignLookup,
        IRealms realms,
        Suitors suitors,
        GoodLordship goodLordship,
        DignityRoll dignityRoll,
        RetainingRules retainingRules,
        Names names)
    {
        _campaignLookup = campaignLookup;
        _realms = realms;
        _suitors = suitors;
        _goodLordship = goodLordship;
        _dignityRoll = dignityRoll;
        _retainingRules = retainingRules;
        _names = names;
    }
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
}

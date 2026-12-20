using System.Collections.Generic;
using System.Linq;

namespace Bannerlord.Affinities.Affairs;

/// <summary>How a lord and the player stand, as far as he remarks on it.</summary>
public enum Bond
{
    None,
    SameLord,
    PlayerIsHisLord,
    HeIsPlayersLord,
    AtFeud
}

/// <summary>
/// What a lord says of his own house. LordName is the lord whose livery it wears, or null; an
/// office is its name with whose gift it is; the retainers are already named, three at most and
/// the rest counted. At a feud, each side is the house's lord when it has one, else the house: the
/// sides say which, so the lord can say whose feud it is. The player's own house is never named to
/// his face: LordIsYou says the lord is he, an office of his gift has "your" for its patron, and
/// YourHouseWearsMyBadge says his house is among the retainers, which then count and name the others.
/// </summary>
public record HouseFacts(
    string? LordName,
    bool RulesARealm,
    IReadOnlyList<(string Office, string Patron)> Offices,
    int RetainerCount,
    string RetainersNamed,
    Bond Bond,
    bool HisSideIsHisLord = false,
    bool YourSideIsYourLord = false,
    bool LordIsYou = false,
    bool YourHouseWearsMyBadge = false);

/// <summary>
/// The answer to "Whose livery do you wear, and what do you hold?": his lord, or that he is no
/// man's man or rules; the offices his house holds and of whose gift; the houses that wear his
/// badge; and, last, how he and the player stand.
/// </summary>
public sealed class HouseWords
{
    /// <summary>What a fact's office patron reads when the office is of the player's own gift.</summary>
    public const string YourGift = "your";

    public string Answer(HouseFacts facts)
    {
        var sentences = new List<string> { Livery(facts), Offices(facts.Offices), Badge(facts) };
        string bond = Bond(facts);

        if (bond.Length > 0)
        {
            sentences.Add(bond);
        }

        return string.Join(" ", sentences);
    }

    private static string Livery(HouseFacts facts) =>
        facts.RulesARealm ? "I rule, and wear no man's livery." :
        facts.LordIsYou ? "I wear your livery." :
        facts.LordName is not null ? "I wear " + facts.LordName + "'s livery." :
        "I am no man's man.";

    private static string Offices(IReadOnlyList<(string Office, string Patron)> offices)
    {
        if (offices.Count == 0)
        {
            return "My house holds no office.";
        }

        List<string> named = offices
            .Select(office => office.Office + ", of " + (office.Patron == YourGift ? "your" : office.Patron + "'s") + " gift")
            .ToList();

        return "My house is " + (named.Count == 1 ? named[0] : string.Join("; and ", named)) + ".";
    }

    private static string Badge(HouseFacts facts) =>
        facts.YourHouseWearsMyBadge ? YourOwnBeside(facts) :
        facts.RetainerCount == 0 ? "No house wears my badge." :
        facts.RetainerCount == 1 ? "One house wears my badge: " + facts.RetainersNamed + "." :
        facts.RetainerCount + " houses wear my badge: " + facts.RetainersNamed + ".";

    /// <summary>"2 houses wear my badge beside your own: Fitzhugh and Sutton."</summary>
    private static string YourOwnBeside(HouseFacts facts) =>
        facts.RetainerCount == 0 ? "No house but your own wears my badge." :
        facts.RetainerCount == 1 ? "One house wears my badge beside your own: " + facts.RetainersNamed + "." :
        facts.RetainerCount + " houses wear my badge beside your own: " + facts.RetainersNamed + ".";

    private static string Bond(HouseFacts facts) =>
        facts.Bond == Affairs.Bond.SameLord ? "We wear the same badge, you and I." :
        facts.Bond == Affairs.Bond.PlayerIsHisLord ? "I am your man." :
        facts.Bond == Affairs.Bond.HeIsPlayersLord ? "And you are my man." :
        facts.Bond == Affairs.Bond.AtFeud ? Feud(facts) + " Mind how you ride." :
        "";

    private static string Feud(HouseFacts facts) =>
        facts.HisSideIsHisLord && facts.YourSideIsYourLord ? "Your lord and mine are at feud." :
        facts.HisSideIsHisLord ? "My lord is at feud with you." :
        facts.YourSideIsYourLord ? "I am at feud with your lord." :
        "You and I are at feud.";
}

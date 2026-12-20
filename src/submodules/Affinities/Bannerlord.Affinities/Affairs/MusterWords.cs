using System.Collections.Generic;
using Bannerlord.Affinities.Domain.Mustering;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// What the player reads and hears of musters: the summons and how it was answered, his own call
/// to his men and its refusals, the end of his muster, and what a lord says of it to his face.
/// </summary>
public sealed class MusterWords
{
    private readonly Names _names;
    private readonly ICalendar _calendar;
    private readonly AddressWords _addressWords;

    public MusterWords(Names names, ICalendar calendar, AddressWords addressWords)
    {
        _names = names;
        _calendar = calendar;
        _addressWords = addressWords;
    }

    public string MenuOption => "Send riders to call out your affinity";

    public string CallOneLine => "Ride with me. I have need of you.";

    public string SendHomeLine => "You have my leave to go home.";

    /// <summary>The player's line to the player's own lord, with a variable for "my lord" or "my lady".</summary>
    public string AskLordLine => "You sent for me, " + _addressWords.LordlyInLine + ".";

    // A house's name takes "of" rather than "'s": "the company of MacDonald of the Isles", never "Isles's".
    public string Summoned(string lordClanId, MusterRules musterRules) =>
        _names.Patron(lordClanId) + " calls out their affinity. Join the company of " + _names.Patron(lordClanId)
        + " within " + (int)musterRules.AnswerDays + " days.";

    public string Answered(string lordClanId, int favour) =>
        "You answer the call to arms of " + _names.Patron(lordClanId) + ". Your favour with them is now " + favour + ".";

    public string Shirked(string lordClanId, int favour) =>
        "You did not answer the call to arms of " + _names.Patron(lordClanId) + " in time. Your favour with them is now "
        + favour + ", and they will not forget it.";

    public string Lapsed(string lordClanId) =>
        "The muster of " + _names.Patron(lordClanId) + " is over before you came. Nothing is held against you.";

    public string Called(IReadOnlyList<string> calledClanIds, float endDay) =>
        "Riders go out to " + (calledClanIds.Count == 1 ? "your retainer " : "your " + calledClanIds.Count + " retainers, ")
        + _names.Patrons(calledClanIds, 3) + ". They will ride with you until " + _calendar.Date(endDay) + ".";

    public string Refusal(MusterCallResult result, int daysToWait, float endDay, string retainerClanId = "") =>
        result == MusterCallResult.NoRetainers ? "You retain no house to call out." :
        result == MusterCallResult.AlreadyCalled ? "Your affinity is called out already. It stands until " + _calendar.Date(endDay) + "." :
        result == MusterCallResult.TooSoon
            ? "You called out your affinity not long ago, and men will not answer again so soon. Another call can go out in "
              + daysToWait + (daysToWait == 1 ? " day." : " days.") :
        result == MusterCallResult.NotRetainer ? _names.Patron(retainerClanId) + " does not wear your livery." :
        "";

    /// <summary>What the head of a called house answers the player, hailing him by the player's sex.</summary>
    public string RetainerRides(MusterCallResult result, bool playerIsFemale) =>
        (result == MusterCallResult.AlreadyCalled ? "I am called out already, " : "I will ride with you, ") + _addressWords.Lordly(playerIsFemale) + ".";

    public string RetainerGoesHome(bool playerIsFemale) => "Then I go home, " + _addressWords.Lordly(playerIsFemale) + ".";

    public string MusterOver(IReadOnlyList<string> idleClanIds, int goodLordship) =>
        idleClanIds.Count == 0
            ? "Your muster is over, and your men go home."
            : "Your muster is over. " + _names.Patrons(idleClanIds, 3) + " saw no fighting at your side and "
              + (idleClanIds.Count == 1 ? "thinks" : "think") + " the less of you for it. "
              + "Your name for good lordship is now " + goodLordship + ".";

    public string SentHome(string retainerClanId, bool idle, int goodLordship) =>
        idle
            ? _names.Patron(retainerClanId) + " goes home, having seen no fighting at your side, and thinks the less of you for it. "
              + "Your name for good lordship is now " + goodLordship + "."
            : _names.Patron(retainerClanId) + " goes home.";

    /// <summary>What his lord says to the player of a muster, or null when there is nothing to say.</summary>
    public string? LordSays(SummonsState state, float answerByDay) =>
        state == SummonsState.Awaited ? "I have called out my affinity. Ride in my company, and do not be later than " + _calendar.Date(answerByDay) + "." :
        state == SummonsState.Answered ? "You came when I called. I do not forget it." :
        state == SummonsState.Shirked ? "I called out my affinity, and you did not come. I will remember it." :
        null;

    public string Verdict(RideVerdict verdict) =>
        verdict == RideVerdict.Rides ? "rides to their lord" :
        verdict == RideVerdict.NoMuster ? "their lord has called no muster" :
        verdict == RideVerdict.PlayersOwnParty ? "of the player's own house: never ordered" :
        verdict == RideVerdict.NotCalled ? "not called" :
        verdict == RideVerdict.AtWarWithLord ? "at war with their lord" :
        verdict == RideVerdict.InArmy ? "in an army" :
        verdict == RideVerdict.Besieging ? "besieging" :
        verdict == RideVerdict.DefendingSeat ? "defending a besieged seat" :
        verdict == RideVerdict.Held ? "a prisoner" :
        verdict == RideVerdict.LordNotInField ? "their lord is not in the field" :
        verdict == RideVerdict.LordShutIn ? "their lord is shut in a besieged place" :
        verdict == RideVerdict.NoRoute ? "no way to their lord" :
        verdict == RideVerdict.InBattle ? "in a battle" :
        verdict == RideVerdict.ShortOfFood ? "short of food" :
        verdict == RideVerdict.ShortOfMen ? "short of men" :
        "too far from their lord";

    /// <summary>What a called party is truly seen doing, by its own orders.</summary>
    public string Sight(EscortSight sight) =>
        sight == EscortSight.WithLord ? "with their lord" :
        sight == EscortSight.RidingToLord ? "riding to their lord" :
        "kept away by other business";
}

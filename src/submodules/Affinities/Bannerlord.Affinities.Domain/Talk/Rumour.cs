namespace Bannerlord.Affinities.Domain.Talk;

/// <summary>
/// What the talk of the shire can be about. A new kind is one more name here and its words in the
/// rumour words of the game layer. What each field of a <see cref="Rumour"/> holds for a kind:
/// <list type="bullet">
/// <item>LiveryTaken, LiveryLeft, CastOff: the house, and the lord whose livery it is.</item>
/// <item>LiveryChanged: the house, its new lord, and its old lord as the thing.</item>
/// <item>Dubbed: the house whose head was knighted, and the lord who did it.</item>
/// <item>OfficeGiven, OfficeTakenBack: the holder, the patron, the office's seat and the office.</item>
/// <item>OfficeVacant: the patron whose gift it is, the office's seat and the office.</item>
/// <item>ManorBought: the buyer, the village and the manor.</item>
/// <item>BaronyPromised, PromiseKept, PromiseBroken: the promised house, the lord and the barony.</item>
/// <item>NameSunk: the lord whose name for good lordship sank below the leaving mark.</item>
/// <item>TurnedOutForNeglect: the officer, the patron, the office's seat and the office.</item>
/// <item>JudgementSold: the officer, the house the judgement went to, the court's place and the office.</item>
/// <item>MusterCalled: the lord who called out the affinity, and the house it rides against, if any.</item>
/// <item>QuarrelBegun: the house that went to law, the house it is at law with, the place and the thing.</item>
/// <item>QuarrelSettled: the house that won, the house that lost, the place and the thing.</item>
/// <item>QuarrelLoveDay: the two houses made friends at a love-day, the place and the thing.</item>
/// </list>
/// </summary>
public enum RumourKind
{
    LiveryTaken,
    LiveryChanged,
    LiveryLeft,
    CastOff,
    Dubbed,
    OfficeGiven,
    OfficeTakenBack,
    OfficeVacant,
    ManorBought,
    BaronyPromised,
    PromiseKept,
    PromiseBroken,
    NameSunk,
    TurnedOutForNeglect,
    JudgementSold,
    MusterCalled,
    QuarrelBegun,
    QuarrelSettled,
    QuarrelLoveDay
}

/// <summary>
/// One thing people say of the houses. Serial tells rumours apart, so that what the player has
/// heard can be remembered. ShireId and RealmId are where it is talked of, read when it was spread:
/// a house that changes realm later does not carry its old news with it.
/// </summary>
public record Rumour(
    int Serial,
    float Day,
    RumourKind Kind,
    string HouseId,
    string? OtherHouseId = null,
    string? PlaceId = null,
    string? ThingId = null,
    string? ShireId = null,
    string? RealmId = null);

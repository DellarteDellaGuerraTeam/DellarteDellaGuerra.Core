namespace Bannerlord.Affinities.Domain.Quarrels;

/// <summary>How a quarrel touches the player, which decides what he is asked and how it ends.</summary>
public enum QuarrelPart
{
    /// <summary>Two other houses: settled by the weight of their lords.</summary>
    None,

    /// <summary>A house of the player's livery is the first party; it asks his maintenance.</summary>
    HisMan,

    /// <summary>The player's own manor or office is the thing; the player's house is the first party.</summary>
    HisHolding,

    /// <summary>Two other houses, in a shire where the player is sheriff or justice: it comes before him.</summary>
    HisCourt
}

/// <summary>
/// Two neighbouring houses at law over a thing at a place of a shire. ThingId is the kind of thing
/// ("mill", "wood", "boundary", "wardship", "fishery"), or the id of the manor or office the
/// first house holds when HoldingId names it. RightWithFirst says with whom the right seems to lie
/// when it comes to court. The day it is settled by the weight of the lords, unless something
/// settles it before, and the day it is over whatever happens, are drawn when it begins.
/// AskedLord is set when the player, holding the thing, has said he will ask his lord's maintenance.
/// </summary>
public sealed record Quarrel(
    int Id,
    string FirstHouseId,
    string SecondHouseId,
    string ThingId,
    string PlaceId,
    string ShireId,
    float StartDay,
    float SettleDay,
    float LapseDay,
    bool RightWithFirst,
    QuarrelPart Part = QuarrelPart.None,
    string? HoldingId = null,
    bool AskedLord = false)
{
    public bool Involves(string clanId) => FirstHouseId == clanId || SecondHouseId == clanId;

    public string OtherThan(string clanId) => FirstHouseId == clanId ? SecondHouseId : FirstHouseId;

    public bool TouchesThePlayer => Part == QuarrelPart.HisMan || Part == QuarrelPart.HisHolding;
}

/// <summary>How a quarrel ended: who won (null when nobody did) and in what way.</summary>
public enum QuarrelEndKind
{
    /// <summary>Decided by the weight of the lords, the player taking no part.</summary>
    ByWeight,

    /// <summary>The player maintained his man, or his lord maintained the player.</summary>
    Maintained,

    /// <summary>Settled at a love-day; nobody lost.</summary>
    LoveDay,

    /// <summary>The player sued at the sessions himself.</summary>
    Sued,

    /// <summary>The player let it lie, or let his man go to law alone.</summary>
    LeftAlone,

    /// <summary>The player gave judgement at his court.</summary>
    Judged,

    /// <summary>One of the houses is gone or the two are at war: the quarrel is dropped with no winner.</summary>
    Dropped
}

/// <summary>
/// A quarrel that ended, with the winner and loser (both null when nobody won), and what became of
/// the income withheld from the player's holding when it was over his holding.
/// </summary>
public sealed record QuarrelEnd(Quarrel Quarrel, QuarrelEndKind Kind, string? WinnerId, string? LoserId, HoldingIncome? Income = null);

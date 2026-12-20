namespace Bannerlord.Affinities.Domain.Duties;

public enum DutyKind
{
    /// <summary>Bailiff: hold the manor court at the village, where a case waits.</summary>
    HoldManorCourt,

    /// <summary>Bailiff: see the lord's rents gathered at the village.</summary>
    GatherRents,

    /// <summary>Steward: audit the accounts at the town.</summary>
    AuditAccounts,

    /// <summary>Steward: hand over food from the party's baggage at the town.</summary>
    VictualHousehold,

    /// <summary>Constable: leave men of the party in the castle's garrison.</summary>
    StrengthenGarrison,

    /// <summary>Constable: see to the walls, paying the repair or reporting its cost.</summary>
    SeeToWalls,

    /// <summary>Justice of the peace: hold the sessions at a seat of the shire, where a case waits.</summary>
    HoldSessions,

    /// <summary>Justice of the peace: beat a band of outlaws inside the shire.</summary>
    KeepThePeace,

    /// <summary>Sheriff: hold the county court at a seat of the shire, where a case waits.</summary>
    HoldCountyCourt,

    /// <summary>Sheriff: take an outlaw, by beating a bandit party inside the shire.</summary>
    TakeOutlaw,

    /// <summary>Warden: ride the march, by beating a bandit or enemy party inside the shire.</summary>
    RideTheMarch,

    /// <summary>Warden: leave men of the party in a castle of the march.</summary>
    StrengthenMarchCastle
}

/// <summary>
/// What an office asks of its holder now. PlaceId is the settlement where it is done, or null for
/// a duty done in the field anywhere in the office's shire. Amount is the food or men to hand
/// over, or the cost of the repair, by kind. Everything drawn by chance (the place, the case) is
/// drawn when the duty is laid and kept here, so it is the same however often it is looked at.
/// </summary>
public record Duty(
    string OfficeId,
    DutyKind Kind,
    float LaidDay,
    float DueDay,
    string? PlaceId,
    int Amount = 0,
    bool Warned = false,
    CourtCase? Case = null);

/// <summary>
/// How an office's duties run for its holder: when he took it (to tell an office got back from
/// one held throughout), the day the next duty is laid, which kind is next in turn, and how many
/// duties he has neglected in a row. LastCaseThingId and LastCasePlaceId are the thing and the
/// place of the office's last case at court, so the next is not the same again.
/// </summary>
public record DutyCycle(
    string OfficeId,
    float? HeldSinceDay,
    float NextLayDay,
    int Turn = 0,
    int NeglectedInARow = 0,
    string? LastCaseThingId = null,
    string? LastCasePlaceId = null);

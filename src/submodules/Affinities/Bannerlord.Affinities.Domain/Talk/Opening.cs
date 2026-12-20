namespace Bannerlord.Affinities.Domain.Talk;

/// <summary>A kind of place going for the player, the best first.</summary>
public enum OpeningKind
{
    /// <summary>A vacant office in the speaker's own gift that the player's degree may hold.</summary>
    OfficeInHisGift,

    /// <summary>The speaker would take the player into his livery.</summary>
    Livery,

    /// <summary>The speaker would take the player into his company for wages.</summary>
    Company,

    /// <summary>The speaker's lord, or the speaker, is at private war and has baronies to promise.</summary>
    BaroniesToPromise,

    /// <summary>A vacant office of the shire in another's gift that the player's degree may hold.</summary>
    OfficeOfTheShire,

    /// <summary>A manor of the shire the player could buy today.</summary>
    ManorForSale
}

/// <summary>
/// One place going. PatronId is whose gift an office is, or the lord at private war; ThingId the
/// office, the manor or the enemy house; Amount the favour an office or a livery asks, or a
/// manor's price.
/// </summary>
public record Opening(OpeningKind Kind, string? PatronId = null, string? ThingId = null, int Amount = 0);

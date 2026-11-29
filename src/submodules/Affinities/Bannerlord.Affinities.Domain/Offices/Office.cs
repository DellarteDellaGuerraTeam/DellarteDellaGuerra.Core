namespace Bannerlord.Affinities.Domain.Offices;

public enum OfficeKind
{
    /// <summary>Runs a village for its lord.</summary>
    Bailiff,

    /// <summary>Runs a town for its lord.</summary>
    Steward,

    /// <summary>Keeps a castle for its lord.</summary>
    Constable,

    /// <summary>Keeps the peace of a shire for whoever governs it.</summary>
    JusticeOfThePeace,

    /// <summary>Collects the farm of a shire for whoever governs it, for a year.</summary>
    Sheriff,

    /// <summary>Guards a border shire for the Crown.</summary>
    WardenOfTheMarches
}

/// <summary>
/// A place of profit and power. SeatId is the settlement a bailiff, steward or constable serves
/// in, and the shire itself for a shire office. GrantedByPatronId is the house or see that made
/// the appointment: when the gift of the office passes to someone else, the office falls vacant.
/// </summary>
public record Office(
    string Id,
    OfficeKind Kind,
    string SeatId,
    string ShireId,
    string? HolderClanId = null,
    string? GrantedByPatronId = null,
    float? HeldSinceDay = null,
    float? TermEndsDay = null);

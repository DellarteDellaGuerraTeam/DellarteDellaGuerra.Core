namespace Bannerlord.Affinities.Domain.Service;

/// <summary>Why a hero's favour with a patron rose or fell.</summary>
public enum FavourCause
{
    /// <summary>A deed done in the patron's sight; the change names which.</summary>
    Deed,
    Knighthood,
    Office,
    Manor,
    Promise,
    IndentureBroken,
    Inheritance,
    Console,

    /// <summary>The retainer asked his lord for release from the indenture, and was granted it.</summary>
    ReleaseGranted,

    /// <summary>The retainer asked his lord's maintenance in a quarrel at law, and was given it.</summary>
    Maintenance
}

/// <summary>
/// One change of a hero's favour with a patron: what it was before and after, why, and on which
/// day. The deed is named only when the cause is a deed.
/// </summary>
public record FavourChange(
    string HeroId, string PatronId, int Before, int After, FavourCause Cause, DeedKind? Deed, float Day);

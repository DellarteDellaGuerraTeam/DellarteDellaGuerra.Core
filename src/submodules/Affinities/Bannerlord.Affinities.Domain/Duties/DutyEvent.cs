using Bannerlord.Affinities.Domain.Offices;

namespace Bannerlord.Affinities.Domain.Duties;

public enum DutyEventKind
{
    /// <summary>A new duty is laid on the officer.</summary>
    Laid,

    /// <summary>A duty is close to its day.</summary>
    Warned,

    /// <summary>A duty lapsed while something kept it from being done, and is laid again.</summary>
    Hindered,

    /// <summary>A duty lapsed that could not be done where or when it was laid, and is set aside without blame.</summary>
    SetAside,

    /// <summary>A duty lapsed undone, and the patron thinks the less of the officer.</summary>
    Neglected,

    /// <summary>A duty lapsed undone once too often, and the office is taken from him.</summary>
    TurnedOut
}

/// <summary>
/// Something the round of duties did that the officer is told of: the office, the duty, the
/// patron whose favour moved and what it is now, and what hindered a duty laid again.
/// </summary>
public record DutyEvent(
    DutyEventKind Kind,
    Office Office,
    Duty Duty,
    string? PatronId = null,
    int? FavourAfter = null,
    DutyHindrance Hindrance = DutyHindrance.None);

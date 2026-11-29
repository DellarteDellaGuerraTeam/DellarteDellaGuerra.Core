namespace Bannerlord.Affinities.Domain.Estates;

public enum ManorStatus
{
    /// <summary>The holder draws the rents.</summary>
    Held,

    /// <summary>The holder died; the heir is of age but has not yet sued out livery.</summary>
    InLivery,

    /// <summary>The holder died; the heir is a child and the lord has the wardship.</summary>
    InWardship
}

/// <summary>
/// An estate attached to a village. The demesne manor is the lord's own and follows the lordship
/// of the village; the other manors can be bought, granted, inherited and forfeited. Church land
/// has no lay holder and never changes hands.
/// </summary>
/// <remarks>
/// GuardianClanId is the house drawing the rents while the manor is in livery or wardship.
/// HostileSinceDay is the day the holder fell out with the lord of the village.
/// LiveryServiceBaseline is the heir's count of days served to the guardian when the manor fell in.
/// </remarks>
public record Manor(
    string Id,
    string Name,
    string VillageId,
    string? HolderClanId,
    int AnnualRent,
    bool IsDemesne,
    bool IsChurchLand = false,
    ManorStatus Status = ManorStatus.Held,
    string? GuardianClanId = null,
    float? HostileSinceDay = null,
    float? LastLevyDay = null,
    int LiveryServiceBaseline = 0);

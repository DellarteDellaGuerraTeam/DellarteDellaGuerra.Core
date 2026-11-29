using System.Collections.Generic;

namespace Bannerlord.Affinities.Domain.Jurisdiction;

public readonly struct ClanPower
{
    public ClanPower(string clanId, float points, float share)
    {
        ClanId = clanId;
        Points = points;
        Share = share;
    }

    public string ClanId { get; }
    public float Points { get; }

    /// <summary>The house's part of all the power in the shire, from 0 to 1.</summary>
    public float Share { get; }
}

/// <summary>
/// The standing of the houses in a shire, strongest first. DominantClanId is the house whose
/// affinity rules the country there, or null when no house stands clear of the rest.
/// </summary>
public record ShirePower(string ShireId, IReadOnlyList<ClanPower> Houses, string? DominantClanId);

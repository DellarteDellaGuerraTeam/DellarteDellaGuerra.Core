namespace Bannerlord.Affinities.Domain.Quarrels.Port;

/// <summary>
/// A holding the player lost at law, or let lie: the other house keeps its rents or fee until the
/// day, and then they come back to the player.
/// </summary>
public sealed record ForfeitSeason(string HoldingId, string KeeperId, float UntilDay);

/// <summary>
/// Whether a manor or an office is the thing of an open quarrel, when its rents or its fee are
/// withheld from its holder while the quarrel lasts; and whether another house keeps them for a
/// season after the player lost it.
/// </summary>
public interface IContestedHoldings
{
    bool IsContested(string holdingId);

    /// <summary>The season another house keeps the holding's income, or null when none runs.</summary>
    ForfeitSeason? SeasonOf(string holdingId);
}

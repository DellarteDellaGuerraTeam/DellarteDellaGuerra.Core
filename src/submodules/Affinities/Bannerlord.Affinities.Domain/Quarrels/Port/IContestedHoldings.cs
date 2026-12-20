namespace Bannerlord.Affinities.Domain.Quarrels.Port;

/// <summary>
/// Whether a manor or an office is the thing of an open quarrel: its rents or its fee stop coming
/// in to its holder while the quarrel lasts.
/// </summary>
public interface IContestedHoldings
{
    bool IsContested(string holdingId);
}

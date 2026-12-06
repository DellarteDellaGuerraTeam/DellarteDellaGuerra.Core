using System.Collections.Generic;

namespace Bannerlord.Affinities.Domain.Patronage.Port;

/// <summary>A private war a house is waging: its id and the house on the other side.</summary>
public readonly struct Feud
{
    public Feud(string warId, string enemyClanId)
    {
        WarId = warId;
        EnemyClanId = enemyClanId;
    }

    public string WarId { get; }
    public string EnemyClanId { get; }
}

/// <summary>The host's private wars, as far as a patron's promise needs them.</summary>
public interface IFeuds
{
    /// <summary>The private wars the house leads a side of, the first first; none when it is at peace.</summary>
    IReadOnlyList<Feud> FeudsOf(string clanId);

    /// <summary>Whether the private war is still being fought.</summary>
    bool IsWaged(string warId);
}

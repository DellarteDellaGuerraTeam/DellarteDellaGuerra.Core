using System;

namespace Bannerlord.Affinities.Spi;

/// <summary>
/// The host's private wars as a yes-or-no question: are these two houses enemies in one? Until a
/// host answers, nobody is.
/// </summary>
public sealed class HostPrivateHostilities
{
    private Func<string, string, bool>? _areEnemies;

    public void Set(Func<string, string, bool> areEnemies) => _areEnemies = areEnemies;

    public bool AreEnemies(string clanId, string otherClanId) =>
        _areEnemies is not null && _areEnemies(clanId, otherClanId);
}

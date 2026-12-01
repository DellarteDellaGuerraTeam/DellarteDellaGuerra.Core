using System;
using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Retaining.Port;

namespace Bannerlord.Affinities.Domain.Jurisdiction;

/// <summary>
/// The shires of a house's realm: those whose Crown is of the same realm as the house, in the
/// order of their names. A house of no realm has none.
/// </summary>
public sealed class RealmShires
{
    private readonly ShireMap _shireMap;
    private readonly IRealms _realms;

    public RealmShires(ShireMap shireMap, IRealms realms)
    {
        _shireMap = shireMap;
        _realms = realms;
    }

    public IReadOnlyList<Shire> Of(string clanId)
    {
        string? realmId = _realms.RealmOf(clanId);

        if (realmId is null)
        {
            return Array.Empty<Shire>();
        }

        return _shireMap.All()
            .Where(shire => shire.CrownClanId is not null && _realms.RealmOf(shire.CrownClanId) == realmId)
            .OrderBy(shire => shire.Name, StringComparer.Ordinal)
            .ToList();
    }
}

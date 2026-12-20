using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Retaining.Port;

namespace Bannerlord.Affinities.Domain.Patronage;

/// <summary>
/// Whether the house a promise was made to can still take its barony. A barony is given only to
/// a living man of a house that still stands. A baron holds of the realm his barony lies in, and a
/// grant never moves a house out of the realm it is sworn to, so a house sworn to a realm other
/// than its lord's cannot take it. A house sworn to no realm, landless or only serving one for
/// pay, is sworn in when the barony is granted.
/// </summary>
public sealed class PromisedHouse
{
    private readonly ILivingHeroes _livingHeroes;
    private readonly IExtantHouses _extantHouses;
    private readonly IRealms _realms;

    public PromisedHouse(ILivingHeroes livingHeroes, IExtantHouses extantHouses, IRealms realms)
    {
        _livingHeroes = livingHeroes;
        _extantHouses = extantHouses;
        _realms = realms;
    }

    public bool CanTake(Promise promise)
    {
        if (!_livingHeroes.IsAlive(promise.HeroId) || !_extantHouses.Stands(promise.ClanId))
        {
            return false;
        }

        string? swornRealmId = _realms.SwornRealmOf(promise.ClanId);

        return swornRealmId is null || swornRealmId == _realms.RealmOf(promise.PatronClanId);
    }
}

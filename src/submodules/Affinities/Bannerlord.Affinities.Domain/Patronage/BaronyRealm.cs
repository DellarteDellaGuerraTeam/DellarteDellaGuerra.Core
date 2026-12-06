using Bannerlord.Affinities.Domain.Patronage.Port;
using Bannerlord.Affinities.Domain.Retaining.Port;

namespace Bannerlord.Affinities.Domain.Patronage;

/// <summary>
/// A baron holds of the realm his barony lies in, and a lord's man stays in his lord's realm. So a
/// lord can give only a barony of his own realm: one whose seat is held by a house of the realm he
/// is of. A seat nobody holds stands in no realm and bars nothing.
/// </summary>
public sealed class BaronyRealm
{
    private readonly IBaronies _baronies;
    private readonly IRealms _realms;

    public BaronyRealm(IBaronies baronies, IRealms realms)
    {
        _baronies = baronies;
        _realms = realms;
    }

    public bool LiesInRealmOf(string titleId, string patronClanId)
    {
        string? holderClanId = _baronies.SeatHolderOf(titleId);

        return holderClanId is null || _realms.RealmOf(holderClanId) == _realms.RealmOf(patronClanId);
    }
}

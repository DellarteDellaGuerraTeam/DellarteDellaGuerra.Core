using System.Collections.Generic;
using Bannerlord.Affinities.Domain.Patronage.Port;

namespace Bannerlord.Affinities.Spi;

/// <summary>
/// The host's baronies and private wars. Without a host there are no titles to promise and no
/// private wars to promise them on.
/// </summary>
public sealed class HostBaronies : IBaronies, IFeuds
{
    private IBaronies? _baronies;
    private IFeuds? _feuds;

    public void Set(IBaronies baronies) => _baronies = baronies;

    public void Set(IFeuds feuds) => _feuds = feuds;

    public string? FindPromisable(string patronClanId, string enemyClanId) =>
        _baronies?.FindPromisable(patronClanId, enemyClanId);

    public bool HoldsOnlyHouseTitle(string enemyClanId) => _baronies is not null && _baronies.HoldsOnlyHouseTitle(enemyClanId);

    public string? NameOf(string titleId) => _baronies?.NameOf(titleId);

    public string? SeatHolderOf(string titleId) => _baronies?.SeatHolderOf(titleId);

    public bool Grant(string titleId, string heroId, float day) =>
        _baronies is not null && _baronies.Grant(titleId, heroId, day);

    public void GrantPromiseClaim(string titleId, string clanId, string heroId) =>
        _baronies?.GrantPromiseClaim(titleId, clanId, heroId);

    public IReadOnlyList<Feud> FeudsOf(string clanId) => _feuds?.FeudsOf(clanId) ?? new List<Feud>();

    public bool IsWaged(string warId) => _feuds is not null && _feuds.IsWaged(warId);
}

using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Patronage.Port;

namespace Bannerlord.Affinities.Domain.Mustering;

/// <summary>
/// Whether a muster is over: its fortnight is out, nobody is left called, the lord's house is
/// gone, or the private war it was called for is no longer fought. The daily round ends such a
/// muster; until it does, nothing may be judged on it.
/// </summary>
public sealed class MusterOver
{
    private readonly IFeuds _feuds;
    private readonly IExtantHouses _extantHouses;

    public MusterOver(IFeuds feuds, IExtantHouses extantHouses)
    {
        _feuds = feuds;
        _extantHouses = extantHouses;
    }

    public bool IsOver(MusterCall musterCall, float day) =>
        day >= musterCall.EndDay
        || musterCall.CalledClanIds.Count == 0
        || !_extantHouses.Stands(musterCall.LordClanId)
        || (musterCall.Cause == MusterCause.PrivateWar && (musterCall.WarId is null || !_feuds.IsWaged(musterCall.WarId)));
}

using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Domain.Retaining.Port;

namespace Bannerlord.Affinities.Domain.Quarrels;

/// <summary>
/// Which two houses may fall into a quarrel: two houses of the map, both standing, of one realm
/// and not at war, neither a see, that wear different lords' liveries (one may wear none, not
/// both), and neither the other's lord. Houses of one lord settle their differences in his hall,
/// houses at war in the field, and two houses with no lord between them have nobody's weight to
/// go to law with.
/// </summary>
public sealed class QuarrelBar
{
    private readonly IRealms _realms;
    private readonly IHostilities _hostilities;
    private readonly IExtantHouses _extantHouses;
    private readonly ShireMap _shireMap;
    private readonly Affinity _affinity;

    public QuarrelBar(IRealms realms, IHostilities hostilities, IExtantHouses extantHouses, ShireMap shireMap, Affinity affinity)
    {
        _realms = realms;
        _hostilities = hostilities;
        _extantHouses = extantHouses;
        _shireMap = shireMap;
        _affinity = affinity;
    }

    public bool MayQuarrel(string firstHouseId, string secondHouseId)
    {
        if (firstHouseId == secondHouseId || _shireMap.IsSee(firstHouseId) || _shireMap.IsSee(secondHouseId))
        {
            return false;
        }

        return StillAtLaw(firstHouseId, secondHouseId) && WearDifferentLiveries(firstHouseId, secondHouseId);
    }

    /// <summary>Whether a quarrel between the two can go on: both stand, of one realm, and not at war.</summary>
    public bool StillAtLaw(string firstHouseId, string secondHouseId)
    {
        string? realmId = _realms.RealmOf(firstHouseId);

        return _extantHouses.Stands(firstHouseId)
               && _extantHouses.Stands(secondHouseId)
               && realmId is not null
               && _realms.RealmOf(secondHouseId) == realmId
               && !_hostilities.AreHostile(firstHouseId, secondHouseId);
    }

    private bool WearDifferentLiveries(string firstHouseId, string secondHouseId)
    {
        string? firstLordId = _affinity.LordOf(firstHouseId);
        string? secondLordId = _affinity.LordOf(secondHouseId);

        return (firstLordId is not null || secondLordId is not null)
               && firstLordId != secondLordId
               && firstLordId != secondHouseId
               && secondLordId != firstHouseId;
    }
}

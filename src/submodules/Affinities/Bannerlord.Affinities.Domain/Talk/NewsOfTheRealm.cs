using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Domain.Talk.Port;

namespace Bannerlord.Affinities.Domain.Talk;

/// <summary>
/// What news a speaker has for the player: the newest rumour he has not heard from anyone yet. A
/// lord tells of his realm, the shire they stand in first; a headman or a townsman tells of his
/// own shire only. Nobody tells the player of his own house's doings, in whatever part the house
/// stands in the rumour: he knows them already. Nobody tells of a house that is no more either;
/// such a rumour is counted heard, so it is never weighed again. Looking does not count as
/// hearing; a rumour is heard when it is told.
/// </summary>
public sealed class NewsOfTheRealm
{
    private readonly IRumourLog _rumourLog;
    private readonly IHeardRumours _heardRumours;
    private readonly IExtantHouses _extantHouses;
    private readonly ShireMap _shireMap;

    public NewsOfTheRealm(IRumourLog rumourLog, IHeardRumours heardRumours, IExtantHouses extantHouses, ShireMap shireMap)
    {
        _rumourLog = rumourLog;
        _heardRumours = heardRumours;
        _extantHouses = extantHouses;
        _shireMap = shireMap;
    }

    /// <summary>The newest unheard rumour of the realm, one of the shire before any other; null when there is none.</summary>
    public Rumour? OfTheRealm(string? realmId, string? shireId, string? playerClanId)
    {
        List<Rumour> unheard = Unheard(playerClanId).Where(rumour => rumour.RealmId == realmId).ToList();

        return unheard.FirstOrDefault(rumour => shireId is not null && rumour.ShireId == shireId)
               ?? unheard.FirstOrDefault();
    }

    /// <summary>The newest unheard rumour of the shire; null when there is none.</summary>
    public Rumour? OfTheShire(string? shireId, string? playerClanId) =>
        shireId is null ? null : Unheard(playerClanId).FirstOrDefault(rumour => rumour.ShireId == shireId);

    public void Hear(Rumour rumour)
    {
        _heardRumours.Hear(rumour.Serial);
    }

    private List<Rumour> Unheard(string? playerClanId)
    {
        var unheard = new List<Rumour>();

        foreach (Rumour rumour in _rumourLog.All().Reverse().Where(rumour => !_heardRumours.HasHeard(rumour.Serial)))
        {
            if (IsOfAHouseGone(rumour))
            {
                _heardRumours.Hear(rumour.Serial);
                continue;
            }

            if (!Names(rumour, playerClanId))
            {
                unheard.Add(rumour);
            }
        }

        return unheard;
    }

    // The thing of a change of livery is the old lord; of any other kind it is an office, a manor or
    // a barony, which never shares an id with a house.
    private static bool Names(Rumour rumour, string? playerClanId) =>
        playerClanId is not null
        && (rumour.HouseId == playerClanId || rumour.OtherHouseId == playerClanId || rumour.ThingId == playerClanId);

    private bool IsOfAHouseGone(Rumour rumour) =>
        IsGone(rumour.HouseId) || (rumour.OtherHouseId is not null && IsGone(rumour.OtherHouseId));

    // A see is no house of the map and never falls.
    private bool IsGone(string partyId) => !_shireMap.IsSee(partyId) && !_extantHouses.Stands(partyId);
}

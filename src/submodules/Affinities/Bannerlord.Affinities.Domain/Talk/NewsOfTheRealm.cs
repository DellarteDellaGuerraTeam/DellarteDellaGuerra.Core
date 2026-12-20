using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Talk.Port;

namespace Bannerlord.Affinities.Domain.Talk;

/// <summary>
/// What news a speaker has for the player: the newest rumour he has not heard from anyone yet. A
/// lord tells of his realm, the shire they stand in first; a headman or a townsman tells of his
/// own shire only. Nobody tells the player of his own house's doings: he knows them already.
/// Looking does not count as hearing; a rumour is heard when it is told.
/// </summary>
public sealed class NewsOfTheRealm
{
    private readonly IRumourLog _rumourLog;
    private readonly IHeardRumours _heardRumours;

    public NewsOfTheRealm(IRumourLog rumourLog, IHeardRumours heardRumours)
    {
        _rumourLog = rumourLog;
        _heardRumours = heardRumours;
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

    private IEnumerable<Rumour> Unheard(string? playerClanId) =>
        _rumourLog.All()
            .Reverse()
            .Where(rumour => !_heardRumours.HasHeard(rumour.Serial)
                             && rumour.HouseId != playerClanId
                             && rumour.OtherHouseId != playerClanId);
}

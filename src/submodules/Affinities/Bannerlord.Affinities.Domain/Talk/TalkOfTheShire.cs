using System.Linq;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Domain.Retaining.Port;
using Bannerlord.Affinities.Domain.Talk.Port;

namespace Bannerlord.Affinities.Domain.Talk;

/// <summary>
/// The talk of the shire: it takes in what happens to the houses and keeps the newest of it. A
/// rumour is talked of in the shire of its place, a settlement or a shire itself, and in the realm
/// of its house, else of the other house, else of the shire's Crown. One kind, and all kinds
/// together, are spread only so many times a day, and the oldest rumours are forgotten when the
/// log is full.
/// </summary>
public sealed class TalkOfTheShire : IRumourMill
{
    private readonly IRumourLog _rumourLog;
    private readonly ShireMap _shireMap;
    private readonly IRealms _realms;
    private readonly RumourRules _rumourRules;

    public TalkOfTheShire(IRumourLog rumourLog, ShireMap shireMap, IRealms realms, RumourRules rumourRules)
    {
        _rumourLog = rumourLog;
        _shireMap = shireMap;
        _realms = realms;
        _rumourRules = rumourRules;
    }

    public void Spread(
        RumourKind kind,
        float day,
        string houseId,
        string? otherHouseId = null,
        string? placeId = null,
        string? thingId = null)
    {
        var spreadToday = _rumourLog.All().Where(rumour => (int)rumour.Day == (int)day).ToList();

        if (spreadToday.Count >= _rumourRules.MostADay
            || spreadToday.Count(rumour => rumour.Kind == kind) >= _rumourRules.MostOfAKindADay)
        {
            return;
        }

        Shire? shire = placeId is null ? null : _shireMap.ShireOf(placeId) ?? _shireMap.Find(placeId);
        string? realmId = _realms.RealmOf(houseId)
                          ?? (otherHouseId is null ? null : _realms.RealmOf(otherHouseId))
                          ?? (shire?.CrownClanId is null ? null : _realms.RealmOf(shire.CrownClanId));

        _rumourLog.Add(new Rumour(
            NextSerial(), day, kind, houseId, otherHouseId, placeId, thingId, shire?.Id, realmId));
        Trim();
    }

    // The newest rumour is never forgotten, so the highest serial in the log is the highest ever given.
    private int NextSerial()
    {
        var rumours = _rumourLog.All();

        return rumours.Count == 0 ? 1 : rumours.Max(rumour => rumour.Serial) + 1;
    }

    private void Trim()
    {
        var rumours = _rumourLog.All();

        foreach (Rumour rumour in rumours.Take(rumours.Count - _rumourRules.Kept).ToList())
        {
            _rumourLog.Forget(rumour.Serial);
        }
    }
}

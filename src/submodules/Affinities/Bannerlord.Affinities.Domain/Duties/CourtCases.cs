using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Duties.Port;
using Bannerlord.Affinities.Domain.Estates;
using Bannerlord.Affinities.Domain.Estates.Port;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Offices.Port;
using Bannerlord.Affinities.Domain.Retaining;

namespace Bannerlord.Affinities.Domain.Duties;

/// <summary>
/// Makes the cases that come before the player's courts. <see cref="Make"/> takes any two houses
/// (or a house and the commons), a thing and a place, and marks the party on the side of the
/// player's own lord (his own house, or a house of his livery), so a quarrel between houses can be
/// brought to court as it stands.
/// <see cref="Draw"/> finds a case among the houses that hold manors or offices there: at a manor
/// court the houses of that village, at the sessions and the county court those of the shire;
/// never the patron of the office, who is not judged by his own officer.
/// </summary>
public sealed class CourtCases
{
    private static readonly string[] ThingsBetweenHouses = { "mill", "wood", "boundary", "wardship", "fishery" };
    private static readonly string[] ThingsWithTheCommons = { "common", "rents", "mill" };
    private static readonly string[] ThingsBetweenTenants = { "common", "boundary", "wood" };

    private readonly IManorRepository _manorRepository;
    private readonly IOfficeRepository _officeRepository;
    private readonly ISeats _seats;
    private readonly ShireMap _shireMap;
    private readonly Affinity _affinity;
    private readonly IDutyDraw _dutyDraw;
    private readonly DutyDischarge _dutyDischarge;

    public CourtCases(
        IManorRepository manorRepository,
        IOfficeRepository officeRepository,
        ISeats seats,
        ShireMap shireMap,
        Affinity affinity,
        IDutyDraw dutyDraw,
        DutyDischarge dutyDischarge)
    {
        _manorRepository = manorRepository;
        _officeRepository = officeRepository;
        _seats = seats;
        _shireMap = shireMap;
        _affinity = affinity;
        _dutyDraw = dutyDraw;
        _dutyDischarge = dutyDischarge;
    }

    public CourtCase Make(
        string firstHouseId, string? secondHouseId, string thingId, string placeId, bool rightWithFirst, string playerClanId)
    {
        string? lordId = _affinity.LordOf(playerClanId);
        bool firstIsLordsMan = lordId is not null && IsOnTheSideOf(firstHouseId, lordId);
        bool secondIsLordsMan = lordId is not null && secondHouseId is not null && IsOnTheSideOf(secondHouseId, lordId);
        string? lordsManId = firstIsLordsMan == secondIsLordsMan ? null : firstIsLordsMan ? firstHouseId : secondHouseId;

        return new CourtCase(
            firstHouseId, secondHouseId, thingId, placeId, rightWithFirst, lordsManId, lordsManId is null ? null : lordId);
    }

    /// <summary>
    /// A case for the court at the place, or null when nobody there could be at law. Its thing is
    /// never the thing of the office's last case. When fewer than two houses could be parties, the
    /// tenants of two places of the shire may be at law instead: always when no house could, by a
    /// draw when one house could.
    /// </summary>
    public CourtCase? Draw(Office office, DutyKind kind, string placeId, string playerClanId, string? lastThingId = null)
    {
        string? patronId = _dutyDischarge.PatronOf(office, playerClanId);
        List<string> houses = (kind == DutyKind.HoldManorCourt ? HousesOfVillage(placeId) : HousesOfShire(office.ShireId))
            .Where(houseId => houseId != playerClanId && houseId != patronId)
            .Distinct()
            .OrderBy(houseId => houseId)
            .ToList();
        List<string> tenantPlaces = TenantPlaces(office.ShireId);

        if (houses.Count == 0)
        {
            return tenantPlaces.Count < 2 ? null : BetweenTenants(tenantPlaces, placeId, lastThingId);
        }

        string first = houses[_dutyDraw.Below(houses.Count)];
        houses.Remove(first);
        string? second = houses.Count == 0 ? null : houses[_dutyDraw.Below(houses.Count)];
        string thing = DrawThing(second is null ? ThingsWithTheCommons : ThingsBetweenHouses, lastThingId);
        bool rightWithFirst = _dutyDraw.Below(2) == 0;

        // Drawn last, so that a shire's case between houses is drawn exactly as it was before tenants could be at law.
        if (second is null && tenantPlaces.Count >= 2 && _dutyDraw.Below(2) == 1)
        {
            return BetweenTenants(tenantPlaces, placeId, lastThingId);
        }

        return Make(first, second, thing, placeId, rightWithFirst, playerClanId);
    }

    private CourtCase BetweenTenants(List<string> tenantPlaces, string placeId, string? lastThingId)
    {
        string first = tenantPlaces[_dutyDraw.Below(tenantPlaces.Count)];
        tenantPlaces.Remove(first);
        string second = tenantPlaces[_dutyDraw.Below(tenantPlaces.Count)];
        string thing = DrawThing(ThingsBetweenTenants, lastThingId);

        return new CourtCase(first, second, thing, placeId, _dutyDraw.Below(2) == 0, BetweenTenants: true);
    }

    private string DrawThing(string[] things, string? lastThingId)
    {
        string[] fresh = things.Where(thing => thing != lastThingId).ToArray();

        return fresh[_dutyDraw.Below(fresh.Length)];
    }

    /// <summary>The villages of the shire, whose tenants could be at law with each other.</summary>
    private List<string> TenantPlaces(string shireId) =>
        (_shireMap.Find(shireId)?.Seats ?? new List<ShireSeat>())
        .Where(seat => seat.Kind == SeatKind.Village)
        .Select(seat => seat.SettlementId)
        .Distinct()
        .OrderBy(id => id, System.StringComparer.Ordinal)
        .ToList();

    /// <summary>The lord's own house is on his side, as are the houses of his livery.</summary>
    private bool IsOnTheSideOf(string houseId, string lordId) => houseId == lordId || _affinity.LordOf(houseId) == lordId;

    private IEnumerable<string> HousesOfVillage(string villageId)
    {
        IEnumerable<string> holders = _manorRepository.InVillage(villageId)
            .Where(manor => !manor.IsChurchLand && manor.HolderClanId is not null)
            .Select(manor => manor.HolderClanId!);
        string? lordId = _seats.LordClanOf(villageId);

        return lordId is null ? holders : holders.Append(lordId);
    }

    private IEnumerable<string> HousesOfShire(string shireId)
    {
        Shire? shire = _shireMap.Find(shireId);
        IEnumerable<string> officers = _officeRepository.InShire(shireId)
            .Where(office => office.HolderClanId is not null)
            .Select(office => office.HolderClanId!);

        if (shire is null)
        {
            return officers;
        }

        IEnumerable<Manor> manors = shire.Seats
            .Where(seat => seat.Kind == SeatKind.Village)
            .SelectMany(seat => _manorRepository.InVillage(seat.SettlementId));

        return officers.Concat(manors
            .Where(manor => !manor.IsChurchLand && !manor.IsDemesne && manor.HolderClanId is not null)
            .Select(manor => manor.HolderClanId!));
    }
}

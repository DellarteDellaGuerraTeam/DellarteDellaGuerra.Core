using System;
using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Estates;
using Bannerlord.Affinities.Domain.Estates.Port;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Offices.Port;
using Bannerlord.Affinities.Domain.Retaining;

namespace Bannerlord.Affinities.Domain.Jurisdiction;

/// <summary>
/// Weighs the houses of a shire. A house counts for the manors it holds there, the offices it
/// fills, the towns and castles it lords over and, in a county palatine, the palatine right. A
/// lord is also credited with part of what each house of his affinity counts for, which is how a
/// magnate rules a country he owns little of.
/// </summary>
public sealed class RegionalPower
{
    private readonly IManorRepository _manorRepository;
    private readonly IOfficeRepository _officeRepository;
    private readonly ISeats _seats;
    private readonly OfficeCatalogue _officeCatalogue;
    private readonly Affinity _affinity;
    private readonly PowerRules _powerRules;

    public RegionalPower(
        IManorRepository manorRepository,
        IOfficeRepository officeRepository,
        ISeats seats,
        OfficeCatalogue officeCatalogue,
        Affinity affinity,
        PowerRules powerRules)
    {
        _manorRepository = manorRepository;
        _officeRepository = officeRepository;
        _seats = seats;
        _officeCatalogue = officeCatalogue;
        _affinity = affinity;
        _powerRules = powerRules;
    }

    public ShirePower Assess(Shire shire)
    {
        Dictionary<string, float> ownPoints = OwnPoints(shire);
        Dictionary<string, float> points = WithAffinities(ownPoints);
        float total = points.Values.Sum();

        List<ClanPower> houses = points
            .Where(pair => pair.Value > 0f)
            .OrderByDescending(pair => pair.Value)
            .ThenBy(pair => pair.Key, StringComparer.Ordinal)
            .Select(pair => new ClanPower(pair.Key, pair.Value, pair.Value / total))
            .ToList();

        return new ShirePower(shire.Id, houses, Dominant(houses));
    }

    private Dictionary<string, float> OwnPoints(Shire shire)
    {
        var points = new Dictionary<string, float>();

        foreach (ShireSeat seat in shire.Seats)
        {
            if (seat.Kind == SeatKind.Village)
            {
                foreach (Manor manor in _manorRepository.InVillage(seat.SettlementId))
                {
                    Credit(points, manor.HolderClanId, (float)manor.AnnualRent / _powerRules.RentPerPoint);
                }

                continue;
            }

            float seatPoints = seat.Kind == SeatKind.Town
                ? _powerRules.TownSeatPoints
                : _powerRules.CastleSeatPoints;
            Credit(points, _seats.LordClanOf(seat.SettlementId), seatPoints);
        }

        foreach (Office office in _officeRepository.InShire(shire.Id))
        {
            Credit(points, office.HolderClanId, _officeCatalogue.TermsOf(office.Kind).Power);
        }

        if (shire.Kind == JurisdictionKind.Palatine)
        {
            Credit(points, shire.PalatineClanId, _powerRules.PalatineRightPoints);
        }

        return points;
    }

    private Dictionary<string, float> WithAffinities(Dictionary<string, float> ownPoints)
    {
        var points = new Dictionary<string, float>(ownPoints);

        foreach (KeyValuePair<string, float> house in ownPoints)
        {
            var visited = new HashSet<string> { house.Key };
            string? lordClanId = _affinity.LordOf(house.Key);

            while (lordClanId is not null && visited.Add(lordClanId))
            {
                Credit(points, lordClanId, house.Value * _powerRules.RetainerShare);
                lordClanId = _affinity.LordOf(lordClanId);
            }
        }

        return points;
    }

    private string? Dominant(List<ClanPower> houses)
    {
        if (houses.Count == 0 || houses[0].Share < _powerRules.DominanceShare)
        {
            return null;
        }

        bool standsClear = houses.Count == 1
                           || houses[0].Points >= houses[1].Points * _powerRules.DominanceLead;

        return standsClear ? houses[0].ClanId : null;
    }

    private static void Credit(Dictionary<string, float> points, string? clanId, float amount)
    {
        if (clanId is null)
        {
            return;
        }

        points.TryGetValue(clanId, out float current);
        points[clanId] = current + amount;
    }
}

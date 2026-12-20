using System;
using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Estates;
using Bannerlord.Affinities.Domain.Estates.Port;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Offices.Port;

namespace Bannerlord.Affinities.Domain.Quarrels;

/// <summary>
/// Something a house holds in a shire: a manor at its village, or an office at its seat (a shire
/// office at the first town of the shire, else its first seat), so that a quarrel over it always
/// has a real place.
/// </summary>
public readonly struct Holding
{
    public Holding(string houseId, string placeId, string holdingId, bool isManor)
    {
        HouseId = houseId;
        PlaceId = placeId;
        HoldingId = holdingId;
        IsManor = isManor;
    }

    public string HouseId { get; }
    public string PlaceId { get; }
    public string HoldingId { get; }
    public bool IsManor { get; }
}

/// <summary>Two houses that may fall out, and the place their quarrel would be about.</summary>
public readonly struct NeighbourPair
{
    public NeighbourPair(string firstHouseId, string secondHouseId, string placeId, string shireId, string? holdingId = null)
    {
        FirstHouseId = firstHouseId;
        SecondHouseId = secondHouseId;
        PlaceId = placeId;
        ShireId = shireId;
        HoldingId = holdingId;
    }

    public string FirstHouseId { get; }
    public string SecondHouseId { get; }
    public string PlaceId { get; }
    public string ShireId { get; }
    public string? HoldingId { get; }
}

/// <summary>
/// The neighbours of a shire: the houses that hold manors or offices in it. Two of them that the
/// <see cref="QuarrelBar"/> lets quarrel are a pair; their quarrel is about the village where both
/// hold manors when there is one, else a place where the first holds something.
/// </summary>
public sealed class QuarrelNeighbours
{
    private readonly IManorRepository _manorRepository;
    private readonly IOfficeRepository _officeRepository;
    private readonly QuarrelBar _quarrelBar;

    public QuarrelNeighbours(IManorRepository manorRepository, IOfficeRepository officeRepository, QuarrelBar quarrelBar)
    {
        _manorRepository = manorRepository;
        _officeRepository = officeRepository;
        _quarrelBar = quarrelBar;
    }

    /// <summary>The manors held outright (not the demesne, not church land) and the offices held in the shire.</summary>
    public IReadOnlyList<Holding> HoldingsIn(Shire shire)
    {
        var holdings = new List<Holding>();

        foreach (ShireSeat seat in shire.Seats.Where(seat => seat.Kind == SeatKind.Village))
        {
            holdings.AddRange(_manorRepository.InVillage(seat.SettlementId)
                .Where(manor => manor is { IsChurchLand: false, IsDemesne: false, Status: ManorStatus.Held, HolderClanId: not null })
                .Select(manor => new Holding(manor.HolderClanId!, manor.VillageId, manor.Id, true)));
        }

        string? shirePlace = PlaceOfTheShire(shire);

        foreach (Office office in _officeRepository.InShire(shire.Id).Where(office => office.HolderClanId is not null))
        {
            string? placeId = office.SeatId == shire.Id ? shirePlace : office.SeatId;

            if (placeId is not null)
            {
                holdings.Add(new Holding(office.HolderClanId!, placeId, office.Id, false));
            }
        }

        return holdings;
    }

    /// <summary>Every pair of neighbours in the shire who may quarrel, each once, in a steady order.</summary>
    public IReadOnlyList<NeighbourPair> PairsIn(Shire shire)
    {
        IReadOnlyList<Holding> holdings = HoldingsIn(shire);
        List<string> houses = Houses(holdings);
        var pairs = new List<NeighbourPair>();

        for (int first = 0; first < houses.Count; first++)
        {
            for (int second = first + 1; second < houses.Count; second++)
            {
                if (_quarrelBar.MayQuarrel(houses[first], houses[second]))
                {
                    pairs.Add(new NeighbourPair(houses[first], houses[second], PlaceOf(holdings, houses[first], houses[second]), shire.Id));
                }
            }
        }

        return pairs;
    }

    /// <summary>The neighbours in the shire who may quarrel with the house, by id.</summary>
    public IReadOnlyList<string> NeighboursOf(string houseId, Shire shire) =>
        Houses(HoldingsIn(shire)).Where(other => _quarrelBar.MayQuarrel(houseId, other)).ToList();

    /// <summary>The place two houses would quarrel about in a shire: a village where both hold manors, else one of the first's.</summary>
    public string? PlaceOf(Shire shire, string firstHouseId, string secondHouseId)
    {
        IReadOnlyList<Holding> holdings = HoldingsIn(shire);

        return holdings.Any(holding => holding.HouseId == firstHouseId) ? PlaceOf(holdings, firstHouseId, secondHouseId) :
            holdings.Any(holding => holding.HouseId == secondHouseId) ? PlaceOf(holdings, secondHouseId, firstHouseId) :
            PlaceOfTheShire(shire);
    }

    private static string PlaceOf(IReadOnlyList<Holding> holdings, string firstHouseId, string secondHouseId)
    {
        var secondsVillages = new HashSet<string>(holdings
            .Where(holding => holding.HouseId == secondHouseId && holding.IsManor)
            .Select(holding => holding.PlaceId));
        List<Holding> firsts = holdings.Where(holding => holding.HouseId == firstHouseId).ToList();

        return firsts
                   .Where(holding => holding.IsManor && secondsVillages.Contains(holding.PlaceId))
                   .Select(holding => holding.PlaceId)
                   .FirstOrDefault()
               ?? firsts[0].PlaceId;
    }

    private static List<string> Houses(IReadOnlyList<Holding> holdings) =>
        holdings.Select(holding => holding.HouseId).Distinct().OrderBy(id => id, StringComparer.Ordinal).ToList();

    private static string? PlaceOfTheShire(Shire shire)
    {
        ShireSeat? town = shire.Seats.Where(seat => seat.Kind == SeatKind.Town).Select(seat => (ShireSeat?)seat).FirstOrDefault();

        return town?.SettlementId ?? shire.Seats.Select(seat => seat.SettlementId).FirstOrDefault();
    }
}

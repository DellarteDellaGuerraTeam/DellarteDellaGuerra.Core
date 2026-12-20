using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Estates;
using Bannerlord.Affinities.Domain.Estates.Port;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Offices.Port;

namespace Bannerlord.Affinities.Seen;

/// <summary>Reads what the map tells of a town, castle or village: its shire, its officers and its manors.</summary>
public sealed class SeatFactsReader
{
    private readonly ShireMap _shireMap;
    private readonly IOfficeRepository _officeRepository;
    private readonly IManorRepository _manorRepository;
    private readonly ISeats _seats;
    private readonly OfficeHeldReader _officeHeldReader;
    private readonly Names _names;

    public SeatFactsReader(
        ShireMap shireMap,
        IOfficeRepository officeRepository,
        IManorRepository manorRepository,
        ISeats seats,
        OfficeHeldReader officeHeldReader,
        Names names)
    {
        _shireMap = shireMap;
        _officeRepository = officeRepository;
        _manorRepository = manorRepository;
        _seats = seats;
        _officeHeldReader = officeHeldReader;
        _names = names;
    }

    /// <summary>The facts of the place, or null when it lies in no shire (a hideout, or a place the host left out).</summary>
    public SeatFacts? Read(string settlementId, string? playerClanId)
    {
        Shire? shire = _shireMap.ShireOf(settlementId);

        if (shire is null)
        {
            return null;
        }

        IReadOnlyList<Office> offices = _officeRepository.InShire(shire.Id);
        Office? sheriff = offices.FirstOrDefault(office => office.Kind == OfficeKind.Sheriff && office.SeatId == shire.Id);
        Office? placeOfficer = _officeHeldReader.GreatestFirst(offices.Where(office => office.SeatId == settlementId)).FirstOrDefault();
        bool isVillage = shire.Seats.Any(seat => seat.SettlementId == settlementId && seat.Kind == SeatKind.Village);
        string? governorId = _shireMap.GovernorOf(shire);

        return new SeatFacts(
            _names.Settlement(settlementId),
            shire.Name,
            _names.Government(shire),
            governorId is null ? null : _names.Patron(governorId),
            sheriff is null ? null : _officeHeldReader.Read(sheriff, playerClanId),
            placeOfficer is null ? null : _officeHeldReader.Read(placeOfficer, playerClanId),
            isVillage ? Manors(settlementId) : null);
    }

    /// <summary>
    /// The manors of a village. A manor is held of the lord when a house other than the village's
    /// lord holds it; the demesne is always the lord's own and is not counted among those.
    /// </summary>
    private ManorsHeld? Manors(string villageId)
    {
        IReadOnlyList<Manor> manors = _manorRepository.InVillage(villageId);

        if (manors.Count == 0)
        {
            return null;
        }

        string? lordClanId = _seats.LordClanOf(villageId);
        List<string> holders = manors
            .Where(manor => !manor.IsDemesne && manor.HolderClanId is not null && manor.HolderClanId != lordClanId)
            .Select(manor => manor.HolderClanId!)
            .ToList();
        string? mostHeldBy = holders
            .GroupBy(clanId => clanId)
            .OrderByDescending(group => group.Count())
            .ThenBy(group => group.Key, System.StringComparer.Ordinal)
            .Select(group => group.Key)
            .FirstOrDefault();

        return new ManorsHeld(
            manors.Count,
            holders.Count,
            mostHeldBy is null ? null : _names.Patron(mostHeldBy),
            manors.Any(manor => manor.IsChurchLand));
    }
}

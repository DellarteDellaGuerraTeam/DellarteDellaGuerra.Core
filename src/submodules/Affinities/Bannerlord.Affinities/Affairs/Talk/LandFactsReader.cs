using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Estates;
using Bannerlord.Affinities.Domain.Estates.Port;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Domain.Jurisdiction.Port;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Offices.Port;

namespace Bannerlord.Affinities.Affairs;

/// <summary>Reads whose land a settlement is: its lord or see, its manors, the officer of the place and the shire's sheriff.</summary>
public sealed class LandFactsReader
{
    private const int MostNamed = 3;

    private readonly ISeats _seats;
    private readonly IChurchLands _churchLands;
    private readonly ShireMap _shireMap;
    private readonly IManorRepository _manorRepository;
    private readonly IOfficeRepository _officeRepository;
    private readonly OfficePatrons _officePatrons;
    private readonly Names _names;

    public LandFactsReader(
        ISeats seats,
        IChurchLands churchLands,
        ShireMap shireMap,
        IManorRepository manorRepository,
        IOfficeRepository officeRepository,
        OfficePatrons officePatrons,
        Names names)
    {
        _seats = seats;
        _churchLands = churchLands;
        _shireMap = shireMap;
        _manorRepository = manorRepository;
        _officeRepository = officeRepository;
        _officePatrons = officePatrons;
        _names = names;
    }

    public LandFacts Read(string settlementId, string? playerClanId)
    {
        Shire? shire = _shireMap.ShireOf(settlementId);
        IReadOnlyList<Manor> manors = _manorRepository.InVillage(settlementId);
        Office? office = _officeRepository.GetAll()
            .FirstOrDefault(each => each.SeatId == settlementId && each.SeatId != each.ShireId);
        Office? sheriff = shire is null
            ? null
            : _officeRepository.InShire(shire.Id).FirstOrDefault(each => each.Kind == OfficeKind.Sheriff);
        string? lordClanId = _seats.LordClanOf(settlementId);
        bool isChurchLand = shire?.SeeId is not null && _churchLands.IsChurchLand(settlementId);

        bool IsYou(string? clanId) => playerClanId is not null && clanId == playerClanId;

        return new LandFacts(
            _names.Settlement(settlementId),
            lordClanId is null ? null : _names.Patron(lordClanId),
            isChurchLand ? _shireMap.SeeNameOf(shire!.SeeId!) : null,
            manors.Count == 0 ? null : Holders(manors, playerClanId),
            office is null ? null : _names.Office(office),
            office?.HolderClanId is null ? null : _names.Patron(office.HolderClanId),
            office is null ? null : _names.Patron(_officePatrons.PatronOf(office)),
            shire?.Name,
            sheriff?.HolderClanId is null ? null : _names.Patron(sheriff.HolderClanId),
            Yours(manors, office, playerClanId),
            LordIsYou: !isChurchLand && IsYou(lordClanId),
            OfficerIsYou: IsYou(office?.HolderClanId),
            SheriffIsYou: IsYou(sheriff?.HolderClanId),
            YouHoldAManor: manors.Any(manor => IsYou(manor.HolderClanId)));
    }

    /// <summary>The houses holding the village's manors, the player's own left out: he is told of his first.</summary>
    private string Holders(IReadOnlyList<Manor> manors, string? playerClanId) =>
        _names.Patrons(
            manors.Where(manor => manor.HolderClanId is not null && manor.HolderClanId != playerClanId).Select(manor => manor.HolderClanId!).Distinct()
                .OrderBy(id => id, System.StringComparer.Ordinal).ToList(),
            MostNamed);

    private IReadOnlyList<string> Yours(IReadOnlyList<Manor> manors, Office? office, string? playerClanId)
    {
        if (playerClanId is null)
        {
            return new List<string>();
        }

        var yours = manors
            .Where(manor => manor.HolderClanId == playerClanId)
            .OrderBy(manor => manor.Id, System.StringComparer.Ordinal)
            .Select(manor => manor.Name)
            .ToList();

        if (office?.HolderClanId == playerClanId)
        {
            yours.Add("the office of " + _names.Office(office!));
        }

        return yours;
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Domain.Offices.Port;
using Bannerlord.Affinities.Domain.Retaining;

namespace Bannerlord.Affinities.Domain.Offices;

/// <summary>Why a house is no candidate for an office.</summary>
public enum CandidateBar
{
    HouseGone,
    OwnPatron,
    NoRoom,
    GreaterThanPatron,
    AtWarWithPatron,
    WrongDegree
}

/// <summary>
/// The houses a patron could give a vacant office to, the best first. His own retainers come
/// before the gentry of the shire, the houses that lord over its seats, and of the gentry those
/// who wear nobody's livery come before another lord's men; within each of the three the house with
/// the fewest offices comes first, then the lowest id. A candidate is of the office's degree, has
/// room for another office, is no greater than the patron and is not at war with him. A patron is
/// never his own candidate, and neither is a house that is no more. The weekly round and a patron who appoints by his own hand both ask
/// here, so they choose from the same houses, and the ledger asks here why a house is left out.
/// </summary>
public sealed class OfficeCandidates
{
    private readonly IOfficeRepository _officeRepository;
    private readonly OfficeRegister _officeRegister;
    private readonly Affinity _affinity;
    private readonly ShireMap _shireMap;
    private readonly ISeats _seats;
    private readonly IExtantHouses _extantHouses;

    public OfficeCandidates(
        IOfficeRepository officeRepository,
        OfficeRegister officeRegister,
        Affinity affinity,
        ShireMap shireMap,
        ISeats seats,
        IExtantHouses extantHouses)
    {
        _officeRepository = officeRepository;
        _officeRegister = officeRegister;
        _affinity = affinity;
        _shireMap = shireMap;
        _seats = seats;
        _extantHouses = extantHouses;
    }

    public IReadOnlyList<string> For(Office office, string patronId)
    {
        IReadOnlyList<string> retainerClanIds = _affinity.RetainersOf(patronId);

        return retainerClanIds.Concat(GentryOfTheShire(office))
            .Distinct()
            .Where(clanId => BarTo(office, patronId, clanId) is null)
            .OrderBy(clanId => PlaceOf(clanId, patronId))
            .ThenBy(clanId => _officeRepository.HeldBy(clanId).Count)
            .ThenBy(clanId => clanId, StringComparer.Ordinal)
            .ToList();
    }

    /// <summary>
    /// Why the house could not take the office at the patron's hand, or null when nothing bars it.
    /// What bars it from every office comes before its degree, which bars it from some.
    /// </summary>
    public CandidateBar? BarTo(Office office, string patronId, string clanId) =>
        !_extantHouses.Stands(clanId) ? CandidateBar.HouseGone :
        clanId == patronId ? CandidateBar.OwnPatron :
        !_officeRegister.HasRoomFor(clanId) ? CandidateBar.NoRoom :
        !_officeRegister.WouldServeUnder(clanId, patronId) ? CandidateBar.GreaterThanPatron :
        _officeRegister.IsAtWarWith(clanId, patronId) ? CandidateBar.AtWarWithPatron :
        !_officeRegister.IsOfRank(clanId, office.Kind) ? CandidateBar.WrongDegree :
        null;

    private int PlaceOf(string clanId, string patronId)
    {
        string? lordClanId = _affinity.LordOf(clanId);

        return lordClanId == patronId ? 0 :
            lordClanId is null ? 1 :
            2;
    }

    private IEnumerable<string> GentryOfTheShire(Office office)
    {
        Shire? shire = _shireMap.Find(office.ShireId);

        if (shire is null)
        {
            yield break;
        }

        foreach (ShireSeat seat in shire.Seats)
        {
            string? lordClanId = _seats.LordClanOf(seat.SettlementId);

            if (lordClanId is not null)
            {
                yield return lordClanId;
            }
        }
    }
}

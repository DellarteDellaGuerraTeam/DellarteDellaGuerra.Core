using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Offices.Port;
using Bannerlord.Affinities.Domain.Standing;

namespace Bannerlord.Affinities.Domain.Offices;

/// <summary>
/// Puts houses into offices and takes them out. It also knows the bars that hold whoever asks:
/// degree, the number of offices one house may hold, and war with the patron.
/// </summary>
public sealed class OfficeRegister
{
    private readonly IOfficeRepository _officeRepository;
    private readonly IHostilities _hostilities;
    private readonly DignityRoll _dignityRoll;
    private readonly OfficeCatalogue _officeCatalogue;
    private readonly IReadOnlyList<IVacancyWatch> _vacancyWatches;

    public OfficeRegister(
        IOfficeRepository officeRepository,
        IHostilities hostilities,
        DignityRoll dignityRoll,
        OfficeCatalogue officeCatalogue,
        IEnumerable<IVacancyWatch>? vacancyWatches = null)
    {
        _officeRepository = officeRepository;
        _hostilities = hostilities;
        _dignityRoll = dignityRoll;
        _officeCatalogue = officeCatalogue;
        _vacancyWatches = vacancyWatches?.ToList() ?? new List<IVacancyWatch>();
    }

    public bool IsOfRank(string clanId, OfficeKind kind) =>
        _dignityRoll.Of(clanId) >= _officeCatalogue.TermsOf(kind).MinimumRank;

    public bool HasRoomFor(string clanId) =>
        _officeRepository.HeldBy(clanId).Count < _officeCatalogue.MaximumOfficesPerHouse;

    /// <summary>No house takes office at the hand of a lesser one.</summary>
    public bool WouldServeUnder(string clanId, string patronId) =>
        _dignityRoll.Of(clanId) <= _dignityRoll.Of(patronId);

    public bool IsAtWarWith(string clanId, string patronId) =>
        _hostilities.AreHostile(clanId, patronId);

    public void Appoint(Office office, string clanId, string patronId, float day)
    {
        int? termDays = _officeCatalogue.TermsOf(office.Kind).TermDays;
        string? holderClanId = _officeRepository.Find(office.Id)?.HolderClanId ?? office.HolderClanId;

        // A house turned out by another's appointment loses what the office asked of it.
        if (holderClanId is not null && holderClanId != clanId)
        {
            TellVacated(office.Id);
        }

        _officeRepository.Save(office with
        {
            HolderClanId = clanId,
            GrantedByPatronId = patronId,
            HeldSinceDay = day,
            TermEndsDay = termDays is null ? null : day + termDays
        });
    }

    public void Vacate(Office office)
    {
        _officeRepository.Save(office with
        {
            HolderClanId = null,
            GrantedByPatronId = null,
            HeldSinceDay = null,
            TermEndsDay = null
        });
        TellVacated(office.Id);
    }

    /// <summary>
    /// Empties the offices the house holds by the gift of one patron and returns how many there
    /// were. A man who leaves his lord gives back what that lord gave him; what he holds of
    /// others stays his.
    /// </summary>
    public int VacateGiftsOf(string clanId, string patronId)
    {
        Office[] gifts = _officeRepository.HeldBy(clanId).Where(office => office.GrantedByPatronId == patronId).ToArray();

        foreach (Office office in gifts)
        {
            Vacate(office);
        }

        return gifts.Length;
    }

    /// <summary>Empties every office the house holds and returns how many there were.</summary>
    public int VacateAllOf(string clanId)
    {
        Office[] held = _officeRepository.HeldBy(clanId).ToArray();

        foreach (Office office in held)
        {
            Vacate(office);
        }

        return held.Length;
    }

    private void TellVacated(string officeId)
    {
        foreach (IVacancyWatch vacancyWatch in _vacancyWatches)
        {
            vacancyWatch.Vacated(officeId);
        }
    }
}

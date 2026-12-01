using System.Collections.Generic;
using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Jurisdiction.Port;
using Bannerlord.Affinities.Domain.Offices.Port;

namespace Bannerlord.Affinities.Domain.Offices;

public enum VacancyReason
{
    TermEnded,
    NewPatron,
    AtWarWithPatron,
    DegreeLost,
    HouseGone,
    Withdrawn
}

/// <summary>An office that fell vacant, as it stood while it was held.</summary>
public readonly struct Vacancy
{
    public Vacancy(Office office, VacancyReason reason)
    {
        Office = office;
        Reason = reason;
    }

    public Office Office { get; }
    public VacancyReason Reason { get; }
}

/// <summary>
/// The daily look over every office. An office falls vacant when the house that holds it is no
/// more, when its term runs out, when its gift passes to another patron, when its holder goes to
/// war with the patron, or when the house is no longer of the degree the office asks. Who the
/// patron is comes from the shires as drawn, so while the drawing is not all the map yields no
/// office is taken for a changed patron: the patron may only have changed in the drawing.
/// </summary>
public sealed class ReviewOfficesUseCase
{
    private readonly IOfficeRepository _officeRepository;
    private readonly OfficePatrons _officePatrons;
    private readonly OfficeRegister _officeRegister;
    private readonly IExtantHouses _extantHouses;
    private readonly IShireAuthority _shireAuthority;

    public ReviewOfficesUseCase(
        IOfficeRepository officeRepository,
        OfficePatrons officePatrons,
        OfficeRegister officeRegister,
        IExtantHouses extantHouses,
        IShireAuthority shireAuthority)
    {
        _officeRepository = officeRepository;
        _officePatrons = officePatrons;
        _officeRegister = officeRegister;
        _extantHouses = extantHouses;
        _shireAuthority = shireAuthority;
    }

    public IReadOnlyList<Vacancy> Execute(float day)
    {
        var vacancies = new List<Vacancy>();

        foreach (Office office in _officeRepository.GetAll())
        {
            if (office.HolderClanId is null)
            {
                continue;
            }

            VacancyReason? reason = ReasonToVacate(office, day);

            if (reason is null)
            {
                continue;
            }

            _officeRegister.Vacate(office);
            vacancies.Add(new Vacancy(office, reason.Value));
        }

        return vacancies;
    }

    private VacancyReason? ReasonToVacate(Office office, float day)
    {
        if (!_extantHouses.Stands(office.HolderClanId!))
        {
            return VacancyReason.HouseGone;
        }

        if (office.TermEndsDay is not null && day >= office.TermEndsDay)
        {
            return VacancyReason.TermEnded;
        }

        if (_officePatrons.PatronOf(office) != office.GrantedByPatronId && _shireAuthority.IsAuthoritative())
        {
            return VacancyReason.NewPatron;
        }

        // The patron is now the one who gave the office, or the drawing cannot say who he is.
        string? patronId = office.GrantedByPatronId;

        if (patronId is not null && _officeRegister.IsAtWarWith(office.HolderClanId!, patronId))
        {
            return VacancyReason.AtWarWithPatron;
        }

        return _officeRegister.IsOfRank(office.HolderClanId!, office.Kind) ? null : VacancyReason.DegreeLost;
    }
}

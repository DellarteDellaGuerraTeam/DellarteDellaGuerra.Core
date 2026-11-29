using System.Collections.Generic;
using Bannerlord.Affinities.Domain.Offices.Port;

namespace Bannerlord.Affinities.Domain.Offices;

public enum VacancyReason
{
    TermEnded,
    NewPatron,
    AtWarWithPatron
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
/// The daily look over every office. An office falls vacant when its term runs out, when its gift
/// passes to another patron, or when its holder goes to war with the patron.
/// </summary>
public sealed class ReviewOfficesUseCase
{
    private readonly IOfficeRepository _officeRepository;
    private readonly OfficePatrons _officePatrons;
    private readonly OfficeRegister _officeRegister;

    public ReviewOfficesUseCase(
        IOfficeRepository officeRepository,
        OfficePatrons officePatrons,
        OfficeRegister officeRegister)
    {
        _officeRepository = officeRepository;
        _officePatrons = officePatrons;
        _officeRegister = officeRegister;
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
        if (office.TermEndsDay is not null && day >= office.TermEndsDay)
        {
            return VacancyReason.TermEnded;
        }

        string? patronId = _officePatrons.PatronOf(office);

        if (patronId != office.GrantedByPatronId)
        {
            return VacancyReason.NewPatron;
        }

        if (patronId is not null && _officeRegister.IsAtWarWith(office.HolderClanId!, patronId))
        {
            return VacancyReason.AtWarWithPatron;
        }

        return null;
    }
}

using Bannerlord.Affinities.Domain.Duties.Port;
using Bannerlord.Affinities.Domain.Offices.Port;

namespace Bannerlord.Affinities.Domain.Duties;

/// <summary>
/// An office emptied, or passed to another house, takes its open duty, its cycle and its count of
/// neglects with it, at once: an office lost and got back before the next round starts afresh.
/// </summary>
public sealed class DutiesEndWithOffice : IVacancyWatch
{
    private readonly IDutyRepository _dutyRepository;

    public DutiesEndWithOffice(IDutyRepository dutyRepository)
    {
        _dutyRepository = dutyRepository;
    }

    public void Vacated(string officeId)
    {
        _dutyRepository.Remove(officeId);
        _dutyRepository.RemoveCycle(officeId);
    }
}

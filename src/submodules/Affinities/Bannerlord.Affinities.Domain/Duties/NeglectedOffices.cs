using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Duties.Port;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Offices.Port;

namespace Bannerlord.Affinities.Domain.Duties;

/// <summary>
/// The offices of a house whose last duty was left undone, as the patron of each sees them: a
/// patron remembers it until the next duty of that office is done. An office lost and got back
/// since starts with a clean slate, as its duties do.
/// </summary>
public sealed class NeglectedOffices
{
    private readonly IOfficeRepository _officeRepository;
    private readonly IDutyRepository _dutyRepository;
    private readonly DutyDischarge _dutyDischarge;

    public NeglectedOffices(IOfficeRepository officeRepository, IDutyRepository dutyRepository, DutyDischarge dutyDischarge)
    {
        _officeRepository = officeRepository;
        _dutyRepository = dutyRepository;
        _dutyDischarge = dutyDischarge;
    }

    public IReadOnlyList<Office> OfPatron(string patronId, string clanId) =>
        _officeRepository.HeldBy(clanId)
            .Where(office => _dutyDischarge.PatronOf(office, clanId) == patronId && LastWasNeglected(office))
            .ToList();

    private bool LastWasNeglected(Office office)
    {
        DutyCycle? cycle = _dutyRepository.FindCycle(office.Id);

        return cycle is not null && cycle.HeldSinceDay == office.HeldSinceDay && cycle.NeglectedInARow > 0;
    }
}

using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Duties.Port;
using Bannerlord.Affinities.Domain.Offices;

namespace Bannerlord.Affinities.Domain.Duties;

/// <summary>
/// Lays the next duty of an office on its holder. The office's duties come in turn; a kind that
/// cannot be laid (a court with no house to be at law, a march with no castle) gives way to the
/// next, and so does one whose every place is hindered now. The place and the case are drawn now
/// and kept with the duty, so neither changes however often the player looks or reloads. The next duty is laid a cadence after this one.
/// </summary>
public sealed class LayDutyUseCase
{
    private readonly IDutyRepository _dutyRepository;
    private readonly DutyPlans _dutyPlans;
    private readonly DutyPlaces _dutyPlaces;
    private readonly CourtCases _courtCases;
    private readonly DutyRules _dutyRules;

    public LayDutyUseCase(
        IDutyRepository dutyRepository,
        DutyPlans dutyPlans,
        DutyPlaces dutyPlaces,
        CourtCases courtCases,
        DutyRules dutyRules)
    {
        _dutyRepository = dutyRepository;
        _dutyPlans = dutyPlans;
        _dutyPlaces = dutyPlaces;
        _courtCases = courtCases;
        _dutyRules = dutyRules;
    }

    /// <summary>
    /// Lays the duty and returns it, or null when the office has none that can be laid now. A kind
    /// given lays that kind and no other. A duty already open is replaced.
    /// </summary>
    public Duty? Execute(Office office, DutyCycle cycle, string playerClanId, float day, DutyKind? kind = null)
    {
        IReadOnlyList<DutyKind> kinds = _dutyPlans.KindsOf(office.Kind);
        IEnumerable<int> turns = kind is null
            ? Enumerable.Range(0, kinds.Count).Select(step => (cycle.Turn + step) % kinds.Count)
            : kinds.Contains(kind.Value) ? new[] { IndexOf(kinds, kind.Value) } : new int[0];

        foreach (int turn in turns)
        {
            Duty? duty = Laid(office, cycle, kinds[turn], playerClanId, day);

            if (duty is null)
            {
                continue;
            }

            _dutyRepository.Save(duty);
            _dutyRepository.SaveCycle(cycle with
            {
                NextLayDay = day + _dutyRules.DutyEveryDays,
                Turn = turn + 1,
                LastCaseThingId = duty.Case?.ThingId ?? cycle.LastCaseThingId,
                LastCasePlaceId = duty.Case?.PlaceId ?? cycle.LastCasePlaceId
            });

            return duty;
        }

        return null;
    }

    private Duty? Laid(Office office, DutyCycle cycle, DutyKind kind, string playerClanId, float day)
    {
        if (!_dutyPlaces.HasPlaceFor(office, kind, playerClanId))
        {
            return null;
        }

        bool isCourt = _dutyPlans.IsCourt(kind);
        string? placeId = _dutyPlaces.Draw(office, kind, playerClanId, isCourt ? cycle.LastCasePlaceId : null);
        CourtCase? courtCase = isCourt ? _courtCases.Draw(office, kind, placeId!, playerClanId, cycle.LastCaseThingId) : null;

        if (isCourt && courtCase is null)
        {
            return null;
        }

        return new Duty(office.Id, kind, day, day + _dutyRules.DaysToDo, placeId, _dutyPlans.AmountFor(kind), false, courtCase);
    }

    private static int IndexOf(IReadOnlyList<DutyKind> kinds, DutyKind kind)
    {
        for (int index = 0; index < kinds.Count; index++)
        {
            if (kinds[index] == kind)
            {
                return index;
            }
        }

        return -1;
    }
}

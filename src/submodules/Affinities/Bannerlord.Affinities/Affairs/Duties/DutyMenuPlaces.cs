using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Duties;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// The settlements whose menu gained or lost a duty's option in a round: a duty laid (or laid again)
/// there, and one there that lapsed, was set aside or cost the office. Warnings change no option.
/// </summary>
public sealed class DutyMenuPlaces
{
    public IReadOnlyList<string> Touched(IReadOnlyList<DutyEvent> dutyEvents) =>
        dutyEvents
            .Where(dutyEvent => dutyEvent.Kind != DutyEventKind.Warned && dutyEvent.Duty.PlaceId is not null)
            .Select(dutyEvent => dutyEvent.Duty.PlaceId!)
            .Distinct()
            .ToList();
}

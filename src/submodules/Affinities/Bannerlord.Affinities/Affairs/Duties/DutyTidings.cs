using System.Collections.Generic;
using Bannerlord.Affinities.Domain.Duties;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// Tells the player on the map what the round of duties did: a duty laid, and with it the word of
/// his own lord when a man of his is at law before the court; a duty near its day; one laid again;
/// one neglected; and an office lost for neglect.
/// </summary>
public sealed class DutyTidings
{
    private readonly Notifier _notifier;
    private readonly DutyTidingWords _dutyTidingWords;
    private readonly DutyAffairs _dutyAffairs;

    public DutyTidings(Notifier notifier, DutyTidingWords dutyTidingWords, DutyAffairs dutyAffairs)
    {
        _notifier = notifier;
        _dutyTidingWords = dutyTidingWords;
        _dutyAffairs = dutyAffairs;
    }

    public void Tell(IReadOnlyList<DutyEvent> dutyEvents)
    {
        foreach (DutyEvent dutyEvent in dutyEvents)
        {
            _notifier.Announce(_dutyTidingWords.Of(dutyEvent));

            if (dutyEvent.Kind == DutyEventKind.Laid && dutyEvent.Duty.Case?.LordsManId is not null)
            {
                _notifier.Announce(_dutyAffairs.Turned(dutyEvent.Duty, _dutyTidingWords.LordLeans(dutyEvent.Duty)));
            }
        }
    }
}

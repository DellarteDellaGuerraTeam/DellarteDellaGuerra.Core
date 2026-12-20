using System;
using System.Linq;
using Bannerlord.Affinities.Domain.Duties.Port;

namespace Bannerlord.Affinities.Domain.Duties;

/// <summary>
/// Whether an officer is known to be corrupt in an office: a judgement sold or pickings taken is a
/// corrupt act, and when enough of the last duties of that office were done so, this one counted,
/// its patron hears of it.
/// </summary>
public sealed class CorruptionHabit
{
    private readonly IJudgementRoll _judgementRoll;
    private readonly DutyRules _dutyRules;

    public CorruptionHabit(IJudgementRoll judgementRoll, DutyRules dutyRules)
    {
        _judgementRoll = judgementRoll;
        _dutyRules = dutyRules;
    }

    /// <summary>Whether one more corrupt act in the office now would make a habit of it.</summary>
    public bool WouldMakeAHabit(string? officeId)
    {
        if (officeId is null)
        {
            return false;
        }

        var recent = _judgementRoll.Recent(officeId);
        int corrupt = recent.Skip(Math.Max(0, recent.Count - (_dutyRules.JudgementsRemembered - 1))).Count(each => each) + 1;

        return corrupt >= _dutyRules.SoldJudgementsForAHabit;
    }

    public void Record(string officeId, bool corrupt) => _judgementRoll.Record(officeId, corrupt);
}

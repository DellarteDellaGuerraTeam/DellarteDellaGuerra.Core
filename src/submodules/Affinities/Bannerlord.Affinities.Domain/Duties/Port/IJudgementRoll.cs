using System.Collections.Generic;

namespace Bannerlord.Affinities.Domain.Duties.Port;

/// <summary>
/// The duties of each office the player has done, oldest first: whether each was done corruptly,
/// a judgement sold or pickings taken.
/// </summary>
public interface IJudgementRoll
{
    void Record(string officeId, bool corrupt);
    IReadOnlyList<bool> Recent(string officeId);
}

using System.Collections.Generic;

namespace Bannerlord.Affinities.Domain.Duties.Port;

/// <summary>The player's judgements at court, oldest first: whether each was sold.</summary>
public interface IJudgementRoll
{
    void Record(bool sold);
    IReadOnlyList<bool> Recent();
}

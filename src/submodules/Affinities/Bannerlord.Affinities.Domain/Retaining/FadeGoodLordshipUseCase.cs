using System;
using System.Collections.Generic;

namespace Bannerlord.Affinities.Domain.Retaining;

/// <summary>
/// Memories fade: each week a lord's name for good lordship moves one step back towards the
/// middle, so that a name must be kept up by new deeds and a bad one can be lived down.
/// </summary>
public sealed class FadeGoodLordshipUseCase
{
    private readonly GoodLordship _goodLordship;
    private readonly RetainingRules _retainingRules;

    public FadeGoodLordshipUseCase(GoodLordship goodLordship, RetainingRules retainingRules)
    {
        _goodLordship = goodLordship;
        _retainingRules = retainingRules;
    }

    /// <summary>Returns how many houses' names moved.</summary>
    public int Execute(IReadOnlyList<string> clanIds)
    {
        int faded = 0;

        foreach (string clanId in clanIds)
        {
            int step = Math.Sign(_retainingRules.StartingGoodLordship - _goodLordship.ScoreOf(clanId));

            if (step == 0)
            {
                continue;
            }

            _goodLordship.Shift(clanId, step);
            faded++;
        }

        return faded;
    }
}

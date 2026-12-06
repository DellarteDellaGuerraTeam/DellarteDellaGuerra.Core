using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Accounts;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Retaining;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// What the weekly round tells a lord whose affinity held: his retainers were paid, and what the
/// week cost him. A week with fees unpaid or a retainer gone has its own tidings, so it gets none
/// of these, nor does a lord with nobody in his livery.
/// </summary>
public sealed class RetainersPaidWords
{
    private readonly DailyRate _dailyRate;

    public RetainersPaidWords(DailyRate dailyRate)
    {
        _dailyRate = dailyRate;
    }

    public string? ForTheWeek(IReadOnlyList<Indenture> kept, bool feesUnpaid, bool anyLeft)
    {
        if (kept.Count == 0 || feesUnpaid || anyLeft)
        {
            return null;
        }

        int week = kept.Sum(indenture => _dailyRate.Of(indenture.AnnualFee) * FeudalYear.DaysInWeek);

        return kept.Count == 1
            ? "Your retainer is paid: " + week + " denars for the week. They keep your livery."
            : "Your retainers are paid: " + week + " denars for the week. All " + kept.Count + " keep your livery.";
    }
}

using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Accounts;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Domain.Retaining.Port;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// What the weekly round tells a lord whose affinity stood still: that his retainers keep his
/// livery, and what their fees come to in a week. It claims no payment, for the fees are drawn in
/// the daily accounts. A week in which anything changed in his affinity (a retainer joined, left,
/// was dubbed or had his fee re-rated, or fees went unpaid) has its own tidings and gets none of
/// these, nor does a lord with nobody in his livery. It also looks at the state, not only at the
/// round's lists: it is silent when any of his indentures was sealed within the week (even by his own
/// hand outside the round), and when the retainers he holds, with their fees, are not the same as at
/// the weekly round before. That memory is kept in memory only, so the first round of a session is
/// silent, and it is forgotten when a session starts.
/// </summary>
public sealed class RetainersKeptWords
{
    private readonly IIndentureRepository _indentureRepository;
    private readonly DailyRate _dailyRate;
    private IReadOnlyDictionary<string, int>? _heldLastRound;

    public RetainersKeptWords(IIndentureRepository indentureRepository, DailyRate dailyRate)
    {
        _indentureRepository = indentureRepository;
        _dailyRate = dailyRate;
    }

    public string? ForTheWeek(
        string? lordClanId,
        IReadOnlyList<string> unpaid,
        AffinityReview review,
        IReadOnlyList<Indenture> dubbed,
        IReadOnlyList<Indenture> reRated,
        RetainingRound round,
        float today)
    {
        if (lordClanId is null || unpaid.Contains(lordClanId))
        {
            return null;
        }

        IReadOnlyList<Indenture> kept = _indentureRepository.GetByLord(lordClanId)
            .Where(indenture => indenture.RetainerClanId != lordClanId)
            .ToList();
        IReadOnlyDictionary<string, int> held =
            kept.ToDictionary(indenture => indenture.RetainerClanId, indenture => indenture.AnnualFee);
        IReadOnlyDictionary<string, int>? before = _heldLastRound;
        _heldLastRound = held;

        bool changed = review.NameSunk.Concat(review.RealmParted).Concat(review.Outgrown).Concat(review.HouseGone)
            .Concat(review.Hostile).Concat(round.Left).Concat(round.Sealed).Concat(dubbed).Concat(reRated)
            .Any(indenture => indenture.LordClanId == lordClanId);

        if (changed || !SameAs(before, held) || kept.Any(each => today - each.SealedDay < FeudalYear.DaysInWeek))
        {
            return null;
        }

        if (kept.Count == 0)
        {
            return null;
        }

        int week = kept.Sum(indenture => _dailyRate.Of(indenture.AnnualFee) * FeudalYear.DaysInWeek);

        return kept.Count == 1
            ? "Your retainer keeps your livery. The fee comes to " + week + " denars a week."
            : "Your " + kept.Count + " retainers keep your livery. Their fees come to " + week + " denars a week.";
    }

    public void Forget()
    {
        _heldLastRound = null;
    }

    private static bool SameAs(IReadOnlyDictionary<string, int>? before, IReadOnlyDictionary<string, int> held) =>
        before is not null
        && before.Count == held.Count
        && held.All(each => before.TryGetValue(each.Key, out int fee) && fee == each.Value);
}

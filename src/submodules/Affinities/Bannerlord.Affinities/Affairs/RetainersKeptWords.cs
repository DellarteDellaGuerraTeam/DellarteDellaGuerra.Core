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
/// these, nor does a lord with nobody in his livery.
/// </summary>
public sealed class RetainersKeptWords
{
    private readonly IIndentureRepository _indentureRepository;
    private readonly DailyRate _dailyRate;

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
        RetainingRound round)
    {
        if (lordClanId is null || unpaid.Contains(lordClanId))
        {
            return null;
        }

        bool changed = review.NameSunk.Concat(review.RealmParted).Concat(review.Outgrown).Concat(review.HouseGone)
            .Concat(round.Left).Concat(round.Sealed).Concat(dubbed).Concat(reRated)
            .Any(indenture => indenture.LordClanId == lordClanId);

        if (changed)
        {
            return null;
        }

        IReadOnlyList<Indenture> kept = _indentureRepository.GetByLord(lordClanId)
            .Where(indenture => indenture.RetainerClanId != lordClanId)
            .ToList();

        if (kept.Count == 0)
        {
            return null;
        }

        int week = kept.Sum(indenture => _dailyRate.Of(indenture.AnnualFee) * FeudalYear.DaysInWeek);

        return kept.Count == 1
            ? "Your retainer keeps your livery. The fee comes to " + week + " denars a week."
            : "Your " + kept.Count + " retainers keep your livery. Their fees come to " + week + " denars a week.";
    }
}
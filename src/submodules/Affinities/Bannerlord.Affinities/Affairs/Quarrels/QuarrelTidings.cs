using System.Collections.Generic;
using Bannerlord.Affinities.Domain.Quarrels;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// Tells the player on the map how the quarrels he had a part in ended at the daily round. One he
/// never answered ended as if he had left it alone, and the tiding says so first.
/// </summary>
public sealed class QuarrelTidings
{
    private readonly QuarrelTidingWords _quarrelTidingWords;
    private readonly Notifier _notifier;

    public QuarrelTidings(QuarrelTidingWords quarrelTidingWords, Notifier notifier)
    {
        _quarrelTidingWords = quarrelTidingWords;
        _notifier = notifier;
    }

    public void TellRound(IReadOnlyList<QuarrelOutcome> outcomes, string playerClanId)
    {
        foreach (QuarrelOutcome outcome in outcomes)
        {
            string? tiding = OfRound(outcome, playerClanId);

            if (tiding is not null)
            {
                _notifier.Announce(tiding);
            }
        }
    }

    /// <summary>The tiding of an outcome of the round, or null when the player is told nothing of it.</summary>
    public string? OfRound(QuarrelOutcome outcome, string playerClanId)
    {
        string? tiding = _quarrelTidingWords.Of(outcome, playerClanId);
        bool unanswered = outcome.End is { Kind: QuarrelEndKind.LeftAlone } || outcome.End is { Kind: QuarrelEndKind.ByWeight, Quarrel.Part: QuarrelPart.HisCourt };

        return tiding is null ? null : unanswered ? "The quarrel's days ran out unanswered. " + tiding : tiding;
    }
}

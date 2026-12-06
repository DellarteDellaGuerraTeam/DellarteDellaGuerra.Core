using System.Collections.Generic;
using Bannerlord.Affinities.Domain.Inheritance;
using Bannerlord.Affinities.Domain.Standing;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// What the player's heir is told on taking up the house: the degree the house counts as, its
/// title counted as the ledger counts it, and what of the estate and the offices waits on him.
/// The ladder may say baron for a duke's house, for the ladder stops at baron.
/// </summary>
public sealed class SuccessionTidings
{
    private readonly DignityRoll _dignityRoll;
    private readonly Notifier _notifier;

    public SuccessionTidings(DignityRoll dignityRoll, Notifier notifier)
    {
        _dignityRoll = dignityRoll;
        _notifier = notifier;
    }

    public void Tell(string clanId, SuccessionOutcome outcome)
    {
        foreach (string tiding in Wording(clanId, outcome))
        {
            _notifier.Announce(tiding);
        }
    }

    /// <summary>The tidings in the order they are told, the heir already at the head of the house.</summary>
    public IReadOnlyList<string> Wording(string clanId, SuccessionOutcome outcome)
    {
        var tidings = new List<string> { "You succeed as " + _dignityRoll.Of(clanId).ToString().ToLowerInvariant() + "." };

        if (outcome.InLivery > 0)
        {
            tidings.Add(outcome.InLivery == 1
                ? "1 of your manors awaits livery: pay the relief, or serve its lord as a soldier."
                : outcome.InLivery + " of your manors await livery: pay the relief, or serve their lord as a soldier.");
        }

        if (outcome.InWardship > 0)
        {
            tidings.Add(outcome.InWardship + " of your manors " + (outcome.InWardship == 1 ? "is" : "are")
                        + " held in wardship until you come of age.");
        }

        if (outcome.OfficesLost > 0)
        {
            tidings.Add("The offices your predecessor held have fallen vacant.");
        }

        return tidings;
    }
}

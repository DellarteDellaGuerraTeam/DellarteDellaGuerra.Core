using System.Collections.Generic;
using Bannerlord.Affinities.Domain.Mustering;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// Tells the player what the muster round brought him: his lord's summons and how he answered
/// it, a summons that lapsed, and the end of his own muster. Each is told once, when it happens.
/// </summary>
public sealed class MusterTidings
{
    private readonly Notifier _notifier;
    private readonly MusterWords _musterWords;
    private readonly MusterRules _musterRules;

    public MusterTidings(Notifier notifier, MusterWords musterWords, MusterRules musterRules)
    {
        _notifier = notifier;
        _musterWords = musterWords;
        _musterRules = musterRules;
    }

    public void TellCalled(IEnumerable<MusterCall> musterCalls)
    {
        foreach (MusterCall musterCall in musterCalls)
        {
            if (musterCall.PlayerSummons == SummonsState.Awaited)
            {
                _notifier.Announce(_musterWords.Summoned(musterCall.LordClanId, _musterRules));
            }
        }
    }

    public void TellSummons(IEnumerable<SummonsOutcome> outcomes)
    {
        foreach (SummonsOutcome outcome in outcomes)
        {
            _notifier.Announce(outcome.State == SummonsState.Answered
                ? _musterWords.Answered(outcome.Call.LordClanId, outcome.Favour)
                : _musterWords.Shirked(outcome.Call.LordClanId, outcome.Favour));
        }
    }

    public void TellEndings(IEnumerable<MusterEnding> endings, string? playerClanId)
    {
        foreach (MusterEnding ending in endings)
        {
            if (ending.Call.LordClanId == playerClanId)
            {
                _notifier.Announce(_musterWords.MusterOver(ending.IdleClanIds, ending.GoodLordship));
            }

            if (ending.SummonsLapsed)
            {
                _notifier.Log(_musterWords.Lapsed(ending.Call.LordClanId));
            }
        }
    }
}

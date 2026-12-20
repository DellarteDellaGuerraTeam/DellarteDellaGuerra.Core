using Bannerlord.Affinities.Domain.Mustering;
using Bannerlord.Affinities.Domain.Mustering.Port;
using Bannerlord.Affinities.Domain.Retaining;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// The player, as a lord, calls out his men: all of them by riders from a settlement, or one
/// house face to face, and sends a house home. Each act comes back in words fit to show him.
/// </summary>
public sealed class MusterAffairs
{
    private readonly CallMusterUseCase _callMusterUseCase;
    private readonly EndMusterUseCase _endMusterUseCase;
    private readonly IMusterRoll _musterRoll;
    private readonly IMusterMemory _musterMemory;
    private readonly Affinity _affinity;
    private readonly MusterWords _musterWords;
    private readonly MusterRules _musterRules;

    public MusterAffairs(
        CallMusterUseCase callMusterUseCase,
        EndMusterUseCase endMusterUseCase,
        IMusterRoll musterRoll,
        IMusterMemory musterMemory,
        Affinity affinity,
        MusterWords musterWords,
        MusterRules musterRules)
    {
        _callMusterUseCase = callMusterUseCase;
        _endMusterUseCase = endMusterUseCase;
        _musterRoll = musterRoll;
        _musterMemory = musterMemory;
        _affinity = affinity;
        _musterWords = musterWords;
        _musterRules = musterRules;
    }

    public bool RetainsAnyone(string playerClanId) => _affinity.RetainerCountOf(playerClanId) > 0;

    /// <summary>Why the player cannot call out all his men now, or null when he can.</summary>
    public string? WhyNotCallAll(string playerClanId, float day)
    {
        MusterCallResult bar = _callMusterUseCase.BarToGeneralCall(playerClanId, day);

        return bar == MusterCallResult.Called
            ? null
            : _musterWords.Refusal(
                bar, _callMusterUseCase.DaysUntilGeneralCall(playerClanId, day), _musterRoll.Find(playerClanId)?.EndDay ?? day);
    }

    public Outcome CallAll(string playerClanId, float day)
    {
        string? refusal = WhyNotCallAll(playerClanId, day);

        if (refusal is not null)
        {
            return new Outcome(false, refusal);
        }

        _callMusterUseCase.CallGeneral(playerClanId, day);
        MusterCall musterCall = _musterRoll.Find(playerClanId)!;

        return new Outcome(true, _musterWords.Called(musterCall.CalledClanIds, musterCall.EndDay));
    }

    public bool IsCalled(string playerClanId, string retainerClanId) =>
        _musterRoll.Find(playerClanId)?.Calls(retainerClanId) == true;

    /// <summary>Calls one house of his livery; returns what its head answers him.</summary>
    public string CallOne(string playerClanId, string retainerClanId, float day, bool playerIsFemale = false)
    {
        MusterCallResult result = _callMusterUseCase.CallOne(playerClanId, retainerClanId, day);

        return result == MusterCallResult.NotRetainer
            ? _musterWords.Refusal(result, 0, day, retainerClanId)
            : _musterWords.RetainerRides(result, playerIsFemale);
    }

    /// <summary>
    /// What the lord whose livery the player wears says to him of a muster: of the one running,
    /// when the player was summoned to it, else a reproach for one he shirked lately; null when
    /// there is nothing to say.
    /// </summary>
    public string? LordSays(string playerClanId, string lordClanId, float day)
    {
        MusterCall? running = _musterRoll.Find(lordClanId);
        MusterShirk? shirk = _musterMemory.Shirk();

        if (_affinity.LordOf(playerClanId) != lordClanId)
        {
            return null;
        }

        if (running is not null && running.PlayerSummons != SummonsState.NotSummoned)
        {
            return _musterWords.LordSays(running.PlayerSummons, running.AnswerByDay);
        }

        return shirk is not null && shirk.LordClanId == lordClanId && day - shirk.Day <= _musterRules.ReproachDays
            ? _musterWords.LordSays(SummonsState.Shirked, shirk.Day)
            : null;
    }

    /// <summary>Sends a called house home; returns the tiding, or null when the house was not called.</summary>
    public string? SendHome(string playerClanId, string retainerClanId, float day)
    {
        MusterEnding? ending = _endMusterUseCase.SendHome(playerClanId, retainerClanId, day);

        return ending is null
            ? null
            : _musterWords.SentHome(retainerClanId, ending.IdleClanIds.Count > 0, ending.GoodLordship);
    }
}

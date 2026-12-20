using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Mustering.Port;
using Bannerlord.Affinities.Domain.Patronage.Port;
using Bannerlord.Affinities.Domain.Retaining;

namespace Bannerlord.Affinities.Domain.Mustering;

public enum MusterCallResult
{
    Called,
    Joined,
    AlreadyCalled,
    NoRetainers,
    NotRetainer,
    TooSoon
}

/// <summary>
/// A lord calls out the houses of his livery for a fortnight. A lord at private war does it for
/// his war; the player does it for his own reasons, all his men at once no more than once in 28
/// days unless he is at private war, or one house at a time whenever he likes. The houses called
/// are those retained at the call. When the player wears the caller's livery he is summoned too.
/// </summary>
public sealed class CallMusterUseCase
{
    private readonly IMusterRoll _musterRoll;
    private readonly IMusterMemory _musterMemory;
    private readonly IMusterRumours _musterRumours;
    private readonly IFeuds _feuds;
    private readonly Affinity _affinity;
    private readonly MusterRules _musterRules;

    public CallMusterUseCase(
        IMusterRoll musterRoll,
        IMusterMemory musterMemory,
        IMusterRumours musterRumours,
        IFeuds feuds,
        Affinity affinity,
        MusterRules musterRules)
    {
        _musterRoll = musterRoll;
        _musterMemory = musterMemory;
        _musterRumours = musterRumours;
        _feuds = feuds;
        _affinity = affinity;
        _musterRules = musterRules;
    }

    /// <summary>A lord at private war calls out his men; the first war he leads is the cause.</summary>
    public MusterCall? CallForFeud(string lordClanId, string? playerClanId, float day, float? days = null)
    {
        IReadOnlyList<Feud> feuds = _feuds.FeudsOf(lordClanId);

        if (feuds.Count == 0)
        {
            return null;
        }

        MusterCall? musterCall = CallEveryRetainer(
            lordClanId, MusterCause.PrivateWar, feuds[0].WarId, feuds[0].EnemyClanId, playerClanId, day, days);

        if (musterCall is not null)
        {
            _musterRumours.Called(musterCall, day);
        }

        return musterCall;
    }

    /// <summary>
    /// Stages a muster for a lord with no private war, as one for a war would be called: every
    /// house he retains is called and the player summoned when he wears the lord's livery.
    /// </summary>
    public MusterCall? CallStaged(string lordClanId, string? playerClanId, float day, float? days = null) =>
        CallEveryRetainer(lordClanId, MusterCause.Console, null, null, playerClanId, day, days);

    /// <summary>
    /// Days before the lord may call all his men out again; 0 when he may now. A lord at private
    /// war may call them whenever he will.
    /// </summary>
    public int DaysUntilGeneralCall(string lordClanId, float day)
    {
        float? last = _musterMemory.LastGeneralCall(lordClanId);

        if (last is null || _feuds.FeudsOf(lordClanId).Count > 0)
        {
            return 0;
        }

        float due = last.Value + _musterRules.GeneralCallIntervalDays;

        return day >= due ? 0 : (int)System.Math.Ceiling(due - day);
    }

    /// <summary>What stands in the way of calling out all the lord's men now; <see cref="MusterCallResult.Called"/> when nothing does.</summary>
    public MusterCallResult BarToGeneralCall(string lordClanId, float day)
    {
        IReadOnlyList<string> retainers = _affinity.RetainersOf(lordClanId);
        MusterCall? running = _musterRoll.Find(lordClanId);

        return retainers.Count == 0 ? MusterCallResult.NoRetainers :
            running is not null && retainers.All(running.Calls) ? MusterCallResult.AlreadyCalled :
            DaysUntilGeneralCall(lordClanId, day) > 0 ? MusterCallResult.TooSoon :
            MusterCallResult.Called;
    }

    /// <summary>The player calls out every house of his livery, joining any he has already called one by one.</summary>
    public MusterCallResult CallGeneral(string lordClanId, float day, float? days = null)
    {
        MusterCallResult bar = BarToGeneralCall(lordClanId, day);

        if (bar != MusterCallResult.Called)
        {
            return bar;
        }

        IReadOnlyList<string> retainers = _affinity.RetainersOf(lordClanId);
        MusterCall? running = _musterRoll.Find(lordClanId);
        MusterCall musterCall = (running ?? NewPlayerCall(lordClanId, day)).WithCalled(retainers)
            with { EndDay = day + (days ?? _musterRules.MusterDays) };
        _musterRoll.Save(musterCall);
        _musterMemory.NoteGeneralCall(lordClanId, day);
        _musterRumours.Called(musterCall, day);

        return running is null ? MusterCallResult.Called : MusterCallResult.Joined;
    }

    /// <summary>The player calls one house of his livery to ride with him.</summary>
    public MusterCallResult CallOne(string lordClanId, string retainerClanId, float day)
    {
        MusterCall? running = _musterRoll.Find(lordClanId);

        if (_affinity.LordOf(retainerClanId) != lordClanId)
        {
            return MusterCallResult.NotRetainer;
        }

        if (running is not null && running.Calls(retainerClanId))
        {
            return MusterCallResult.AlreadyCalled;
        }

        _musterRoll.Save((running ?? NewPlayerCall(lordClanId, day)).WithCalled(new[] { retainerClanId }));

        return running is null ? MusterCallResult.Called : MusterCallResult.Joined;
    }

    private MusterCall? CallEveryRetainer(
        string lordClanId, MusterCause cause, string? warId, string? enemyClanId, string? playerClanId, float day, float? days)
    {
        IReadOnlyList<string> retainers = _affinity.RetainersOf(lordClanId);

        if (retainers.Count == 0 || _musterRoll.Find(lordClanId) is not null)
        {
            return null;
        }

        bool summonsPlayer = playerClanId is not null && retainers.Contains(playerClanId);
        var musterCall = new MusterCall(
            lordClanId, cause, warId, enemyClanId, day, day + (days ?? _musterRules.MusterDays), retainers,
            new List<string>(), summonsPlayer ? SummonsState.Awaited : SummonsState.NotSummoned, day + _musterRules.AnswerDays);
        _musterRoll.Save(musterCall);

        return musterCall;
    }

    private MusterCall NewPlayerCall(string lordClanId, float day) =>
        new(lordClanId, MusterCause.PlayerCall, null, null, day, day + _musterRules.MusterDays,
            new List<string>(), new List<string>(), SummonsState.NotSummoned, day);
}

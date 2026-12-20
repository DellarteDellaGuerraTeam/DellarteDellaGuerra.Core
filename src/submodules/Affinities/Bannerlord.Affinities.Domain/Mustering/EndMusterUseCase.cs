using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Mustering.Port;
using Bannerlord.Affinities.Domain.Retaining;

namespace Bannerlord.Affinities.Domain.Mustering;

/// <summary>
/// What came of a muster at its end, or of one house sent home: the houses still called that saw
/// no battle at their lord's side, and his name for good lordship after they were heard. A summons
/// of the player still awaited when the muster ends lapses, with nothing held against him.
/// </summary>
public sealed record MusterEnding(MusterCall Call, IReadOnlyList<string> IdleClanIds, int GoodLordship, bool SummonsLapsed);

/// <summary>
/// Ends a muster when its fortnight is out or its cause is gone (the private war is over, the
/// lord's house is gone, or the player has sent every house home), and sends one house home when
/// the player gives it leave. Men the player called out who were free to ride to him and saw no
/// battle think the less of him: a point of good lordship for each house. A lord at private war is not judged so; his men stood
/// to arms for a quarrel that was not of his choosing.
/// </summary>
public sealed class EndMusterUseCase
{
    private readonly IMusterRoll _musterRoll;
    private readonly IMusterMemory _musterMemory;
    private readonly MusterOver _musterOver;
    private readonly Affinity _affinity;
    private readonly GoodLordship _goodLordship;
    private readonly MusterRules _musterRules;

    public EndMusterUseCase(
        IMusterRoll musterRoll,
        IMusterMemory musterMemory,
        MusterOver musterOver,
        Affinity affinity,
        GoodLordship goodLordship,
        MusterRules musterRules)
    {
        _musterRoll = musterRoll;
        _musterMemory = musterMemory;
        _musterOver = musterOver;
        _affinity = affinity;
        _goodLordship = goodLordship;
        _musterRules = musterRules;
    }

    /// <summary>Ends every muster whose time or cause is gone, and returns what came of each.</summary>
    public IReadOnlyList<MusterEnding> EndDue(float day) =>
        _musterRoll.All()
            .Where(musterCall => _musterOver.IsOver(musterCall, day))
            .Select(musterCall => End(musterCall.LordClanId, day)!)
            .ToList();

    /// <summary>Ends the lord's muster now, whatever its cause; null when he has none.</summary>
    public MusterEnding? End(string lordClanId, float day)
    {
        MusterCall? musterCall = _musterRoll.Find(lordClanId);

        if (musterCall is null)
        {
            return null;
        }

        _musterRoll.Remove(lordClanId);
        _musterMemory.NoteEnded(lordClanId, day);
        bool lapsed = musterCall.PlayerSummons == SummonsState.Awaited;

        return new MusterEnding(musterCall, Judge(musterCall, musterCall.CalledClanIds), _goodLordship.ScoreOf(lordClanId), lapsed);
    }

    /// <summary>Sends one called house home, and ends the muster when it was the last; null when the house was not called.</summary>
    public MusterEnding? SendHome(string lordClanId, string retainerClanId, float day)
    {
        MusterCall? musterCall = _musterRoll.Find(lordClanId);

        if (musterCall is null || !musterCall.Calls(retainerClanId))
        {
            return null;
        }

        MusterCall rest = musterCall.WithoutCalled(retainerClanId);
        IReadOnlyList<string> idle = Judge(musterCall, new[] { retainerClanId });

        if (rest.CalledClanIds.Count == 0)
        {
            _musterRoll.Remove(lordClanId);
            _musterMemory.NoteEnded(lordClanId, day);
        }
        else
        {
            _musterRoll.Save(rest);
        }

        return new MusterEnding(musterCall, idle, _goodLordship.ScoreOf(lordClanId), false);
    }

    private IReadOnlyList<string> Judge(MusterCall musterCall, IReadOnlyList<string> clanIds)
    {
        if (musterCall.Cause != MusterCause.PlayerCall)
        {
            return new List<string>();
        }

        // A house that has left his livery since is no longer his to disappoint, and one that was
        // never free to ride to him (held in an army, too far, at a siege) was not called out for nothing.
        List<string> idle = clanIds
            .Where(clanId => _affinity.LordOf(clanId) == musterCall.LordClanId
                             && musterCall.Rode(clanId)
                             && !musterCall.SawBattle(clanId))
            .ToList();

        if (idle.Count > 0)
        {
            _goodLordship.Shift(musterCall.LordClanId, -_musterRules.IdleGoodLordshipCost * idle.Count);
        }

        return idle;
    }
}

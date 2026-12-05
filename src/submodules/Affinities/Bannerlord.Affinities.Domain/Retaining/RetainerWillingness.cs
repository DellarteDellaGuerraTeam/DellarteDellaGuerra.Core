using System;
using Bannerlord.Affinities.Domain.Patronage;

namespace Bannerlord.Affinities.Domain.Retaining;

/// <summary>
/// Whether a house would take a lord's fee when asked. It must think well enough of him. No
/// house takes the fee of a lord whose name is so poor that his retainers leave him. A house
/// already retained only changes lords for one with a clearly better name, and never while its
/// present lord's word of a barony stands.
/// </summary>
public sealed class RetainerWillingness
{
    private readonly Affinity _affinity;
    private readonly GoodLordship _goodLordship;
    private readonly RetainingRules _retainingRules;
    private readonly PromiseBond _promiseBond;

    public RetainerWillingness(
        Affinity affinity, GoodLordship goodLordship, RetainingRules retainingRules, PromiseBond promiseBond)
    {
        _affinity = affinity;
        _goodLordship = goodLordship;
        _retainingRules = retainingRules;
        _promiseBond = promiseBond;
    }

    public bool WouldServe(string retainerClanId, string lordClanId, int relationWithLord)
    {
        if (relationWithLord < _retainingRules.WillingnessRelation)
        {
            return false;
        }

        if (_goodLordship.ScoreOf(lordClanId) < _retainingRules.LeaveBelowGoodLordship)
        {
            return false;
        }

        string? currentLordClanId = _affinity.LordOf(retainerClanId);

        if (currentLordClanId is null)
        {
            return true;
        }

        bool clearlyBetter = _goodLordship.ScoreOf(lordClanId)
                             >= _goodLordship.ScoreOf(currentLordClanId) + _retainingRules.PoachingMargin;

        return clearlyBetter && !_promiseBond.Holds(retainerClanId);
    }

    /// <summary>
    /// The name for good lordship at which the house would leave its present lord for this one,
    /// or null when no name of his would bring it over: it serves nobody or serves him already,
    /// thinks too ill of him, is held by its lord's word, or its lord's name is out of reach.
    /// </summary>
    public int? NameThatWinsOver(string retainerClanId, string lordClanId, int relationWithLord)
    {
        string? currentLordClanId = _affinity.LordOf(retainerClanId);

        if (currentLordClanId is null || currentLordClanId == lordClanId)
        {
            return null;
        }

        if (relationWithLord < _retainingRules.WillingnessRelation || _promiseBond.Holds(retainerClanId))
        {
            return null;
        }

        int name = Math.Max(
            _retainingRules.LeaveBelowGoodLordship,
            _goodLordship.ScoreOf(currentLordClanId) + _retainingRules.PoachingMargin);

        return name > _goodLordship.HighestScore ? null : name;
    }
}

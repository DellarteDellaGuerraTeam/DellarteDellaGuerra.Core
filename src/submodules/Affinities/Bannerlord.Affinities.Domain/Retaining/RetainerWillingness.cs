using Bannerlord.Affinities.Domain.Patronage;

namespace Bannerlord.Affinities.Domain.Retaining;

/// <summary>
/// Whether a house would take a lord's fee when asked. It must think well enough of him. A house
/// that serves nobody does not take the fee of a lord whose name is so poor that his retainers
/// leave him. A house already retained only changes lords for one with a clearly better name, and
/// never while its present lord's word of a barony stands.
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

        string? currentLordClanId = _affinity.LordOf(retainerClanId);

        if (currentLordClanId is null)
        {
            return _goodLordship.ScoreOf(lordClanId) >= _retainingRules.LeaveBelowGoodLordship;
        }

        bool clearlyBetter = _goodLordship.ScoreOf(lordClanId)
                             >= _goodLordship.ScoreOf(currentLordClanId) + _retainingRules.PoachingMargin;

        return clearlyBetter && !_promiseBond.Holds(retainerClanId);
    }
}

namespace Bannerlord.Affinities.Domain.Retaining;

/// <summary>
/// Whether a house would take a lord's fee when asked. It must think well enough of him, and a
/// house already retained only changes lords for one with a clearly better name.
/// </summary>
public sealed class RetainerWillingness
{
    private readonly Affinity _affinity;
    private readonly GoodLordship _goodLordship;
    private readonly RetainingRules _retainingRules;

    public RetainerWillingness(Affinity affinity, GoodLordship goodLordship, RetainingRules retainingRules)
    {
        _affinity = affinity;
        _goodLordship = goodLordship;
        _retainingRules = retainingRules;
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
            return true;
        }

        return _goodLordship.ScoreOf(lordClanId)
               >= _goodLordship.ScoreOf(currentLordClanId) + _retainingRules.PoachingMargin;
    }
}

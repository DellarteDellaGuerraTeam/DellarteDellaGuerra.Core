namespace Bannerlord.Affinities.Domain.Retaining;

/// <summary>A lord's name for good lordship as the world speaks of it, worst first.</summary>
public enum Repute
{
    /// <summary>Below the mark at which his retainers leave him.</summary>
    Ill,
    Poor,
    Middling,
    Good,
    Great
}

/// <summary>
/// Sorts a name for good lordship into the five bands the world speaks of. The lowest band starts
/// where retainers leave their lord, so "ill thought of" always means his men are going.
/// </summary>
public sealed class ReputeBands
{
    private readonly RetainingRules _retainingRules;

    public ReputeBands(RetainingRules retainingRules)
    {
        _retainingRules = retainingRules;
    }

    public int MiddlingFrom => 40;

    public int GoodFrom => 60;

    public int GreatFrom => 80;

    public Repute Of(int goodLordship) =>
        goodLordship < _retainingRules.LeaveBelowGoodLordship ? Repute.Ill :
        goodLordship < MiddlingFrom ? Repute.Poor :
        goodLordship < GoodFrom ? Repute.Middling :
        goodLordship < GreatFrom ? Repute.Good :
        Repute.Great;
}

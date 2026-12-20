using Bannerlord.Affinities.Domain.Retaining;

namespace Bannerlord.Affinities.Domain.Talk;

/// <summary>A lord's name for good lordship as people speak of it, worst first. Nobody speaks the number.</summary>
public enum LordshipName
{
    /// <summary>Below the mark at which his men leave him.</summary>
    Ill,
    Poor,
    Fair,
    Good,
    Excellent
}

/// <summary>
/// Sorts a name for good lordship into the five ways people speak of it. The lowest band is the
/// one in which retainers leave, so it moves with that rule; the others start at 40, 60 and 80.
/// </summary>
public sealed class NameBands
{
    private readonly RetainingRules _retainingRules;

    public NameBands(RetainingRules retainingRules)
    {
        _retainingRules = retainingRules;
    }

    public int PoorFrom => _retainingRules.LeaveBelowGoodLordship;

    public int FairFrom => 40;

    public int GoodFrom => 60;

    public int ExcellentFrom => 80;

    public LordshipName Of(int score) =>
        score < PoorFrom ? LordshipName.Ill :
        score < FairFrom ? LordshipName.Poor :
        score < GoodFrom ? LordshipName.Fair :
        score < ExcellentFrom ? LordshipName.Good :
        LordshipName.Excellent;
}

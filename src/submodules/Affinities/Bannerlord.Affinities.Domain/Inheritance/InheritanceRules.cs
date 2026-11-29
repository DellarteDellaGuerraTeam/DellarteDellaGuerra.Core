using Bannerlord.Affinities.Domain.Common;

namespace Bannerlord.Affinities.Domain.Inheritance;

/// <summary>The numbers of coming into an inheritance.</summary>
public record InheritanceRules(float AgeOfMajority = 18f, int ReliefYears = 1, int LiveryServiceDays = 20)
{
    /// <summary>
    /// Gentle blood is inherited; knighthood is not. A knight's heir starts as an esquire, and so
    /// does the heir of a baron whose house has lost its title.
    /// </summary>
    public Dignity HeirRankFor(Dignity deceasedRank) =>
        deceasedRank >= Dignity.Knight ? Dignity.Esquire : deceasedRank;
}

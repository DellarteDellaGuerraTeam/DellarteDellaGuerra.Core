using Bannerlord.Affinities.Domain.Common;

namespace Bannerlord.Affinities.Domain.Patronage;

/// <summary>What a patron's rewards cost in favour, and when he keeps his word.</summary>
public record PatronageRules(
    int FavourForIndenture = 20,
    int FavourForManor = 60,
    int FavourSpentOnManor = 40,
    int FavourForPromise = 50,
    int FavourSpentOnPromise = 30,
    int GoodLordshipToKeepPromise = 40)
{
    /// <summary>
    /// Whether the promise of a barony is still ahead of a man of this degree. It is made to a
    /// knight, and an esquire may ask and be told so. A baron or greater is past it.
    /// </summary>
    public bool PromiseIsAheadOf(Dignity rank) => rank == Dignity.Esquire || rank == Dignity.Knight;
}

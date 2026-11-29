namespace Bannerlord.Affinities.Domain.Patronage;

/// <summary>What a patron's rewards cost in favour, and when he keeps his word.</summary>
public record PatronageRules(
    int FavourForIndenture = 20,
    int FavourForManor = 60,
    int FavourSpentOnManor = 40,
    int FavourForPromise = 50,
    int FavourSpentOnPromise = 30,
    int GoodLordshipToKeepPromise = 40);

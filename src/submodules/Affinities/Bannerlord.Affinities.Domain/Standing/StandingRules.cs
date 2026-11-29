namespace Bannerlord.Affinities.Domain.Standing;

/// <summary>The numbers of the gentry ladder.</summary>
public record StandingRules(
    int RenownForArms = 150,
    int ArmsGrantCost = 5000,
    int FavourForDubbing = 40,
    int FavourSpentOnDubbing = 20,
    float DubbingBattleWindowDays = 30f,
    int DistraintAnnualIncome = 12000,
    int KnightingFee = 3000,
    int DistraintFine = 1500);

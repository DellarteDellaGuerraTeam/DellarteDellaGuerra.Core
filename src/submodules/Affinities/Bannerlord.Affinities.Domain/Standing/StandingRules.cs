namespace Bannerlord.Affinities.Domain.Standing;

/// <summary>
/// The numbers of the gentry ladder. Arms are priced well above what 150 renown costs to earn, so
/// that the purse is the slower road to the first rung. Soldiering shortens it: each day served
/// takes ArmsDiscountPerDayServed off ArmsGrantCost, never below ArmsGrantFloor. The king's
/// officers who distrain a man to knighthood come again DistraintSummonsIntervalDays after they
/// last called, until he is knighted or pays the fine.
/// </summary>
public record StandingRules(
    int RenownForArms = 150,
    int ArmsGrantCost = 50000,
    int FavourForDubbing = 40,
    int FavourSpentOnDubbing = 20,
    float DubbingBattleWindowDays = 30f,
    int DistraintAnnualIncome = 12000,
    int KnightingFee = 30000,
    int DistraintFine = 15000,
    int ArmsDiscountPerDayServed = 500,
    int ArmsGrantFloor = 5000,
    float DistraintSummonsIntervalDays = 7f);

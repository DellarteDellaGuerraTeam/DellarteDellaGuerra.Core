using Bannerlord.Affinities.Domain.Common;

namespace Bannerlord.Affinities.Domain.Service;

/// <summary>The numbers of soldiering and of the favour deeds earn.</summary>
public record ServiceRules(
    int CommonerDailyWage = 15,
    int GentlemanDailyWage = 30,
    int EsquireDailyWage = 50,
    int KnightDailyWage = 90,
    float DesertionAfterDays = 5f,
    int MinimumTermDays = 21,
    int DaysPerFavourReward = 7,
    int MaximumFavour = 100,
    float OfferingIntervalDays = 7f)
{
    public int DailyWageFor(Dignity rank) =>
        rank >= Dignity.Knight ? KnightDailyWage :
        rank == Dignity.Esquire ? EsquireDailyWage :
        rank == Dignity.Gentleman ? GentlemanDailyWage :
        CommonerDailyWage;
}

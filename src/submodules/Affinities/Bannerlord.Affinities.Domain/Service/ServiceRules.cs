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

    /// <summary>
    /// Whether one of this degree leads men of his own. Such a man takes no lord's wages: he is
    /// refused a place in a company, and a soldier who rises to it is let go.
    /// </summary>
    public bool LeadsOwnCompany(Dignity rank) => rank >= Dignity.Baron;

    /// <summary>
    /// Whether a soldier let go by his company stays in the realm he served in. A man released
    /// because he has risen to lead men of his own is that realm's man now, a baron holding of it;
    /// every other end of service lets go of the realm with the wages.
    /// </summary>
    public bool KeepsRealmOnRelease(EnlistmentDay day) => day == EnlistmentDay.LeadsOwnCompany;

    /// <summary>
    /// The whole days a soldier has been away from his lord: none while he is with him, whenever
    /// the day was last counted, and at least one once he has left him.
    /// </summary>
    public int DaysAway(bool withLord, float today, float lastAttendedDay) =>
        withLord ? 0 : System.Math.Max(1, (int)(today - lastAttendedDay));
}

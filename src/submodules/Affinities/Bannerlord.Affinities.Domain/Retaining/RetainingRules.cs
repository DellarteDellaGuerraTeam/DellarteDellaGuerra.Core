using Bannerlord.Affinities.Domain.Common;

namespace Bannerlord.Affinities.Domain.Retaining;

/// <summary>
/// The numbers of retaining and of good lordship. OfficeTakenBackCost is what a patron's name
/// loses when he takes back an office he gave: it is no less than the 3 points that rewarding a
/// retainer with an office earns, so giving and taking back never raises a name. FeesUnpaidCost
/// is what a lord's name loses in a week when he cannot show a week of his retainers' fees.
/// </summary>
public record RetainingRules(
    int GentlemanAnnualFee = 1000,
    int EsquireAnnualFee = 2000,
    int KnightAnnualFee = 3500,
    int BaronAnnualFee = 5000,
    int StartingGoodLordship = 50,
    int LeaveBelowGoodLordship = 25,
    int WillingnessRelation = 0,
    int PoachingMargin = 10,
    int HousesChangingLordsPerRound = 3,
    int OfficeRewardsCountedPerRound = 3,
    int OfficeTakenBackCost = 4,
    int FeesUnpaidCost = 3)
{
    /// <summary>The most houses a lord of the degree takes into his livery of his own accord.</summary>
    public int MostRetainersFor(Dignity lordRank) =>
        lordRank >= Dignity.King ? 24 :
        lordRank == Dignity.Duke ? 14 :
        lordRank == Dignity.Earl ? 9 :
        lordRank == Dignity.Baron ? 5 :
        lordRank == Dignity.Knight ? 2 :
        1;

    public int AnnualFeeFor(Dignity retainerRank) =>
        retainerRank >= Dignity.Baron ? BaronAnnualFee :
        retainerRank == Dignity.Knight ? KnightAnnualFee :
        retainerRank == Dignity.Esquire ? EsquireAnnualFee :
        GentlemanAnnualFee;
}

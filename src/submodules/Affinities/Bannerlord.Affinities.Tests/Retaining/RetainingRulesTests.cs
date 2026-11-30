using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Retaining;
using Xunit;

namespace Bannerlord.Affinities.Tests.RetainingTests;

public class RetainingRulesTests
{
    [Fact]
    public void Defaults_HoldTheDocumentedNumbers()
    {
        var rules = new RetainingRules();

        Assert.Equal((1000, 2000, 3500, 5000), (rules.GentlemanAnnualFee, rules.EsquireAnnualFee, rules.KnightAnnualFee, rules.BaronAnnualFee));
        Assert.Equal((50, 25, 0, 10), (rules.StartingGoodLordship, rules.LeaveBelowGoodLordship, rules.WillingnessRelation, rules.PoachingMargin));
    }

    [Fact]
    public void Defaults_HoldTheRoundLimits()
    {
        var rules = new RetainingRules();

        Assert.Equal((3, 3, 10), (rules.HousesChangingLordsPerRound, rules.OfficeRewardsCountedPerRound, rules.PoachingMargin));
    }

    [Fact]
    public void Defaults_HoldTheCostOfTakingAnOfficeBack()
    {
        var rules = new RetainingRules();

        Assert.Equal(4, rules.OfficeTakenBackCost);
    }

    [Fact]
    public void Defaults_HoldTheCostOfFeesUnpaid()
    {
        var rules = new RetainingRules();

        Assert.Equal(3, rules.FeesUnpaidCost);
    }

    [Theory]
    [InlineData(Dignity.King, 24)]
    [InlineData(Dignity.Duke, 14)]
    [InlineData(Dignity.Earl, 9)]
    [InlineData(Dignity.Baron, 5)]
    [InlineData(Dignity.Knight, 2)]
    [InlineData(Dignity.Esquire, 1)]
    [InlineData(Dignity.Gentleman, 1)]
    [InlineData(Dignity.Commoner, 1)]
    public void MostRetainersFor_ReturnsTheLimitOfTheDegree_ForEveryDegree(Dignity lordRank, int expected)
    {
        var rules = new RetainingRules();

        int most = rules.MostRetainersFor(lordRank);

        Assert.Equal(expected, most);
    }

    [Theory]
    [InlineData(Dignity.Commoner, 1000)]
    [InlineData(Dignity.Gentleman, 1000)]
    [InlineData(Dignity.Esquire, 2000)]
    [InlineData(Dignity.Knight, 3500)]
    [InlineData(Dignity.Baron, 5000)]
    [InlineData(Dignity.Earl, 5000)]
    [InlineData(Dignity.Duke, 5000)]
    [InlineData(Dignity.King, 5000)]
    public void AnnualFeeFor_ReturnsTheFeeOfTheRetainersDegree_ForEveryDegree(Dignity retainerRank, int expectedFee)
    {
        var rules = new RetainingRules();

        int fee = rules.AnnualFeeFor(retainerRank);

        Assert.Equal(expectedFee, fee);
    }

    [Fact]
    public void AnnualFeeFor_UsesTheConfiguredFees()
    {
        var rules = new RetainingRules(GentlemanAnnualFee: 1, EsquireAnnualFee: 2, KnightAnnualFee: 3, BaronAnnualFee: 4);

        Assert.Equal(new[] { 1, 2, 3, 4, 4 }, new[]
        {
            rules.AnnualFeeFor(Dignity.Gentleman),
            rules.AnnualFeeFor(Dignity.Esquire),
            rules.AnnualFeeFor(Dignity.Knight),
            rules.AnnualFeeFor(Dignity.Baron),
            rules.AnnualFeeFor(Dignity.King)
        });
    }
}

using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.RetainingTests;

public class RetainerWillingnessTests
{
    [Fact]
    public void WouldServe_ReturnsFalse_WhenTheRelationIsBelowTheThreshold()
    {
        var rig = new Rig();

        bool wouldServe = rig.RetainerWillingness.WouldServe("retainer", "lord", -1);

        Assert.False(wouldServe);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(80)]
    public void WouldServe_ReturnsTrue_WhenTheHouseIsFreeAndTheRelationReachesTheThreshold(int relation)
    {
        var rig = new Rig();

        bool wouldServe = rig.RetainerWillingness.WouldServe("retainer", "lord", relation);

        Assert.True(wouldServe);
    }

    [Fact]
    public void WouldServe_UsesTheConfiguredThreshold()
    {
        var rig = new Rig();
        var rules = new RetainingRules(WillingnessRelation: 10);
        var willingness = new RetainerWillingness(rig.Affinity, rig.GoodLordship, rules);

        Assert.False(willingness.WouldServe("retainer", "lord", 9));
        Assert.True(willingness.WouldServe("retainer", "lord", 10));
    }

    [Fact]
    public void WouldServe_ReturnsTrue_WhenTheNewLordIsTenAboveTheCurrentOne()
    {
        var rig = new Rig();
        new HouseBuilder(rig).Retain("retainer", "current");
        rig.GoodLordshipLedger.Set("current", 50);
        rig.GoodLordshipLedger.Set("new", 60);

        bool wouldServe = rig.RetainerWillingness.WouldServe("retainer", "new", 0);

        Assert.True(wouldServe);
    }

    [Fact]
    public void WouldServe_ReturnsFalse_WhenTheNewLordIsNineAboveTheCurrentOne()
    {
        var rig = new Rig();
        new HouseBuilder(rig).Retain("retainer", "current");
        rig.GoodLordshipLedger.Set("current", 50);
        rig.GoodLordshipLedger.Set("new", 59);

        bool wouldServe = rig.RetainerWillingness.WouldServe("retainer", "new", 0);

        Assert.False(wouldServe);
    }

    [Fact]
    public void WouldServe_ReturnsFalse_WhenTheNewLordIsNoBetterThanTheCurrentOne()
    {
        var rig = new Rig();
        new HouseBuilder(rig).Retain("retainer", "current");

        bool wouldServe = rig.RetainerWillingness.WouldServe("retainer", "new", 0);

        Assert.False(wouldServe);
    }

    [Fact]
    public void WouldServe_CountsAnUnjudgedLordAsFifty_WhenComparingLords()
    {
        var rig = new Rig();
        new HouseBuilder(rig).Retain("retainer", "current");
        rig.GoodLordshipLedger.Set("new", 65);

        bool wouldServe = rig.RetainerWillingness.WouldServe("retainer", "new", 0);

        Assert.True(wouldServe);
    }

    [Fact]
    public void WouldServe_UsesTheConfiguredMargin()
    {
        var rig = new Rig();
        new HouseBuilder(rig).Retain("retainer", "current");
        rig.GoodLordshipLedger.Set("new", 55);
        var rules = new RetainingRules(PoachingMargin: 5);
        var willingness = new RetainerWillingness(rig.Affinity, rig.GoodLordship, rules);

        bool wouldServe = willingness.WouldServe("retainer", "new", 0);

        Assert.True(wouldServe);
    }

    [Fact]
    public void WouldServe_ReturnsFalse_WhenTheRelationIsTooLowEvenForABetterLord()
    {
        var rig = new Rig();
        new HouseBuilder(rig).Retain("retainer", "current");
        rig.GoodLordshipLedger.Set("new", 100);

        bool wouldServe = rig.RetainerWillingness.WouldServe("retainer", "new", -5);

        Assert.False(wouldServe);
    }
}

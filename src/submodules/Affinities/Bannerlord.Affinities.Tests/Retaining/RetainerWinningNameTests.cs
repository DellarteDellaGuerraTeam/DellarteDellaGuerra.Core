using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Patronage;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.RetainingTests;

public class RetainerWinningNameTests
{
    [Theory]
    [InlineData(50, 60)]
    [InlineData(52, 62)]
    [InlineData(90, 100)]
    public void NameThatWinsOver_IsThePresentLordsNamePlusTen(int presentLordsName, int expected)
    {
        var rig = new Rig();
        new HouseBuilder(rig).Retain("retainer", "current");
        rig.GoodLordshipLedger.Set("current", presentLordsName);

        int? name = rig.RetainerWillingness.NameThatWinsOver("retainer", "new", 0);

        Assert.Equal(expected, name);
    }

    [Theory]
    [InlineData(52)]
    [InlineData(5)]
    public void NameThatWinsOver_IsTheLowestNameAtWhichTheHouseWouldServe(int presentLordsName)
    {
        var rig = new Rig();
        new HouseBuilder(rig).Retain("retainer", "current");
        rig.GoodLordshipLedger.Set("current", presentLordsName);
        int name = rig.RetainerWillingness.NameThatWinsOver("retainer", "new", 0)!.Value;

        rig.GoodLordshipLedger.Set("new", name - 1);
        bool wouldServeJustBelow = rig.RetainerWillingness.WouldServe("retainer", "new", 0);
        rig.GoodLordshipLedger.Set("new", name);
        bool wouldServeAtTheName = rig.RetainerWillingness.WouldServe("retainer", "new", 0);

        Assert.False(wouldServeJustBelow);
        Assert.True(wouldServeAtTheName);
    }

    [Fact]
    public void NameThatWinsOver_IsNoLessThanTheNameBelowWhichRetainersLeave()
    {
        var rig = new Rig();
        new HouseBuilder(rig).Retain("retainer", "current");
        rig.GoodLordshipLedger.Set("current", 5);

        int? name = rig.RetainerWillingness.NameThatWinsOver("retainer", "new", 0);

        Assert.Equal(25, name);
    }

    [Fact]
    public void NameThatWinsOver_IsNull_WhenTheHouseServesNobody()
    {
        var rig = new Rig();

        Assert.Null(rig.RetainerWillingness.NameThatWinsOver("retainer", "new", 0));
    }

    [Fact]
    public void NameThatWinsOver_IsNull_WhenTheHouseServesTheLordAlready()
    {
        var rig = new Rig();
        new HouseBuilder(rig).Retain("retainer", "lord");

        Assert.Null(rig.RetainerWillingness.NameThatWinsOver("retainer", "lord", 0));
    }

    [Fact]
    public void NameThatWinsOver_IsNull_WhenTheHouseThinksTooIllOfTheLord()
    {
        var rig = new Rig();
        new HouseBuilder(rig).Retain("retainer", "current");

        Assert.Null(rig.RetainerWillingness.NameThatWinsOver("retainer", "new", -1));
    }

    [Fact]
    public void NameThatWinsOver_IsNull_WhenThePresentLordsWordOfABaronyStands()
    {
        var rig = new Rig();
        var houses = new HouseBuilder(rig);
        houses.House("retainer", Dignity.Knight);
        houses.Retain("retainer", "current");
        rig.Promises.Save(
            new Promise("war-1:retainer-head", "current", "retainer-head", "retainer", "barony-1", "war-1", 5f));

        Assert.Null(rig.RetainerWillingness.NameThatWinsOver("retainer", "new", 0));
    }

    [Fact]
    public void NameThatWinsOver_IsNull_WhenThePresentLordsNameIsOutOfReach()
    {
        var rig = new Rig();
        new HouseBuilder(rig).Retain("retainer", "current");
        rig.GoodLordshipLedger.Set("current", 91);

        Assert.Null(rig.RetainerWillingness.NameThatWinsOver("retainer", "new", 0));
    }
}

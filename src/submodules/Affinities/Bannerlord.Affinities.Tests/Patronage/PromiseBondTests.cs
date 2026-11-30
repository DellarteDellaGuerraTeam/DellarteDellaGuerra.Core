using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Patronage;
using Bannerlord.Affinities.Tests.Fakes;
using Bannerlord.Affinities.Tests.RetainingTests;
using Xunit;

namespace Bannerlord.Affinities.Tests.PatronageTests;

public class PromiseBondTests
{
    private readonly Rig _rig = new();

    public PromiseBondTests()
    {
        var houses = new HouseBuilder(_rig);
        houses.House("knight", Dignity.Knight);
        houses.Retain("knight", "lord");
    }

    [Fact]
    public void Holds_IsTrue_WhenTheHeadHoldsAnOpenPromiseOfTheLordTheHouseServes()
    {
        ArrangePromise("lord", "knight-head", PromiseStatus.Open);

        bool holds = _rig.PromiseBond.Holds("knight");

        Assert.True(holds);
    }

    [Fact]
    public void Holds_IsFalse_WhenTheHouseHasBeenPromisedNothing()
    {
        bool holds = _rig.PromiseBond.Holds("knight");

        Assert.False(holds);
    }

    [Theory]
    [InlineData(PromiseStatus.Kept)]
    [InlineData(PromiseStatus.Broken)]
    [InlineData(PromiseStatus.Void)]
    public void Holds_IsFalse_WhenThePromiseIsSettled(PromiseStatus status)
    {
        ArrangePromise("lord", "knight-head", status);

        bool holds = _rig.PromiseBond.Holds("knight");

        Assert.False(holds);
    }

    [Fact]
    public void Holds_IsFalse_WhenThePromiseIsAnotherLords()
    {
        ArrangePromise("other-lord", "knight-head", PromiseStatus.Open);

        bool holds = _rig.PromiseBond.Holds("knight");

        Assert.False(holds);
    }

    [Fact]
    public void Holds_IsFalse_WhenTheHouseServesNobody()
    {
        ArrangePromise("lord", "knight-head", PromiseStatus.Open);
        _rig.Indentures.Remove("knight");

        bool holds = _rig.PromiseBond.Holds("knight");

        Assert.False(holds);
    }

    [Fact]
    public void Holds_IsFalse_WhenThePromiseIsHeldByAManWhoIsNotTheHead()
    {
        ArrangePromise("lord", "knight-brother", PromiseStatus.Open);

        bool holds = _rig.PromiseBond.Holds("knight");

        Assert.False(holds);
    }

    [Fact]
    public void Holds_IsFalse_WhenTheHouseHasNoHead()
    {
        ArrangePromise("lord", "knight-head", PromiseStatus.Open);
        _rig.World.HeadByClan.Remove("knight");

        bool holds = _rig.PromiseBond.Holds("knight");

        Assert.False(holds);
    }

    private void ArrangePromise(string patronClanId, string heroId, PromiseStatus status)
    {
        _rig.Promises.Save(new Promise("war-1:" + heroId, patronClanId, heroId, "knight", "barony-1", "war-1", 5f, status));
    }
}

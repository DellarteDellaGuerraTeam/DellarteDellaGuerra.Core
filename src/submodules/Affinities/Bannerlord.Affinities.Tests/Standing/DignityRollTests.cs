using Xunit;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Standing;
using Bannerlord.Affinities.Tests.Fakes;

namespace Bannerlord.Affinities.Tests.StandingTests;

public class DignityRollTests
{
    [Fact]
    public void Of_ReturnsKnight_WhenTheHouseHasNoHead()
    {
        var rig = new Rig();

        Dignity dignity = rig.DignityRoll.Of("house");

        Assert.Equal(Dignity.Knight, dignity);
    }

    [Fact]
    public void Of_ReturnsKnight_WhenTheHeadNeverClimbedTheLadderAndTheHouseHoldsNoTitle()
    {
        var rig = new Rig();
        rig.World.AddHouse("house", "head");

        Dignity dignity = rig.DignityRoll.Of("house");

        Assert.Equal(Dignity.Knight, dignity);
    }

    [Theory]
    [InlineData(Dignity.Commoner)]
    [InlineData(Dignity.Gentleman)]
    [InlineData(Dignity.Esquire)]
    [InlineData(Dignity.Knight)]
    public void Of_ReturnsTheHeadsRank_WhenTheHeadHasAPlaceOnTheLadderAndTheHouseHoldsNoTitle(Dignity rank)
    {
        var rig = new Rig();
        rig.World.AddHouse("house", "head");
        rig.StandingLadder.Place("head", rank, 1f);

        Dignity dignity = rig.DignityRoll.Of("house");

        Assert.Equal(rank, dignity);
    }

    [Fact]
    public void Of_ReturnsThePeerage_WhenTheHouseHoldsATitleAboveTheHeadsRank()
    {
        var rig = new Rig();
        rig.World.AddHouse("house", "head");
        rig.StandingLadder.Place("head", Dignity.Gentleman, 1f);
        rig.World.PeerageByClan["house"] = Dignity.Baron;

        Dignity dignity = rig.DignityRoll.Of("house");

        Assert.Equal(Dignity.Baron, dignity);
    }

    [Fact]
    public void Of_ReturnsTheLordBornKnightFloor_WhenTheHouseHoldsALowerPeerageThanThatFloor()
    {
        var rig = new Rig();
        rig.World.AddHouse("house", "head");
        rig.World.PeerageByClan["house"] = Dignity.Esquire;

        Dignity dignity = rig.DignityRoll.Of("house");

        Assert.Equal(Dignity.Knight, dignity);
    }

    [Fact]
    public void Of_ReturnsThePeerage_WhenTheHeadHasNoRecordAndTheHouseHoldsATitle()
    {
        var rig = new Rig();
        rig.World.AddHouse("house", "head");
        rig.World.PeerageByClan["house"] = Dignity.Earl;

        Dignity dignity = rig.DignityRoll.Of("house");

        Assert.Equal(Dignity.Earl, dignity);
    }

    [Fact]
    public void Of_ReturnsThePeerage_WhenTheHeadIsACommonerAndTheHouseHoldsATitle()
    {
        var rig = new Rig();
        rig.World.AddHouse("house", "head");
        rig.StandingLadder.Place("head", Dignity.Commoner, 1f);
        rig.World.PeerageByClan["house"] = Dignity.Baron;

        Dignity dignity = rig.DignityRoll.Of("house");

        Assert.Equal(Dignity.Baron, dignity);
    }

    [Fact]
    public void Of_ReturnsTheHeadsRank_WhenTheHeadStandsHigherThanThePeerage()
    {
        var rig = new Rig();
        rig.World.AddHouse("house", "head");
        rig.StandingLadder.Place("head", Dignity.Earl, 1f);
        rig.World.PeerageByClan["house"] = Dignity.Baron;

        Dignity dignity = rig.DignityRoll.Of("house");

        Assert.Equal(Dignity.Earl, dignity);
    }

    [Fact]
    public void Of_ReturnsThatRank_WhenTheHeadAndThePeerageAreEqual()
    {
        var rig = new Rig();
        rig.World.AddHouse("house", "head");
        rig.StandingLadder.Place("head", Dignity.Baron, 1f);
        rig.World.PeerageByClan["house"] = Dignity.Baron;

        Dignity dignity = rig.DignityRoll.Of("house");

        Assert.Equal(Dignity.Baron, dignity);
    }

    [Fact]
    public void Of_IgnoresStandingsOfOtherHeroes_WhenTheHeadIsAnotherHero()
    {
        var rig = new Rig();
        rig.World.AddHouse("house", "head");
        rig.StandingLadder.Place("cousin", Dignity.Esquire, 1f);
        rig.StandingLadder.Place("head", Dignity.Gentleman, 1f);

        Dignity dignity = rig.DignityRoll.Of("house");

        Assert.Equal(Dignity.Gentleman, dignity);
    }
}

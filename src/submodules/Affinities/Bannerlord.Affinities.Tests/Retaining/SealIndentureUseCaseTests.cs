using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.RetainingTests;

public class SealIndentureUseCaseTests
{
    [Fact]
    public void Execute_ReturnsSealedAndSavesTheIndenture_WhenALordRetainsALesserHouse()
    {
        var rig = new Rig();
        var houses = new HouseBuilder(rig);
        houses.House("retainer", Dignity.Gentleman);
        houses.House("lord", Dignity.Earl);

        var result = rig.SealIndenture.Execute("retainer", "lord", 12f);

        Assert.Equal(IndentureResult.Sealed, result);
        Assert.Equal(new Indenture("retainer", "lord", 1000, 12f), rig.Indentures.FindByRetainer("retainer"));
    }

    [Theory]
    [InlineData(Dignity.Gentleman, 1000)]
    [InlineData(Dignity.Esquire, 2000)]
    [InlineData(Dignity.Knight, 3500)]
    [InlineData(Dignity.Baron, 5000)]
    [InlineData(Dignity.Earl, 5000)]
    [InlineData(Dignity.Duke, 5000)]
    public void Execute_SetsTheAnnualFeeFromTheRetainersDegree_ForEachDegree(Dignity retainerDignity, int expectedFee)
    {
        var rig = new Rig();
        var houses = new HouseBuilder(rig);
        houses.House("retainer", retainerDignity);
        houses.House("lord", Dignity.King);

        rig.SealIndenture.Execute("retainer", "lord", 0f);

        Assert.Equal(expectedFee, rig.Indentures.FindByRetainer("retainer")!.AnnualFee);
    }

    [Fact]
    public void Execute_TreatsAHouseWithNoLadderRecordAsAKnightsHouse_WhenSettingTheFee()
    {
        var rig = new Rig();
        rig.World.PeerageByClan["lord"] = Dignity.Earl;

        var result = rig.SealIndenture.Execute("retainer", "lord", 0f);

        Assert.Equal(IndentureResult.Sealed, result);
        Assert.Equal(3500, rig.Indentures.FindByRetainer("retainer")!.AnnualFee);
    }

    [Fact]
    public void Execute_ReturnsSameHouse_WhenTheHouseWouldRetainItself()
    {
        var rig = new Rig();
        new HouseBuilder(rig).House("a", Dignity.Earl);

        var result = rig.SealIndenture.Execute("a", "a", 0f);

        Assert.Equal(IndentureResult.SameHouse, result);
        Assert.Empty(rig.Indentures.GetAll());
    }

    [Fact]
    public void Execute_ReturnsAlreadyRetained_WhenTheHouseServesAnotherLord()
    {
        var rig = new Rig();
        var houses = new HouseBuilder(rig);
        houses.House("retainer", Dignity.Gentleman);
        houses.House("old-lord", Dignity.Earl);
        houses.House("new-lord", Dignity.Duke);
        houses.Retain("retainer", "old-lord");

        var result = rig.SealIndenture.Execute("retainer", "new-lord", 0f);

        Assert.Equal(IndentureResult.AlreadyRetained, result);
        Assert.Equal("old-lord", rig.Affinity.LordOf("retainer"));
    }

    [Fact]
    public void Execute_ReturnsNotGentle_WhenTheRetainerIsACommoner()
    {
        var rig = new Rig();
        var houses = new HouseBuilder(rig);
        houses.House("retainer", Dignity.Commoner);
        houses.House("lord", Dignity.Earl);

        var result = rig.SealIndenture.Execute("retainer", "lord", 0f);

        Assert.Equal(IndentureResult.NotGentle, result);
        Assert.Empty(rig.Indentures.GetAll());
    }

    [Fact]
    public void Execute_ReturnsLordNotGreater_WhenTheLordIsOfLowerDegree()
    {
        var rig = new Rig();
        var houses = new HouseBuilder(rig);
        houses.House("retainer", Dignity.Baron);
        houses.House("lord", Dignity.Knight);

        var result = rig.SealIndenture.Execute("retainer", "lord", 0f);

        Assert.Equal(IndentureResult.LordNotGreater, result);
        Assert.Empty(rig.Indentures.GetAll());
    }

    [Fact]
    public void Execute_ReturnsLordNotGreater_WhenTheLordIsOfTheSameDegree()
    {
        var rig = new Rig();
        var houses = new HouseBuilder(rig);
        houses.House("retainer", Dignity.Knight);
        houses.House("lord", Dignity.Knight);

        var result = rig.SealIndenture.Execute("retainer", "lord", 0f);

        Assert.Equal(IndentureResult.LordNotGreater, result);
    }

    [Fact]
    public void Execute_ReturnsLordNotGreater_WhenTheLordServesTheRetainer()
    {
        var rig = new Rig();
        var houses = new HouseBuilder(rig);
        houses.House("a", Dignity.Earl);
        houses.House("b", Dignity.Knight);
        houses.Retain("b", "a");

        var result = rig.SealIndenture.Execute("a", "b", 0f);

        Assert.Equal(IndentureResult.LordNotGreater, result);
    }

    [Fact]
    public void Execute_ReturnsWouldLoop_WhenTheLordHasRisenAboveTheHouseHeRetains()
    {
        var rig = new Rig();
        ArrangeLordWhoHasRisenAboveHisLord(rig);

        var result = rig.SealIndenture.Execute("a", "b", 0f);

        Assert.Equal(IndentureResult.WouldLoop, result);
        Assert.Equal("a", rig.Affinity.LordOf("b"));
        Assert.Null(rig.Affinity.LordOf("a"));
    }

    [Fact]
    public void Execute_ReturnsWouldLoop_WhenTheLordServesTheRetainerThroughAChain()
    {
        var rig = new Rig();
        var houses = new HouseBuilder(rig);
        houses.House("a", Dignity.Earl);
        houses.House("b", Dignity.Baron);
        houses.House("c", Dignity.Duke);
        houses.Retain("b", "a");
        houses.Retain("c", "b");

        var result = rig.SealIndenture.Execute("a", "c", 0f);

        Assert.Equal(IndentureResult.WouldLoop, result);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Execute_ReturnsHostile_WhenTheHousesAreAtWarEitherWay(bool retainerDeclared)
    {
        var rig = new Rig();
        var houses = new HouseBuilder(rig);
        houses.House("retainer", Dignity.Gentleman);
        houses.House("lord", Dignity.Earl);

        if (retainerDeclared)
        {
            rig.World.SetAtWar("retainer", "lord");
        }
        else
        {
            rig.World.SetAtWar("lord", "retainer");
        }

        var result = rig.SealIndenture.Execute("retainer", "lord", 0f);

        Assert.Equal(IndentureResult.Hostile, result);
        Assert.Empty(rig.Indentures.GetAll());
    }

    [Fact]
    public void Execute_ReturnsSameHouse_WhenTheHouseIsAlsoAlreadyRetained()
    {
        var rig = new Rig();
        new HouseBuilder(rig).Retain("a", "x");

        var result = rig.SealIndenture.Execute("a", "a", 0f);

        Assert.Equal(IndentureResult.SameHouse, result);
    }

    [Fact]
    public void Execute_ReturnsAlreadyRetained_BeforeCheckingTheRetainerIsGentle()
    {
        var rig = new Rig();
        var houses = new HouseBuilder(rig);
        houses.House("retainer", Dignity.Commoner);
        houses.House("lord", Dignity.Earl);
        houses.Retain("retainer", "x");

        var result = rig.SealIndenture.Execute("retainer", "lord", 0f);

        Assert.Equal(IndentureResult.AlreadyRetained, result);
    }

    [Fact]
    public void Execute_ReturnsNotGentle_BeforeCheckingTheLordIsGreater()
    {
        var rig = new Rig();
        var houses = new HouseBuilder(rig);
        houses.House("retainer", Dignity.Commoner);
        houses.House("lord", Dignity.Commoner);

        var result = rig.SealIndenture.Execute("retainer", "lord", 0f);

        Assert.Equal(IndentureResult.NotGentle, result);
    }

    [Fact]
    public void Execute_ReturnsLordNotGreater_BeforeCheckingForALoop()
    {
        var rig = new Rig();
        var houses = new HouseBuilder(rig);
        houses.House("retainer", Dignity.Earl);
        houses.House("lord", Dignity.Knight);
        houses.Retain("lord", "retainer");

        var result = rig.SealIndenture.Execute("retainer", "lord", 0f);

        Assert.Equal(IndentureResult.LordNotGreater, result);
    }

    [Fact]
    public void Execute_ReturnsWouldLoop_BeforeCheckingForHostility()
    {
        var rig = new Rig();
        ArrangeLordWhoHasRisenAboveHisLord(rig);
        rig.World.SetAtWar("a", "b");

        var result = rig.SealIndenture.Execute("a", "b", 0f);

        Assert.Equal(IndentureResult.WouldLoop, result);
    }

    [Fact]
    public void Refusal_ReturnsNull_WhenTheIndentureCanBeSealed()
    {
        var rig = new Rig();
        var houses = new HouseBuilder(rig);
        houses.House("retainer", Dignity.Esquire);
        houses.House("lord", Dignity.Baron);

        var refusal = rig.SealIndenture.Refusal("retainer", "lord");

        Assert.Null(refusal);
    }

    [Fact]
    public void Refusal_ReturnsTheReasonWithoutSealing_WhenTheIndentureCannotBeSealed()
    {
        var rig = new Rig();
        var houses = new HouseBuilder(rig);
        houses.House("retainer", Dignity.Gentleman);
        houses.House("lord", Dignity.Earl);
        rig.World.SetAtWar("retainer", "lord");

        var refusal = rig.SealIndenture.Refusal("retainer", "lord");

        Assert.Equal(IndentureResult.Hostile, refusal);
        Assert.Empty(rig.Indentures.GetAll());
    }

    [Fact]
    public void Refusal_DoesNotSeal_WhenTheIndentureCouldBeSealed()
    {
        var rig = new Rig();
        var houses = new HouseBuilder(rig);
        houses.House("retainer", Dignity.Gentleman);
        houses.House("lord", Dignity.Earl);

        rig.SealIndenture.Refusal("retainer", "lord");

        Assert.Empty(rig.Indentures.GetAll());
    }

    [Fact]
    public void Unfitness_ReturnsNull_WhenTheLordCouldRetainTheHouse()
    {
        var rig = new Rig();
        var houses = new HouseBuilder(rig);
        houses.House("retainer", Dignity.Esquire);
        houses.House("lord", Dignity.Baron);

        var unfitness = rig.SealIndenture.Unfitness("retainer", "lord");

        Assert.Null(unfitness);
    }

    [Fact]
    public void Unfitness_ReturnsNull_WhenTheHouseAlreadyServesAnotherLord()
    {
        var rig = new Rig();
        var houses = new HouseBuilder(rig);
        houses.House("retainer", Dignity.Gentleman);
        houses.House("old-lord", Dignity.Earl);
        houses.House("new-lord", Dignity.Duke);
        houses.Retain("retainer", "old-lord");

        var unfitness = rig.SealIndenture.Unfitness("retainer", "new-lord");

        Assert.Null(unfitness);
        Assert.Equal(IndentureResult.AlreadyRetained, rig.SealIndenture.Refusal("retainer", "new-lord"));
    }

    [Fact]
    public void Unfitness_ReturnsSameHouse_WhenTheHouseWouldRetainItself()
    {
        var rig = new Rig();
        new HouseBuilder(rig).House("a", Dignity.Earl);

        Assert.Equal(IndentureResult.SameHouse, rig.SealIndenture.Unfitness("a", "a"));
    }

    [Fact]
    public void Unfitness_ReturnsNotGentle_WhenTheRetainerIsACommoner()
    {
        var rig = new Rig();
        var houses = new HouseBuilder(rig);
        houses.House("retainer", Dignity.Commoner);
        houses.House("lord", Dignity.Earl);

        Assert.Equal(IndentureResult.NotGentle, rig.SealIndenture.Unfitness("retainer", "lord"));
    }

    [Fact]
    public void Unfitness_ReturnsLordNotGreater_WhenTheLordIsOfTheSameDegree()
    {
        var rig = new Rig();
        var houses = new HouseBuilder(rig);
        houses.House("retainer", Dignity.Knight);
        houses.House("lord", Dignity.Knight);

        Assert.Equal(IndentureResult.LordNotGreater, rig.SealIndenture.Unfitness("retainer", "lord"));
    }

    [Fact]
    public void Unfitness_ReturnsWouldLoop_WhenTheLordHasRisenAboveTheHouseHeRetains()
    {
        var rig = new Rig();
        ArrangeLordWhoHasRisenAboveHisLord(rig);

        Assert.Equal(IndentureResult.WouldLoop, rig.SealIndenture.Unfitness("a", "b"));
    }

    [Fact]
    public void Unfitness_ReturnsHostile_WhenTheHousesAreAtWar()
    {
        var rig = new Rig();
        var houses = new HouseBuilder(rig);
        houses.House("retainer", Dignity.Gentleman);
        houses.House("lord", Dignity.Earl);
        rig.World.SetAtWar("lord", "retainer");

        Assert.Equal(IndentureResult.Hostile, rig.SealIndenture.Unfitness("retainer", "lord"));
    }

    [Fact]
    public void Unfitness_DoesNotSeal_WhenTheLordCouldRetainTheHouse()
    {
        var rig = new Rig();
        var houses = new HouseBuilder(rig);
        houses.House("retainer", Dignity.Gentleman);
        houses.House("lord", Dignity.Earl);

        rig.SealIndenture.Unfitness("retainer", "lord");

        Assert.Empty(rig.Indentures.GetAll());
    }

    [Fact]
    public void AnnualFeeOf_IsTheFeeOfTheHousesDegree_BeforeAnythingIsSealed()
    {
        var rig = new Rig();
        new HouseBuilder(rig).House("retainer", Dignity.Esquire);

        int fee = rig.SealIndenture.AnnualFeeOf("retainer");

        Assert.Equal(2000, fee);
        Assert.Empty(rig.Indentures.GetAll());
    }

    private static void ArrangeLordWhoHasRisenAboveHisLord(Rig rig)
    {
        var houses = new HouseBuilder(rig);
        houses.House("a", Dignity.Knight);
        houses.House("b", Dignity.Earl);
        houses.Retain("b", "a");
    }
}

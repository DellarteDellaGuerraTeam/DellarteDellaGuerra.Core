using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Tests.EstatesTests;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.RetainingTests;

public class RetinueTests
{
    private static void HoldManors(Rig rig, string clanId, int count)
    {
        for (int index = 0; index < count; index++)
        {
            rig.Manors.Save(ManorScene.Lesser(clanId + "-m" + index, clanId, 1200));
        }
    }

    private static void Retain(Rig rig, HouseBuilder houses, string lordClanId, int count)
    {
        for (int index = 0; index < count; index++)
        {
            string retainerId = lordClanId + "-r" + index;
            houses.House(retainerId, Dignity.Gentleman);
            houses.Retain(retainerId, lordClanId);
        }
    }

    [Theory]
    [InlineData(Dignity.Commoner, 0)]
    [InlineData(Dignity.Gentleman, 5)]
    [InlineData(Dignity.Esquire, 10)]
    [InlineData(Dignity.Knight, 20)]
    [InlineData(Dignity.Baron, 30)]
    [InlineData(Dignity.Earl, 30)]
    [InlineData(Dignity.Duke, 30)]
    [InlineData(Dignity.King, 30)]
    public void MenForDegree_ReturnsTheMenOfTheDegree_ForEveryDegree(Dignity degree, int expected)
    {
        var rig = new Rig();

        int men = rig.Retinue.MenForDegree(degree);

        Assert.Equal(expected, men);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 2)]
    [InlineData(5, 10)]
    [InlineData(9, 18)]
    [InlineData(10, 20)]
    [InlineData(11, 20)]
    [InlineData(25, 20)]
    public void MenFromManors_IsTwoPerManorCappedAtTwenty_ForTheManorsHeld(int manors, int expected)
    {
        var rig = new Rig();
        HoldManors(rig, "house", manors);

        int men = rig.Retinue.MenFromManors("house");

        Assert.Equal(expected, men);
    }

    [Fact]
    public void MenFromManors_CountsOnlyTheManorsTheHouseHolds_WhenOthersHoldSome()
    {
        var rig = new Rig();
        HoldManors(rig, "house", 3);
        HoldManors(rig, "rival", 8);

        int men = rig.Retinue.MenFromManors("house");

        Assert.Equal(6, men);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 5)]
    [InlineData(3, 15)]
    [InlineData(5, 25)]
    [InlineData(6, 30)]
    [InlineData(7, 30)]
    [InlineData(10, 30)]
    public void MenFromRetainers_IsFivePerRetainedHouseCappedAtThirty_ForTheHousesRetained(int retainers, int expected)
    {
        var rig = new Rig();
        var houses = new HouseBuilder(rig);
        houses.House("lord", Dignity.Knight);
        Retain(rig, houses, "lord", retainers);

        int men = rig.Retinue.MenFromRetainers("lord");

        Assert.Equal(expected, men);
    }

    [Fact]
    public void MenFromRetainers_CountsOnlyDirectRetainers_WhenARetainerHasRetainersOfHisOwn()
    {
        var rig = new Rig();
        var houses = new HouseBuilder(rig);
        houses.House("lord", Dignity.Knight);
        houses.House("middle", Dignity.Knight);
        houses.House("low", Dignity.Gentleman);
        houses.Retain("middle", "lord");
        houses.Retain("low", "middle");

        int men = rig.Retinue.MenFromRetainers("lord");

        Assert.Equal(5, men);
    }

    [Fact]
    public void MenOf_SumsTheThreeSources_ForAHouseWithAllOfThem()
    {
        var rig = new Rig();
        var houses = new HouseBuilder(rig);
        houses.House("lord", Dignity.Esquire);
        HoldManors(rig, "lord", 4);
        Retain(rig, houses, "lord", 2);

        int men = rig.Retinue.MenOf("lord");

        Assert.Equal(10 + 8 + 10, men);
    }

    [Fact]
    public void MenOf_ReachesTheMostAHouseCanKeep_WhenEverySourceIsAtItsCap()
    {
        var rig = new Rig();
        var houses = new HouseBuilder(rig);
        houses.House("lord", Dignity.Duke);
        HoldManors(rig, "lord", 15);
        Retain(rig, houses, "lord", 9);

        int men = rig.Retinue.MenOf("lord");

        Assert.Equal(30 + 20 + 30, men);
    }

    [Fact]
    public void MenOf_UsesTheDegreeFromTheDignityRoll_WhenTheHeadHasClimbedTheLadder()
    {
        var rig = new Rig();
        var houses = new HouseBuilder(rig);
        houses.House("lord", Dignity.Gentleman);

        int men = rig.Retinue.MenOf("lord");

        Assert.Equal(5, men);
    }

    [Fact]
    public void MenOf_UsesThePeerage_WhenTheHouseHoldsATitle()
    {
        var rig = new Rig();
        var houses = new HouseBuilder(rig);
        houses.House("lord", Dignity.Earl);

        int men = rig.Retinue.MenOf("lord");

        Assert.Equal(30, men);
    }

    [Fact]
    public void MenOf_TreatsAHouseNobodyPlacedAsKnights_WhenItsHeadNeverClimbedTheLadder()
    {
        var rig = new Rig();
        rig.World.AddHouse("lord", "lord-head");

        int men = rig.Retinue.MenOf("lord");

        Assert.Equal(20, men);
    }

    [Fact]
    public void MenOf_IsZero_ForACommonerHouseWithNoManorsAndNoRetainers()
    {
        var rig = new Rig();
        var houses = new HouseBuilder(rig);
        houses.House("lord", Dignity.Commoner);

        int men = rig.Retinue.MenOf("lord");

        Assert.Equal(0, men);
    }

    [Fact]
    public void MenOf_IgnoresTheHousesThatRetainTheLord_WhenHeIsHimselfARetainer()
    {
        var rig = new Rig();
        var houses = new HouseBuilder(rig);
        houses.House("king", Dignity.King);
        houses.House("lord", Dignity.Commoner);
        houses.Retain("lord", "king");

        int men = rig.Retinue.MenOf("lord");

        Assert.Equal(0, men);
    }

    [Fact]
    public void MenForDegreeOf_FollowsTheDignityRoll_WhenThePeerageIsAboveTheHeadsLadderRank()
    {
        var rig = new Rig();
        var houses = new HouseBuilder(rig);
        string head = houses.House("lord", Dignity.Earl);
        rig.StandingLadder.Place(head, Dignity.Esquire, 0f);

        int men = rig.Retinue.MenForDegreeOf("lord");

        Assert.Equal(rig.Retinue.MenForDegree(Dignity.Earl), men);
        Assert.NotEqual(rig.Retinue.MenForDegree(Dignity.Esquire), men);
    }

    [Fact]
    public void MenOf_IsTheSumOfDegreeManorsAndRetainers_WhenThePeerageIsAboveTheHeadsLadderRank()
    {
        var rig = new Rig();
        var houses = new HouseBuilder(rig);
        string head = houses.House("lord", Dignity.Earl);
        rig.StandingLadder.Place(head, Dignity.Esquire, 0f);
        HoldManors(rig, "lord", 4);
        Retain(rig, houses, "lord", 2);

        int men = rig.Retinue.MenOf("lord");

        Assert.Equal(
            rig.Retinue.MenForDegreeOf("lord") + rig.Retinue.MenFromManors("lord") + rig.Retinue.MenFromRetainers("lord"),
            men);
        Assert.Equal(30 + 8 + 10, men);
    }
}

using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.RetainingTests;

public class FeesDueTests
{
    private readonly Rig _rig = new();

    public FeesDueTests()
    {
        new HouseBuilder(_rig).House("lord", Dignity.Earl);
    }

    [Theory]
    [InlineData(1000, 250)]
    [InlineData(2000, 500)]
    [InlineData(3500, 875)]
    [InlineData(5000, 1250)]
    public void ForASeason_IsTwentyOneDaysOfAYearOfEightyFour(int annualFee, int expected)
    {
        int season = _rig.FeesDue.ForASeason(annualFee);

        Assert.Equal(expected, season);
    }

    [Fact]
    public void ForAWeek_IsSevenDaysOfAllTheFeesTheLordOwes()
    {
        var houses = new HouseBuilder(_rig);
        houses.Retain("knight", "lord", 3500);
        houses.Retain("gentleman", "lord", 1000);
        houses.Retain("stranger", "other-lord", 5000);

        int week = _rig.FeesDue.ForAWeek("lord");

        Assert.Equal(375, week);
    }

    [Fact]
    public void ForAWeek_IsNothing_WhenTheLordRetainsNobody()
    {
        int week = _rig.FeesDue.ForAWeek("lord");

        Assert.Equal(0, week);
    }

    [Theory]
    [InlineData(875, true)]
    [InlineData(874, false)]
    public void CanShow_AsksTheHeadOfTheHouseForAtLeastTheSum(int gold, bool expected)
    {
        _rig.World.Gold["lord-head"] = gold;

        bool canShow = _rig.FeesDue.CanShow("lord", 875);

        Assert.Equal(expected, canShow);
    }

    [Fact]
    public void CanShow_IsFalse_WhenTheHouseHasNoHead()
    {
        bool canShow = _rig.FeesDue.CanShow("headless", 0);

        Assert.False(canShow);
    }
}

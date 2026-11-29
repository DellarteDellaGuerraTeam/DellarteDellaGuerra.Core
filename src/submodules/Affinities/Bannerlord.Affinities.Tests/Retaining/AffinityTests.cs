using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.RetainingTests;

public class AffinityTests
{
    [Fact]
    public void LordOf_ReturnsTheLord_WhenTheHouseIsRetained()
    {
        var rig = new Rig();
        new HouseBuilder(rig).Retain("retainer", "lord");

        string? lordClanId = rig.Affinity.LordOf("retainer");

        Assert.Equal("lord", lordClanId);
    }

    [Fact]
    public void LordOf_ReturnsNull_WhenTheHouseServesNobody()
    {
        var rig = new Rig();

        string? lordClanId = rig.Affinity.LordOf("retainer");

        Assert.Null(lordClanId);
    }

    [Fact]
    public void RetainersOf_ListsOnlyTheHousesRetainedDirectly()
    {
        var rig = new Rig();
        var houses = new HouseBuilder(rig);
        houses.Retain("b", "a");
        houses.Retain("c", "a");
        houses.Retain("d", "b");

        var retainers = rig.Affinity.RetainersOf("a");

        Assert.Equal(new[] { "b", "c" }, retainers.OrderBy(id => id));
    }

    [Fact]
    public void RetainersOf_IsEmpty_WhenTheLordRetainsNobody()
    {
        var rig = new Rig();

        var retainers = rig.Affinity.RetainersOf("a");

        Assert.Empty(retainers);
    }

    [Fact]
    public void FollowingOf_IncludesRetainersOfRetainers_OverSeveralLevels()
    {
        var rig = new Rig();
        var houses = new HouseBuilder(rig);
        houses.Retain("b", "a");
        houses.Retain("c", "a");
        houses.Retain("d", "b");
        houses.Retain("e", "d");
        houses.Retain("x", "other");

        var following = rig.Affinity.FollowingOf("a");

        Assert.Equal(new[] { "b", "c", "d", "e" }, following);
    }

    [Fact]
    public void FollowingOf_IsEmpty_WhenTheLordRetainsNobody()
    {
        var rig = new Rig();

        var following = rig.Affinity.FollowingOf("a");

        Assert.Empty(following);
    }

    [Fact]
    public void FollowingOf_ExcludesTheLordAndStops_WhenTheDataHoldsACycle()
    {
        var rig = new Rig();
        var houses = new HouseBuilder(rig);
        houses.Retain("b", "a");
        houses.Retain("c", "b");
        houses.Retain("a", "c");

        var following = rig.Affinity.FollowingOf("a");

        Assert.Equal(new[] { "b", "c" }, following);
    }

    [Fact]
    public void FollowingOf_ListsAHouseOnce_WhenTwoPathsReachIt()
    {
        var rig = new Rig();
        var houses = new HouseBuilder(rig);
        houses.Retain("b", "a");
        houses.Retain("c", "a");
        houses.Retain("d", "b");

        var following = rig.Affinity.FollowingOf("a");

        Assert.Single(following, "d");
    }

    [Fact]
    public void Follows_ReturnsTrue_WhenTheHouseIsRetainedDirectly()
    {
        var rig = new Rig();
        new HouseBuilder(rig).Retain("b", "a");

        bool follows = rig.Affinity.Follows("b", "a");

        Assert.True(follows);
    }

    [Fact]
    public void Follows_ReturnsTrue_WhenTheHouseIsRetainedThroughAnotherLord()
    {
        var rig = new Rig();
        var houses = new HouseBuilder(rig);
        houses.Retain("c", "b");
        houses.Retain("b", "a");

        bool follows = rig.Affinity.Follows("c", "a");

        Assert.True(follows);
    }

    [Fact]
    public void Follows_ReturnsFalse_WhenTheLordIsTheRetainerOfTheHouse()
    {
        var rig = new Rig();
        new HouseBuilder(rig).Retain("b", "a");

        bool follows = rig.Affinity.Follows("a", "b");

        Assert.False(follows);
    }

    [Fact]
    public void Follows_ReturnsFalse_WhenTheHousesAreUnrelated()
    {
        var rig = new Rig();
        var houses = new HouseBuilder(rig);
        houses.Retain("b", "a");
        houses.Retain("y", "x");

        bool follows = rig.Affinity.Follows("b", "x");

        Assert.False(follows);
    }

    [Fact]
    public void Follows_ReturnsFalse_WhenTheHouseServesNobody()
    {
        var rig = new Rig();

        bool follows = rig.Affinity.Follows("a", "b");

        Assert.False(follows);
    }

    [Fact]
    public void Follows_ReturnsFalseAndStops_WhenTheDataHoldsACycleNotReachingTheLord()
    {
        var rig = new Rig();
        var houses = new HouseBuilder(rig);
        houses.Retain("x", "b");
        houses.Retain("b", "c");
        houses.Retain("c", "b");

        bool follows = rig.Affinity.Follows("x", "z");

        Assert.False(follows);
    }
}

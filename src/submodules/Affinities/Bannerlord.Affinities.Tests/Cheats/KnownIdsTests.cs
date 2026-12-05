using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Cheats;
using Bannerlord.Affinities.Tests.Fakes;
using Bannerlord.Affinities.Tests.JurisdictionTests;
using Xunit;

namespace Bannerlord.Affinities.Tests.CheatsTests;

public class KnownIdsTests
{
    private readonly Rig _rig = new();
    private readonly KnownIds _knownIds;

    public KnownIdsTests()
    {
        _rig.World.AddHouse("clan_percy", "percy");
        ShireFixtures.Govern(_rig, ShireFixtures.Ecclesiastical("durham", "york", "see_durham", "the Bishop of Durham"));
        _knownIds = new KnownIds(new CampaignLookup(), _rig.World, _rig.ShireMap);
    }

    [Fact]
    public void IsHouse_IsTrue_ForAClanWithAHead()
    {
        Assert.True(_knownIds.IsHouse("clan_percy"));
    }

    [Theory]
    [InlineData("player")]
    [InlineData("see_durham")]
    [InlineData("")]
    public void IsHouse_IsFalse_ForAnIdThatNamesNoClan(string id)
    {
        Assert.False(_knownIds.IsHouse(id));
    }

    [Theory]
    [InlineData("clan_percy")]
    [InlineData("see_durham")]
    public void IsHouseOrSee_IsTrue_ForAHouseAndForTheSeeOfAShire(string id)
    {
        Assert.True(_knownIds.IsHouseOrSee(id));
    }

    [Theory]
    [InlineData("player")]
    [InlineData("durham")]
    [InlineData("see_york")]
    public void IsHouseOrSee_IsFalse_ForAnIdThatNamesNeither(string id)
    {
        Assert.False(_knownIds.IsHouseOrSee(id));
    }

    [Fact]
    public void NoHouse_SaysThatTheIdNamesNoHouse()
    {
        Assert.Equal("No house called 'player'.", _knownIds.NoHouse("player"));
    }

    [Fact]
    public void NoHouseOrSee_SaysThatTheIdNamesNeitherAHouseNorASee()
    {
        Assert.Equal("No house or see called 'player'.", _knownIds.NoHouseOrSee("player"));
    }
}

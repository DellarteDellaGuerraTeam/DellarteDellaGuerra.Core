using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Cheats;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.CheatsTests;

public class HouseConsoleTests
{
    private readonly Rig _rig = new();
    private readonly HouseConsole _houseConsole;

    public HouseConsoleTests()
    {
        _rig.World.AddHouse("lesser", "lesser-head");
        _rig.World.AddHouse("greater", "greater-head");
        _rig.StandingLadder.Place("lesser-head", Dignity.Esquire, 0f);
        _houseConsole = new HouseConsole(
            new CampaignLookup(), _rig.World, _rig.World, _rig.VictoryRoll, _rig.Affinity, _rig.StandingLadder,
            _rig.DignityRoll);
    }

    [Theory]
    [InlineData("99")]
    [InlineData("-1")]
    [InlineData("Duke of Nowhere")]
    public void SetHouseRank_AnswersWithItsUsageAndPlacesNobody_WhenTheRankIsNoDegree(string rank)
    {
        string answer = _houseConsole.SetHouseRank(new List<string> { "greater", rank });

        Assert.StartsWith("Usage: affinities.set_house_rank", answer);
        Assert.Null(_rig.Standings.Find("greater-head"));
    }

    [Theory]
    [InlineData("99")]
    [InlineData("-1")]
    [InlineData("Duke of Nowhere")]
    public void Houses_AnswersWithItsUsage_WhenTheRankIsNoDegree(string rank)
    {
        string answer = _houseConsole.Houses(new List<string> { rank });

        Assert.StartsWith("Usage: affinities.houses", answer);
    }

    [Theory]
    [InlineData("Esquire")]
    [InlineData("esquire")]
    public void Houses_ListsTheHousesOfTheDegree_WhenTheRankIsNamed(string rank)
    {
        string answer = _houseConsole.Houses(new List<string> { rank });

        Assert.Equal("1 of 2 houses are Esquire's houses:\nlesser | lord -", answer);
    }
}

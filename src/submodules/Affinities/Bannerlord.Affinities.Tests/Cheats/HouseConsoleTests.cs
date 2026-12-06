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
        var campaignLookup = new CampaignLookup();
        _houseConsole = new HouseConsole(
            campaignLookup, _rig.World, _rig.World, _rig.VictoryRoll, _rig.World, _rig.Affinity, _rig.StandingLadder,
            _rig.DignityRoll, new KnownIds(campaignLookup, _rig.World, _rig.ShireMap));
    }

    [Theory]
    [InlineData("99")]
    [InlineData("3")]
    [InlineData("-1")]
    [InlineData("Duke of Nowhere")]
    public void SetHouseRank_AnswersWithItsUsageAndPlacesNobody_WhenTheRankIsNoDegree(string rank)
    {
        string answer = _houseConsole.SetHouseRank(new List<string> { "greater", rank });

        Assert.StartsWith("Usage: affinities.set_house_rank", answer);
        Assert.Null(_rig.Standings.Find("greater-head"));
    }

    [Fact]
    public void SetHouseRank_SaysTheIdNamesNoHouseAndPlacesNobody_WhenThereIsNoSuchHouse()
    {
        string answer = _houseConsole.SetHouseRank(new List<string> { "player", "Knight" });

        Assert.Equal("No house called 'player'.", answer);
        Assert.Equal("lesser-head", Assert.Single(_rig.Standings.GetAll()).HeroId);
    }

    [Fact]
    public void HouseVictory_SaysTheIdNamesNoHouseAndWritesNoVictory_WhenThereIsNoSuchHouse()
    {
        string answer = _houseConsole.HouseVictory(new List<string> { "player" });

        Assert.Equal("No house called 'player'.", answer);
        Assert.Null(_rig.VictoryRoll.Find("player"));
    }

    [Fact]
    public void HouseVictory_AnswersWithItsUsageAlone_WhenTheHouseWearsNoLivery()
    {
        string answer = _houseConsole.HouseVictory(new List<string> { "lesser" });

        Assert.StartsWith("Usage: affinities.house_victory", answer);
    }

    [Theory]
    [InlineData(Dignity.Baron)]
    [InlineData(Dignity.Earl)]
    public void LapseNote_SaysTheRankLapsesWithoutATitle_WhenTheHouseHoldsNone(Dignity rank)
    {
        string note = _houseConsole.LapseNote(rank, "greater");

        Assert.Equal(
            " Without a title the rank lapses to Knight at the next daily tick: within 24 hours, not at midnight.", note);
    }

    [Theory]
    [InlineData(Dignity.Baron)]
    [InlineData(Dignity.Earl)]
    public void LapseNote_SaysNothingOfALapse_WhenTheHouseHoldsATitle(Dignity rank)
    {
        _rig.World.PeerageByClan["greater"] = Dignity.Baron;

        Assert.Equal("", _houseConsole.LapseNote(rank, "greater"));
    }

    [Fact]
    public void LapseNote_SaysNothingOfALapse_BelowABaronsRung()
    {
        Assert.Equal("", _houseConsole.LapseNote(Dignity.Knight, "greater"));
    }

    [Fact]
    public void SetHouseRank_SaysInItsUsage_ThatABaronsRankLapsesWithoutATitle()
    {
        string answer = _houseConsole.SetHouseRank(new List<string>());

        Assert.Contains(
            "Baron or above lapses to Knight at the next daily tick, within 24 hours, unless the house holds a title",
            answer);
    }

    [Theory]
    [InlineData("99")]
    [InlineData("4")]
    [InlineData("-1")]
    [InlineData("Duke of Nowhere")]
    public void SetRank_AnswersWithItsUsage_WhenTheRankIsNoDegreeByName(string rank)
    {
        string answer = _houseConsole.SetRank(new List<string> { rank });

        Assert.Equal("Usage: affinities.set_rank <Commoner|Gentleman|Esquire|Knight|Baron>", answer);
    }

    [Theory]
    [InlineData("Earl")]
    [InlineData("Duke")]
    [InlineData("King")]
    public void SetRank_AnswersWithItsUsage_WhenTheDegreeIsAboveBaron(string rank)
    {
        string answer = _houseConsole.SetRank(new List<string> { rank });

        Assert.StartsWith("Usage: affinities.set_rank", answer);
    }

    [Fact]
    public void SetRank_AnswersWithItsUsage_WhenNoRankIsGiven()
    {
        string answer = _houseConsole.SetRank(new List<string>());

        Assert.StartsWith("Usage: affinities.set_rank", answer);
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

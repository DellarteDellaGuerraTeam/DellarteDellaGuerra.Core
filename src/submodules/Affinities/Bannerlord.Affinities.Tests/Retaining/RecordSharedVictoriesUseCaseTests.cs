using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.RetainingTests;

public class RecordSharedVictoriesUseCaseTests
{
    private static readonly string[] Beaten = { "enemy" };
    private static readonly string[] NoHouse = { };

    private readonly Rig _rig = new();

    public RecordSharedVictoriesUseCaseTests()
    {
        new HouseBuilder(_rig).Retain("retainer", "lord");
    }

    [Fact]
    public void Execute_WritesDownTheVictory_WhenAHouseAndItsLordBothWon()
    {
        int recorded = _rig.RecordSharedVictories.Execute(new[] { "retainer", "lord" }, Beaten, 12f);

        Assert.Equal(1, recorded);
        Assert.Equal(new SharedVictory("retainer", "lord", 12f), _rig.VictoryRoll.Find("retainer"));
    }

    [Fact]
    public void Execute_WritesNothingDown_WhenNoHouseOfTheMapLost()
    {
        int recorded = _rig.RecordSharedVictories.Execute(new[] { "retainer", "lord" }, NoHouse, 12f);

        Assert.Equal(0, recorded);
        Assert.Null(_rig.VictoryRoll.Find("retainer"));
    }

    [Fact]
    public void Execute_KeepsTheEarlierVictory_WhenALaterFightWasWonAgainstNoHouseOfTheMap()
    {
        _rig.RecordSharedVictories.Execute(new[] { "retainer", "lord" }, Beaten, 12f);

        _rig.RecordSharedVictories.Execute(new[] { "retainer", "lord" }, NoHouse, 30f);

        Assert.Equal(12f, _rig.VictoryRoll.Find("retainer")!.Day);
    }

    [Fact]
    public void Execute_WritesNothingDown_WhenTheLordWasNotAmongTheWinners()
    {
        int recorded = _rig.RecordSharedVictories.Execute(new[] { "retainer", "stranger" }, Beaten, 12f);

        Assert.Equal(0, recorded);
        Assert.Null(_rig.VictoryRoll.Find("retainer"));
    }

    [Fact]
    public void Execute_WritesNothingDownForTheLord_WhoWearsNobodysLivery()
    {
        _rig.RecordSharedVictories.Execute(new[] { "retainer", "lord" }, Beaten, 12f);

        Assert.Null(_rig.VictoryRoll.Find("lord"));
    }

    [Fact]
    public void Execute_KeepsTheLatestVictoryOnly()
    {
        _rig.RecordSharedVictories.Execute(new[] { "retainer", "lord" }, Beaten, 12f);

        _rig.RecordSharedVictories.Execute(new[] { "retainer", "lord" }, Beaten, 30f);

        Assert.Equal(30f, _rig.VictoryRoll.Find("retainer")!.Day);
    }

    [Fact]
    public void Execute_WritesDownEveryRetainerWhoWonBesideHisLord()
    {
        new HouseBuilder(_rig).Retain("second", "lord");

        int recorded = _rig.RecordSharedVictories.Execute(new[] { "lord", "retainer", "second" }, Beaten, 12f);

        Assert.Equal(2, recorded);
        Assert.NotNull(_rig.VictoryRoll.Find("second"));
    }
}

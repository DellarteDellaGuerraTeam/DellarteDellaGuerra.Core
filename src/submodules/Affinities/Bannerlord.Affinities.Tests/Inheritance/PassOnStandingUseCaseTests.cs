using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.InheritanceTests;

public class PassOnStandingUseCaseTests
{
    private readonly Rig _rig = new();

    [Theory]
    [InlineData(Dignity.Gentleman, Dignity.Gentleman)]
    [InlineData(Dignity.Esquire, Dignity.Esquire)]
    [InlineData(Dignity.Knight, Dignity.Esquire)]
    [InlineData(Dignity.Baron, Dignity.Esquire)]
    public void Execute_PlacesTheNewHeadAsAnHeirOfTheFormerHead(Dignity formerRank, Dignity expected)
    {
        _rig.StandingLadder.Place("father", formerRank, 1f);

        Dignity? placed = _rig.PassOnStanding.Execute("father", "son", 40f);

        Assert.Equal(expected, placed);
        Assert.Equal(expected, _rig.StandingLadder.RankOf("son"));
        Assert.Equal(40f, _rig.Standings.Find("son")!.SinceDay);
    }

    [Fact]
    public void Execute_KeepsAnEsquiresHouseAnEsquiresHouse_WhenItsHeadDies()
    {
        _rig.World.AddHouse("house", "father");
        _rig.StandingLadder.Place("father", Dignity.Esquire, 1f);
        _rig.PassOnStanding.Execute("father", "son", 40f);

        _rig.World.HeadByClan["house"] = "son";

        Assert.Equal(Dignity.Esquire, _rig.DignityRoll.Of("house"));
    }

    [Fact]
    public void Execute_PassesNothingOn_WhenTheFormerHeadWasNeverPlacedOnTheLadder()
    {
        Dignity? placed = _rig.PassOnStanding.Execute("father", "son", 40f);

        Assert.Null(placed);
        Assert.Null(_rig.Standings.Find("son"));
    }

    [Fact]
    public void Execute_KeepsThePlaceTheNewHeadAlreadyHas()
    {
        _rig.StandingLadder.Place("father", Dignity.Esquire, 1f);
        _rig.StandingLadder.Place("son", Dignity.Knight, 20f);

        Dignity? placed = _rig.PassOnStanding.Execute("father", "son", 40f);

        Assert.Null(placed);
        Assert.Equal(Dignity.Knight, _rig.StandingLadder.RankOf("son"));
    }

    [Fact]
    public void Execute_PlacesTheNewHeadAsACommoner_WhenTheFormerHeadWasACommoner()
    {
        _rig.StandingLadder.Place("father", Dignity.Commoner, 1f);

        Dignity? placed = _rig.PassOnStanding.Execute("father", "son", 40f);

        Assert.Equal(Dignity.Commoner, placed);
        Assert.Equal(Dignity.Commoner, _rig.StandingLadder.RankOf("son"));
    }

    [Fact]
    public void Execute_LeavesAHeadAsHeStands_WhenHeIsNamedAsHisOwnSuccessor()
    {
        _rig.StandingLadder.Place("father", Dignity.Knight, 1f);

        Dignity? placed = _rig.PassOnStanding.Execute("father", "father", 40f);

        Assert.Null(placed);
        Assert.Equal(Dignity.Knight, _rig.StandingLadder.RankOf("father"));
        Assert.Equal(1f, _rig.Standings.Find("father")!.SinceDay);
    }

    [Fact]
    public void Execute_ProclaimsNothing()
    {
        _rig.StandingLadder.Place("father", Dignity.Esquire, 1f);

        _rig.PassOnStanding.Execute("father", "son", 40f);

        Assert.Empty(_rig.World.Proclamations);
    }
}

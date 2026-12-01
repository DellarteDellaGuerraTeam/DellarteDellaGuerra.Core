using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.StandingTests;

public class SeedStandingsUseCaseTests
{
    private readonly Rig _rig = new();

    public SeedStandingsUseCaseTests()
    {
        _rig.World.AddHouse("lesser", "lesser-head");
        _rig.LesserGentry.EsquireHouses.Add("lesser");
    }

    [Fact]
    public void Execute_PlacesTheHeadOfALesserHouseAsAnEsquire()
    {
        int placed = _rig.SeedStandings.Execute(null, 3f);

        Assert.Equal(1, placed);
        Assert.Equal(Dignity.Esquire, _rig.StandingLadder.RankOf("lesser-head"));
        Assert.Equal(3f, _rig.Standings.Find("lesser-head")!.SinceDay);
    }

    [Fact]
    public void Execute_MakesTheHouseReadAsAnEsquiresHouse()
    {
        _rig.SeedStandings.Execute(null, 3f);

        Assert.Equal(Dignity.Esquire, _rig.DignityRoll.Of("lesser"));
    }

    [Fact]
    public void Execute_LeavesAHouseTheHostDidNotNameAKnightsHouse()
    {
        _rig.World.AddHouse("other", "other-head");

        _rig.SeedStandings.Execute(null, 3f);

        Assert.Null(_rig.Standings.Find("other-head"));
        Assert.Equal(Dignity.Knight, _rig.DignityRoll.Of("other"));
    }

    [Fact]
    public void Execute_ProclaimsNothing()
    {
        _rig.SeedStandings.Execute(null, 3f);

        Assert.Empty(_rig.World.Proclamations);
    }

    [Theory]
    [InlineData(Dignity.Gentleman)]
    [InlineData(Dignity.Knight)]
    public void Execute_KeepsThePlaceAHeadAlreadyHas(Dignity rank)
    {
        _rig.StandingLadder.Place("lesser-head", rank, 1f);

        int placed = _rig.SeedStandings.Execute(null, 3f);

        Assert.Equal(0, placed);
        Assert.Equal(rank, _rig.StandingLadder.RankOf("lesser-head"));
    }

    [Fact]
    public void Execute_LeavesTheExemptHouseAlone()
    {
        int placed = _rig.SeedStandings.Execute("lesser", 3f);

        Assert.Equal(0, placed);
        Assert.Null(_rig.Standings.Find("lesser-head"));
    }

    [Fact]
    public void Execute_PassesOverAHouseWithNoHead()
    {
        _rig.LesserGentry.EsquireHouses.Add("headless");

        int placed = _rig.SeedStandings.Execute(null, 3f);

        Assert.Equal(1, placed);
    }

    [Fact]
    public void Execute_PlacesNobody_WhenTheHostNamesNoLesserGentry()
    {
        _rig.LesserGentry.EsquireHouses.Clear();

        int placed = _rig.SeedStandings.Execute(null, 3f);

        Assert.Equal(0, placed);
        Assert.Empty(_rig.Standings.GetAll());
    }

    [Fact]
    public void Execute_LeavesATitledHouseReadingByItsTitle_ThoughItsHeadIsPlacedAsAnEsquire()
    {
        _rig.World.PeerageByClan["lesser"] = Dignity.Baron;

        _rig.SeedStandings.Execute(null, 3f);

        Assert.Equal(Dignity.Baron, _rig.DignityRoll.Of("lesser"));
    }
}

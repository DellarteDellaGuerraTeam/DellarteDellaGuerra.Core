using Xunit;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Standing;
using Bannerlord.Affinities.Tests.Fakes;

namespace Bannerlord.Affinities.Tests.StandingTests;

public class StandingLadderTests
{
    [Fact]
    public void RankOf_ReturnsCommoner_WhenTheHeroHasNoRecord()
    {
        var rig = new Rig();

        Dignity rank = rig.StandingLadder.RankOf("hero");

        Assert.Equal(Dignity.Commoner, rank);
    }

    [Fact]
    public void RankOf_ReturnsTheSavedRank_WhenTheHeroHasARecord()
    {
        var rig = new Rig();
        rig.Standings.Save(new GentryStanding("hero", Dignity.Esquire, 3f));

        Dignity rank = rig.StandingLadder.RankOf("hero");

        Assert.Equal(Dignity.Esquire, rank);
    }

    [Fact]
    public void Raise_ReturnsTrueAndSavesTheRank_WhenTheRankIsHigher()
    {
        var rig = new Rig();

        bool raised = rig.StandingLadder.Raise("hero", Dignity.Gentleman, 12f);

        Assert.True(raised);
        Assert.Equal(Dignity.Gentleman, rig.StandingLadder.RankOf("hero"));
        Assert.Equal(12f, rig.Standings.Find("hero")!.SinceDay);
    }

    [Fact]
    public void Raise_ProclaimsThePreviousAndNewRank_WhenTheRankIsHigher()
    {
        var rig = new Rig();
        rig.StandingLadder.Place("hero", Dignity.Gentleman, 1f);

        rig.StandingLadder.Raise("hero", Dignity.Esquire, 5f);

        var proclamation = Assert.Single(rig.World.Proclamations);
        Assert.Equal(("hero", Dignity.Gentleman, Dignity.Esquire), proclamation);
    }

    [Fact]
    public void Raise_SkipsRungs_WhenTheNewRankIsSeveralStepsUp()
    {
        var rig = new Rig();

        bool raised = rig.StandingLadder.Raise("hero", Dignity.Knight, 2f);

        Assert.True(raised);
        Assert.Equal(("hero", Dignity.Commoner, Dignity.Knight), Assert.Single(rig.World.Proclamations));
    }

    [Fact]
    public void Raise_ReturnsFalseAndChangesNothing_WhenTheRankIsEqual()
    {
        var rig = new Rig();
        rig.StandingLadder.Place("hero", Dignity.Esquire, 1f);

        bool raised = rig.StandingLadder.Raise("hero", Dignity.Esquire, 9f);

        Assert.False(raised);
        Assert.Equal(1f, rig.Standings.Find("hero")!.SinceDay);
        Assert.Empty(rig.World.Proclamations);
    }

    [Fact]
    public void Raise_ReturnsFalseAndChangesNothing_WhenTheRankIsLower()
    {
        var rig = new Rig();
        rig.StandingLadder.Place("hero", Dignity.Knight, 1f);

        bool raised = rig.StandingLadder.Raise("hero", Dignity.Gentleman, 9f);

        Assert.False(raised);
        Assert.Equal(Dignity.Knight, rig.StandingLadder.RankOf("hero"));
        Assert.Empty(rig.World.Proclamations);
    }

    [Fact]
    public void Raise_ReturnsFalse_WhenRaisingACommonerToCommoner()
    {
        var rig = new Rig();

        bool raised = rig.StandingLadder.Raise("hero", Dignity.Commoner, 1f);

        Assert.False(raised);
        Assert.Null(rig.Standings.Find("hero"));
    }

    [Fact]
    public void Place_CreatesARecordWithoutProclaiming_WhenTheHeroHadNone()
    {
        var rig = new Rig();

        rig.StandingLadder.Place("hero", Dignity.Esquire, 4f);

        Assert.Equal(new GentryStanding("hero", Dignity.Esquire, 4f), rig.Standings.Find("hero"));
        Assert.Empty(rig.World.Proclamations);
    }

    [Fact]
    public void Place_LowersTheRankWithoutProclaiming_WhenTheNewRankIsLower()
    {
        var rig = new Rig();
        rig.StandingLadder.Place("hero", Dignity.Knight, 1f);

        rig.StandingLadder.Place("hero", Dignity.Gentleman, 8f);

        Assert.Equal(Dignity.Gentleman, rig.StandingLadder.RankOf("hero"));
        Assert.Equal(8f, rig.Standings.Find("hero")!.SinceDay);
        Assert.Empty(rig.World.Proclamations);
    }

    [Fact]
    public void Place_RaisesTheRankWithoutProclaiming_WhenTheNewRankIsHigher()
    {
        var rig = new Rig();
        rig.StandingLadder.Place("hero", Dignity.Gentleman, 1f);

        rig.StandingLadder.Place("hero", Dignity.Baron, 2f);

        Assert.Equal(Dignity.Baron, rig.StandingLadder.RankOf("hero"));
        Assert.Empty(rig.World.Proclamations);
    }
}

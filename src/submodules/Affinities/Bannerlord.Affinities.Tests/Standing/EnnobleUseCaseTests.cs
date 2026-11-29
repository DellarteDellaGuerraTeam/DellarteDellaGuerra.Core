using Xunit;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Tests.Fakes;

namespace Bannerlord.Affinities.Tests.StandingTests;

public class EnnobleUseCaseTests
{
    [Fact]
    public void Execute_ReturnsTrueAndMakesABaron_WhenTheHouseHoldsATitle()
    {
        var rig = new Rig();
        rig.World.PeerageByClan["house"] = Dignity.Baron;
        rig.StandingLadder.Place("hero", Dignity.Knight, 1f);

        bool raised = rig.Ennoble.Execute("hero", "house", 20f);

        Assert.True(raised);
        Assert.Equal(Dignity.Baron, rig.StandingLadder.RankOf("hero"));
        Assert.Equal(20f, rig.Standings.Find("hero")!.SinceDay);
    }

    [Fact]
    public void Execute_ProclaimsTheRise_WhenTheHeroBecomesABaron()
    {
        var rig = new Rig();
        rig.World.PeerageByClan["house"] = Dignity.Baron;
        rig.StandingLadder.Place("hero", Dignity.Knight, 1f);

        rig.Ennoble.Execute("hero", "house", 20f);

        Assert.Equal(("hero", Dignity.Knight, Dignity.Baron), Assert.Single(rig.World.Proclamations));
    }

    [Fact]
    public void Execute_RaisesACommonerStraightToBaron_WhenTheHouseHoldsATitle()
    {
        var rig = new Rig();
        rig.World.PeerageByClan["house"] = Dignity.Earl;

        bool raised = rig.Ennoble.Execute("hero", "house", 20f);

        Assert.True(raised);
        Assert.Equal(("hero", Dignity.Commoner, Dignity.Baron), Assert.Single(rig.World.Proclamations));
    }

    [Fact]
    public void Execute_ReturnsFalseAndChangesNothing_WhenTheHouseHoldsNoTitle()
    {
        var rig = new Rig();
        rig.StandingLadder.Place("hero", Dignity.Knight, 1f);

        bool raised = rig.Ennoble.Execute("hero", "house", 20f);

        Assert.False(raised);
        Assert.Equal(Dignity.Knight, rig.StandingLadder.RankOf("hero"));
        Assert.Empty(rig.World.Proclamations);
    }

    [Fact]
    public void Execute_ReturnsFalse_WhenTheHeroIsAlreadyABaron()
    {
        var rig = new Rig();
        rig.World.PeerageByClan["house"] = Dignity.Baron;
        rig.StandingLadder.Place("hero", Dignity.Baron, 1f);

        bool raised = rig.Ennoble.Execute("hero", "house", 20f);

        Assert.False(raised);
        Assert.Equal(1f, rig.Standings.Find("hero")!.SinceDay);
        Assert.Empty(rig.World.Proclamations);
    }

    [Fact]
    public void Execute_ReturnsFalseAndKeepsTheRank_WhenTheHeroStandsHigherThanBaron()
    {
        var rig = new Rig();
        rig.World.PeerageByClan["house"] = Dignity.Baron;
        rig.StandingLadder.Place("hero", Dignity.Earl, 1f);

        bool raised = rig.Ennoble.Execute("hero", "house", 20f);

        Assert.False(raised);
        Assert.Equal(Dignity.Earl, rig.StandingLadder.RankOf("hero"));
        Assert.Empty(rig.World.Proclamations);
    }
}

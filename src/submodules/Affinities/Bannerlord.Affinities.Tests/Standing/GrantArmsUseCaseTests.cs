using Xunit;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Standing;
using Bannerlord.Affinities.Tests.Fakes;

namespace Bannerlord.Affinities.Tests.StandingTests;

public class GrantArmsUseCaseTests
{
    [Fact]
    public void EarnByRenown_ReturnsGranted_WhenRenownIsExactlyTheThreshold()
    {
        var rig = new Rig();
        rig.World.RenownByHero["hero"] = 150f;

        ArmsGrantResult result = rig.GrantArms.EarnByRenown("hero", 10f);

        Assert.Equal(ArmsGrantResult.Granted, result);
    }

    [Fact]
    public void EarnByRenown_ReturnsGranted_WhenRenownIsAboveTheThreshold()
    {
        var rig = new Rig();
        rig.World.RenownByHero["hero"] = 151f;

        ArmsGrantResult result = rig.GrantArms.EarnByRenown("hero", 10f);

        Assert.Equal(ArmsGrantResult.Granted, result);
    }

    [Fact]
    public void EarnByRenown_ReturnsNotEnoughRenown_WhenRenownIsOneBelowTheThreshold()
    {
        var rig = new Rig();
        rig.World.RenownByHero["hero"] = 149f;

        ArmsGrantResult result = rig.GrantArms.EarnByRenown("hero", 10f);

        Assert.Equal(ArmsGrantResult.NotEnoughRenown, result);
        Assert.Equal(Dignity.Commoner, rig.StandingLadder.RankOf("hero"));
        Assert.Empty(rig.World.Proclamations);
    }

    [Fact]
    public void EarnByRenown_MakesAGentlemanAndProclaimsIt_WhenGranted()
    {
        var rig = new Rig();
        rig.World.RenownByHero["hero"] = 200f;

        rig.GrantArms.EarnByRenown("hero", 10f);

        Assert.Equal(Dignity.Gentleman, rig.StandingLadder.RankOf("hero"));
        Assert.Equal(10f, rig.Standings.Find("hero")!.SinceDay);
        Assert.Equal(("hero", Dignity.Commoner, Dignity.Gentleman), Assert.Single(rig.World.Proclamations));
    }

    [Fact]
    public void EarnByRenown_CostsNoGold_WhenGranted()
    {
        var rig = new Rig();
        rig.World.Gold["hero"] = 100;
        rig.World.RenownByHero["hero"] = 200f;

        rig.GrantArms.EarnByRenown("hero", 10f);

        Assert.Equal(100, rig.World.GoldOf("hero"));
    }

    [Theory]
    [InlineData(Dignity.Gentleman)]
    [InlineData(Dignity.Esquire)]
    [InlineData(Dignity.Knight)]
    public void EarnByRenown_ReturnsAlreadyGentle_WhenTheHeroIsAlreadyGentleOrHigher(Dignity rank)
    {
        var rig = new Rig();
        rig.StandingLadder.Place("hero", rank, 1f);
        rig.World.RenownByHero["hero"] = 500f;

        ArmsGrantResult result = rig.GrantArms.EarnByRenown("hero", 10f);

        Assert.Equal(ArmsGrantResult.AlreadyGentle, result);
        Assert.Equal(rank, rig.StandingLadder.RankOf("hero"));
        Assert.Empty(rig.World.Proclamations);
    }

    [Fact]
    public void Purchase_ReturnsGrantedAndTakesTheCost_WhenGoldIsExactlyTheCost()
    {
        var rig = new Rig();
        rig.World.Gold["hero"] = 50000;

        ArmsGrantResult result = rig.GrantArms.Purchase("hero", 10f);

        Assert.Equal(ArmsGrantResult.Granted, result);
        Assert.Equal(0, rig.World.GoldOf("hero"));
        Assert.Equal(Dignity.Gentleman, rig.StandingLadder.RankOf("hero"));
    }

    [Fact]
    public void Purchase_TakesOnlyTheCost_WhenGoldIsAboveTheCost()
    {
        var rig = new Rig();
        rig.World.Gold["hero"] = 50001;

        rig.GrantArms.Purchase("hero", 10f);

        Assert.Equal(1, rig.World.GoldOf("hero"));
    }

    [Fact]
    public void Purchase_ReturnsCannotAfford_WhenGoldIsBelowTheCost()
    {
        var rig = new Rig();
        rig.World.Gold["hero"] = 49999;

        ArmsGrantResult result = rig.GrantArms.Purchase("hero", 10f);

        Assert.Equal(ArmsGrantResult.CannotAfford, result);
        Assert.Equal(49999, rig.World.GoldOf("hero"));
        Assert.Equal(Dignity.Commoner, rig.StandingLadder.RankOf("hero"));
        Assert.Empty(rig.World.Proclamations);
    }

    [Fact]
    public void Purchase_TakesTheReducedPrice_WhenTheHeroHasServedAsASoldier()
    {
        var rig = new Rig();
        rig.ServiceRoll.Set("hero", "house", 10);
        rig.World.Gold["hero"] = 45000;

        ArmsGrantResult result = rig.GrantArms.Purchase("hero", 10f);

        Assert.Equal(ArmsGrantResult.Granted, result);
        Assert.Equal(0, rig.World.GoldOf("hero"));
        Assert.Equal(Dignity.Gentleman, rig.StandingLadder.RankOf("hero"));
    }

    [Fact]
    public void Purchase_ReturnsCannotAfford_WhenGoldIsOneBelowTheReducedPrice()
    {
        var rig = new Rig();
        rig.ServiceRoll.Set("hero", "house", 10);
        rig.World.Gold["hero"] = 44999;

        ArmsGrantResult result = rig.GrantArms.Purchase("hero", 10f);

        Assert.Equal(ArmsGrantResult.CannotAfford, result);
        Assert.Equal(44999, rig.World.GoldOf("hero"));
        Assert.Equal(Dignity.Commoner, rig.StandingLadder.RankOf("hero"));
    }

    [Fact]
    public void Purchase_TakesTheFloorPrice_WhenTheHeroServedBeyondNinetyDays()
    {
        var rig = new Rig();
        rig.ServiceRoll.Set("hero", "house-a", 80);
        rig.ServiceRoll.Set("hero", "house-b", 120);
        rig.World.Gold["hero"] = 6000;

        ArmsGrantResult result = rig.GrantArms.Purchase("hero", 10f);

        Assert.Equal(ArmsGrantResult.Granted, result);
        Assert.Equal(1000, rig.World.GoldOf("hero"));
    }

    [Fact]
    public void EarnByRenown_AsksNoServiceAndNoGold_WhenTheHeroNeverServed()
    {
        var rig = new Rig();
        rig.World.RenownByHero["hero"] = 150f;

        ArmsGrantResult result = rig.GrantArms.EarnByRenown("hero", 10f);

        Assert.Equal(ArmsGrantResult.Granted, result);
        Assert.Equal(0, rig.World.GoldOf("hero"));
    }

    [Fact]
    public void Purchase_ProclaimsTheNewRank_WhenGranted()
    {
        var rig = new Rig();
        rig.World.Gold["hero"] = 60000;

        rig.GrantArms.Purchase("hero", 10f);

        Assert.Equal(("hero", Dignity.Commoner, Dignity.Gentleman), Assert.Single(rig.World.Proclamations));
        Assert.Equal(10f, rig.Standings.Find("hero")!.SinceDay);
    }

    [Theory]
    [InlineData(Dignity.Gentleman)]
    [InlineData(Dignity.Esquire)]
    [InlineData(Dignity.Knight)]
    public void Purchase_ReturnsAlreadyGentleAndKeepsTheGold_WhenTheHeroIsAlreadyGentleOrHigher(Dignity rank)
    {
        var rig = new Rig();
        rig.StandingLadder.Place("hero", rank, 1f);
        rig.World.Gold["hero"] = 9000;

        ArmsGrantResult result = rig.GrantArms.Purchase("hero", 10f);

        Assert.Equal(ArmsGrantResult.AlreadyGentle, result);
        Assert.Equal(9000, rig.World.GoldOf("hero"));
        Assert.Equal(rank, rig.StandingLadder.RankOf("hero"));
    }
}

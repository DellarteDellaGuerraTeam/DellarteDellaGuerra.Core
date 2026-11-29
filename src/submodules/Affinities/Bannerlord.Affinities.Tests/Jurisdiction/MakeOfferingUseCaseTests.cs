using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Domain.Service;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.JurisdictionTests;

public class MakeOfferingUseCaseTests
{
    private const string Hero = "hero";
    private const string See = "see-of-york";

    private static Rig SceneWithSee(int heroGold)
    {
        var rig = new Rig();
        rig.World.AddHouse("clan", Hero, heroGold);
        ShireFixtures.Govern(rig, ShireFixtures.Ecclesiastical("yorkshire", null, See, "See of York"));

        return rig;
    }

    [Fact]
    public void Cost_IsOneThousandGold_Always()
    {
        var rig = new Rig();

        Assert.Equal(1000, rig.MakeOffering.Cost);
    }

    [Fact]
    public void Execute_ReturnsOffered_WhenTheHeroCanAffordTheCost()
    {
        var rig = SceneWithSee(1500);

        OfferingResult result = rig.MakeOffering.Execute(Hero, See, 12f);

        Assert.Equal(OfferingResult.Offered, result);
    }

    [Fact]
    public void Execute_TakesTheCostFromTheHero_WhenTheOfferingIsMade()
    {
        var rig = SceneWithSee(1500);

        rig.MakeOffering.Execute(Hero, See, 12f);

        Assert.Equal(500, rig.World.GoldOf(Hero));
    }

    [Fact]
    public void Execute_AddsTheCostToTheSeesTreasury_WhenTheOfferingIsMade()
    {
        var rig = SceneWithSee(1500);

        rig.MakeOffering.Execute(Hero, See, 12f);

        Assert.Equal(1000, rig.SeeTreasury.BalanceOf(See));
    }

    [Fact]
    public void Execute_AddsToWhatTheSeeAlreadyHolds_WhenItsTreasuryIsNotEmpty()
    {
        var rig = SceneWithSee(1500);
        rig.SeeTreasury.Deposit(See, 250);

        rig.MakeOffering.Execute(Hero, See, 12f);

        Assert.Equal(1250, rig.SeeTreasury.BalanceOf(See));
    }

    [Fact]
    public void Execute_RecordsAnOfferingDeed_WhenTheOfferingIsMade()
    {
        var rig = SceneWithSee(1500);

        rig.MakeOffering.Execute(Hero, See, 12f);

        Assert.Equal(new Deed(Hero, See, DeedKind.Offering, 12f), Assert.Single(rig.DeedLog.DeedsOf(Hero)));
    }

    [Fact]
    public void Execute_RaisesFavourWithTheSeeByFive_WhenTheOfferingIsMade()
    {
        var rig = SceneWithSee(1500);
        rig.Favour.Set(Hero, See, 20);

        rig.MakeOffering.Execute(Hero, See, 12f);

        Assert.Equal(25, rig.Favour.FavourWith(Hero, See));
    }

    [Fact]
    public void Execute_ClampsFavourAtOneHundred_WhenTheHeroIsAlmostInTheSeesGoodGraces()
    {
        var rig = SceneWithSee(1500);
        rig.Favour.Set(Hero, See, 98);

        rig.MakeOffering.Execute(Hero, See, 12f);

        Assert.Equal(100, rig.Favour.FavourWith(Hero, See));
    }

    [Fact]
    public void Execute_ReturnsOffered_WhenTheHeroHasExactlyTheCost()
    {
        var rig = SceneWithSee(1000);

        OfferingResult result = rig.MakeOffering.Execute(Hero, See, 12f);

        Assert.Equal(OfferingResult.Offered, result);
        Assert.Equal(0, rig.World.GoldOf(Hero));
    }

    [Fact]
    public void Execute_ReturnsCannotAfford_WhenTheHeroIsOneGoldShort()
    {
        var rig = SceneWithSee(999);

        OfferingResult result = rig.MakeOffering.Execute(Hero, See, 12f);

        Assert.Equal(OfferingResult.CannotAfford, result);
    }

    [Fact]
    public void Execute_ChangesNothing_WhenTheHeroCannotAfford()
    {
        var rig = SceneWithSee(999);

        rig.MakeOffering.Execute(Hero, See, 12f);

        Assert.Equal(999, rig.World.GoldOf(Hero));
        Assert.Equal(0, rig.SeeTreasury.BalanceOf(See));
        Assert.Empty(rig.DeedLog.DeedsOf(Hero));
        Assert.Equal(0, rig.Favour.FavourWith(Hero, See));
    }

    [Fact]
    public void Execute_ReturnsNotASee_WhenNoShireHasThatSee()
    {
        var rig = SceneWithSee(5000);

        OfferingResult result = rig.MakeOffering.Execute(Hero, "see-of-nowhere", 12f);

        Assert.Equal(OfferingResult.NotASee, result);
    }

    [Fact]
    public void Execute_ReturnsNotASee_WhenThePatronIsAHouse()
    {
        var rig = SceneWithSee(5000);

        OfferingResult result = rig.MakeOffering.Execute(Hero, "clan", 12f);

        Assert.Equal(OfferingResult.NotASee, result);
    }

    [Fact]
    public void Execute_ReturnsNotASee_WhenThereAreNoShires()
    {
        var rig = new Rig();
        rig.World.AddHouse("clan", Hero, 5000);

        OfferingResult result = rig.MakeOffering.Execute(Hero, See, 12f);

        Assert.Equal(OfferingResult.NotASee, result);
    }

    [Fact]
    public void Execute_ChangesNothing_WhenThePatronIsNotASee()
    {
        var rig = SceneWithSee(5000);

        rig.MakeOffering.Execute(Hero, "see-of-nowhere", 12f);

        Assert.Equal(5000, rig.World.GoldOf(Hero));
        Assert.Equal(0, rig.SeeTreasury.BalanceOf("see-of-nowhere"));
        Assert.Empty(rig.DeedLog.DeedsOf(Hero));
    }

    [Fact]
    public void Execute_ReturnsNotASee_BeforeItChecksTheGold_WhenBothFail()
    {
        var rig = SceneWithSee(0);

        OfferingResult result = rig.MakeOffering.Execute(Hero, "see-of-nowhere", 12f);

        Assert.Equal(OfferingResult.NotASee, result);
    }

    [Fact]
    public void Execute_AcceptsAnOfferingToAnySee_WhenSeveralShiresHaveOne()
    {
        var rig = SceneWithSee(5000);
        ShireFixtures.Govern(
            rig,
            ShireFixtures.Ecclesiastical("yorkshire", null, See, "See of York"),
            ShireFixtures.Ecclesiastical("durham", null, "see-of-durham", "See of Durham"));

        OfferingResult result = rig.MakeOffering.Execute(Hero, "see-of-durham", 12f);

        Assert.Equal(OfferingResult.Offered, result);
        Assert.Equal(1000, rig.SeeTreasury.BalanceOf("see-of-durham"));
        Assert.Equal(0, rig.SeeTreasury.BalanceOf(See));
    }

    [Fact]
    public void IntervalDays_IsSeven_Always()
    {
        var rig = new Rig();

        Assert.Equal(7f, rig.MakeOffering.IntervalDays);
    }

    [Fact]
    public void Execute_ReturnsTooSoon_WhenTheHeroOffersAgainTheNextDay()
    {
        var rig = SceneWithSee(2500);
        rig.MakeOffering.Execute(Hero, See, 12f);

        OfferingResult second = rig.MakeOffering.Execute(Hero, See, 13f);

        Assert.Equal(OfferingResult.TooSoon, second);
    }

    [Fact]
    public void Execute_ReturnsTooSoon_WhenTheHeroOffersAgainOnTheSixthDay()
    {
        var rig = SceneWithSee(2500);
        rig.MakeOffering.Execute(Hero, See, 12f);

        OfferingResult second = rig.MakeOffering.Execute(Hero, See, 18f);

        Assert.Equal(OfferingResult.TooSoon, second);
    }

    [Fact]
    public void Execute_TakesNoGoldAndDepositsNothing_WhenTheOfferingIsTooSoon()
    {
        var rig = SceneWithSee(2500);
        rig.MakeOffering.Execute(Hero, See, 12f);

        rig.MakeOffering.Execute(Hero, See, 13f);

        Assert.Equal(1500, rig.World.GoldOf(Hero));
        Assert.Equal(1000, rig.SeeTreasury.BalanceOf(See));
    }

    [Fact]
    public void Execute_RecordsNoSecondDeedAndNoFavour_WhenTheOfferingIsTooSoon()
    {
        var rig = SceneWithSee(2500);
        rig.MakeOffering.Execute(Hero, See, 12f);

        rig.MakeOffering.Execute(Hero, See, 13f);

        Assert.Equal(new Deed(Hero, See, DeedKind.Offering, 12f), Assert.Single(rig.DeedLog.DeedsOf(Hero)));
        Assert.Equal(5, rig.Favour.FavourWith(Hero, See));
    }

    [Fact]
    public void Execute_ReturnsOffered_OnTheSeventhDayAfterTheLastOffering()
    {
        var rig = SceneWithSee(2500);
        rig.MakeOffering.Execute(Hero, See, 12f);

        OfferingResult second = rig.MakeOffering.Execute(Hero, See, 19f);

        Assert.Equal(OfferingResult.Offered, second);
        Assert.Equal(2000, rig.SeeTreasury.BalanceOf(See));
        Assert.Equal(10, rig.Favour.FavourWith(Hero, See));
    }

    [Fact]
    public void Execute_CountsTheWeekFromTheLatestOffering_WhenTheHeroHasOfferedTwice()
    {
        var rig = SceneWithSee(5000);
        rig.MakeOffering.Execute(Hero, See, 12f);
        rig.MakeOffering.Execute(Hero, See, 19f);

        OfferingResult third = rig.MakeOffering.Execute(Hero, See, 25f);

        Assert.Equal(OfferingResult.TooSoon, third);
    }

    [Fact]
    public void Execute_ReturnsTooSoonBeforeCheckingTheGold_WhenBothFail()
    {
        var rig = SceneWithSee(1000);
        rig.MakeOffering.Execute(Hero, See, 12f);

        OfferingResult second = rig.MakeOffering.Execute(Hero, See, 13f);

        Assert.Equal(OfferingResult.TooSoon, second);
    }

    [Fact]
    public void Execute_ReturnsCannotAfford_WhenAWeekHasPassedButTheGoldIsGone()
    {
        var rig = SceneWithSee(1500);
        rig.MakeOffering.Execute(Hero, See, 12f);

        OfferingResult second = rig.MakeOffering.Execute(Hero, See, 19f);

        Assert.Equal(OfferingResult.CannotAfford, second);
    }

    [Fact]
    public void Execute_ReturnsOffered_WhenTheHeroOffersToAnotherSeeTheNextDay()
    {
        var rig = SceneWithSee(5000);
        ShireFixtures.Govern(
            rig,
            ShireFixtures.Ecclesiastical("yorkshire", null, See, "See of York"),
            ShireFixtures.Ecclesiastical("durham", null, "see-of-durham", "See of Durham"));
        rig.MakeOffering.Execute(Hero, See, 12f);

        OfferingResult second = rig.MakeOffering.Execute(Hero, "see-of-durham", 13f);

        Assert.Equal(OfferingResult.Offered, second);
    }

    [Fact]
    public void Execute_ReturnsOffered_WhenAnotherHeroOffersToTheSameSeeTheNextDay()
    {
        var rig = SceneWithSee(5000);
        rig.World.AddHouse("clan2", "hero2", 5000);
        rig.MakeOffering.Execute(Hero, See, 12f);

        OfferingResult other = rig.MakeOffering.Execute("hero2", See, 13f);

        Assert.Equal(OfferingResult.Offered, other);
    }

    [Fact]
    public void DaysToWait_IsZero_WhenTheHeroHasNeverOffered()
    {
        var rig = SceneWithSee(2500);

        Assert.Equal(0, rig.MakeOffering.DaysToWait(Hero, See, 12f));
    }

    [Fact]
    public void DaysToWait_CountsDown_WhenTheHeroOfferedRecently()
    {
        var rig = SceneWithSee(2500);
        rig.MakeOffering.Execute(Hero, See, 12f);

        Assert.Equal(7, rig.MakeOffering.DaysToWait(Hero, See, 12f));
        Assert.Equal(6, rig.MakeOffering.DaysToWait(Hero, See, 13f));
        Assert.Equal(1, rig.MakeOffering.DaysToWait(Hero, See, 18f));
    }

    [Fact]
    public void DaysToWait_RoundsUp_WhenPartOfADayRemains()
    {
        var rig = SceneWithSee(2500);
        rig.MakeOffering.Execute(Hero, See, 12f);

        Assert.Equal(7, rig.MakeOffering.DaysToWait(Hero, See, 12.25f));
        Assert.Equal(1, rig.MakeOffering.DaysToWait(Hero, See, 18.5f));
    }

    [Fact]
    public void DaysToWait_IsZero_OnceAWeekHasPassed()
    {
        var rig = SceneWithSee(2500);
        rig.MakeOffering.Execute(Hero, See, 12f);

        Assert.Equal(0, rig.MakeOffering.DaysToWait(Hero, See, 19f));
        Assert.Equal(0, rig.MakeOffering.DaysToWait(Hero, See, 40f));
    }

    [Fact]
    public void DaysToWait_IsZero_ForAnotherSee()
    {
        var rig = SceneWithSee(2500);
        rig.MakeOffering.Execute(Hero, See, 12f);

        Assert.Equal(0, rig.MakeOffering.DaysToWait(Hero, "see-of-durham", 13f));
    }

    [Fact]
    public void DaysToWait_IsZero_ForAnotherHero()
    {
        var rig = SceneWithSee(2500);
        rig.MakeOffering.Execute(Hero, See, 12f);

        Assert.Equal(0, rig.MakeOffering.DaysToWait("hero2", See, 13f));
    }
}

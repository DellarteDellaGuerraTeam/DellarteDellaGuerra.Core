using Xunit;
using Bannerlord.Affinities.Domain.Service;
using Bannerlord.Affinities.Tests.Fakes;

namespace Bannerlord.Affinities.Tests.ServiceTests;

public class RecordDeedUseCaseTests
{
    [Fact]
    public void Execute_WritesTheDeedIntoTheLog_WhenADeedIsRecorded()
    {
        var rig = new Rig();

        rig.RecordDeed.Execute("hero", "lord", DeedKind.BattleWon, 12f);

        Assert.Equal(new Deed("hero", "lord", DeedKind.BattleWon, 12f), Assert.Single(rig.DeedLog.DeedsOf("hero")));
    }

    [Fact]
    public void Execute_ReturnsTheNewFavourAndStoresIt_WhenTheHeroHadNone()
    {
        var rig = new Rig();

        int favour = rig.RecordDeed.Execute("hero", "lord", DeedKind.BattleWon, 12f);

        Assert.Equal(8, favour);
        Assert.Equal(8, rig.Favour.FavourWith("hero", "lord"));
    }

    [Fact]
    public void Execute_AddsToTheFavourAlreadyHeld_WhenTheHeroHadSome()
    {
        var rig = new Rig();
        rig.Favour.Set("hero", "lord", 30);

        int favour = rig.RecordDeed.Execute("hero", "lord", DeedKind.TournamentWon, 12f);

        Assert.Equal(36, favour);
    }

    [Fact]
    public void Execute_SubtractsFavour_WhenTheDeedIsADesertion()
    {
        var rig = new Rig();
        rig.Favour.Set("hero", "lord", 60);

        int favour = rig.RecordDeed.Execute("hero", "lord", DeedKind.Desertion, 12f);

        Assert.Equal(35, favour);
    }

    [Fact]
    public void Execute_ClampsFavourAtZero_WhenThePenaltyIsLargerThanTheFavourHeld()
    {
        var rig = new Rig();
        rig.Favour.Set("hero", "lord", 10);

        int favour = rig.RecordDeed.Execute("hero", "lord", DeedKind.Desertion, 12f);

        Assert.Equal(0, favour);
        Assert.Equal(0, rig.Favour.FavourWith("hero", "lord"));
    }

    [Fact]
    public void Execute_LeavesFavourAtZero_WhenThePenaltyEqualsTheFavourHeld()
    {
        var rig = new Rig();
        rig.Favour.Set("hero", "lord", 25);

        int favour = rig.RecordDeed.Execute("hero", "lord", DeedKind.Desertion, 12f);

        Assert.Equal(0, favour);
    }

    [Fact]
    public void Execute_ClampsFavourAtZero_WhenTheHeroHadNoneAndEarnsAPenalty()
    {
        var rig = new Rig();

        int favour = rig.RecordDeed.Execute("hero", "lord", DeedKind.EarlyDischarge, 12f);

        Assert.Equal(0, favour);
    }

    [Fact]
    public void Execute_ClampsFavourAtOneHundred_WhenTheRewardWouldExceedIt()
    {
        var rig = new Rig();
        rig.Favour.Set("hero", "lord", 95);

        int favour = rig.RecordDeed.Execute("hero", "lord", DeedKind.BattleWon, 12f);

        Assert.Equal(100, favour);
        Assert.Equal(100, rig.Favour.FavourWith("hero", "lord"));
    }

    [Fact]
    public void Execute_ReachesExactlyOneHundred_WhenTheRewardFillsTheLastPoints()
    {
        var rig = new Rig();
        rig.Favour.Set("hero", "lord", 92);

        int favour = rig.RecordDeed.Execute("hero", "lord", DeedKind.BattleWon, 12f);

        Assert.Equal(100, favour);
    }

    [Fact]
    public void Execute_StaysAtOneHundred_WhenFavourIsAlreadyFull()
    {
        var rig = new Rig();
        rig.Favour.Set("hero", "lord", 100);

        int favour = rig.RecordDeed.Execute("hero", "lord", DeedKind.WeekOfService, 12f);

        Assert.Equal(100, favour);
    }

    [Fact]
    public void Execute_OnlyMovesFavourWithThePatronWhoSawTheDeed_WhenTheHeroHasSeveralPatrons()
    {
        var rig = new Rig();
        rig.Favour.Set("hero", "lord", 20);
        rig.Favour.Set("hero", "bishop", 20);

        rig.RecordDeed.Execute("hero", "lord", DeedKind.BattleWon, 12f);

        Assert.Equal(28, rig.Favour.FavourWith("hero", "lord"));
        Assert.Equal(20, rig.Favour.FavourWith("hero", "bishop"));
    }

    [Fact]
    public void Execute_AcceptsASeeAsPatron_WhenTheChurchSawTheDeed()
    {
        var rig = new Rig();

        int favour = rig.RecordDeed.Execute("hero", "see-of-york", DeedKind.OfficeServed, 12f);

        Assert.Equal(6, favour);
        Assert.Equal(6, rig.Favour.FavourWith("hero", "see-of-york"));
    }

    [Fact]
    public void Execute_RaisesFavourByThree_WhenThePeaceWasKept()
    {
        var rig = new Rig();
        rig.Favour.Set("hero", "lord", 10);

        int favour = rig.RecordDeed.Execute("hero", "lord", DeedKind.PeaceKept, 12f);

        Assert.Equal(13, favour);
        Assert.Equal(13, rig.Favour.FavourWith("hero", "lord"));
    }

    [Fact]
    public void Execute_RaisesFavourByFive_WhenAnOfferingIsMade()
    {
        var rig = new Rig();
        rig.Favour.Set("hero", "see-of-york", 10);

        int favour = rig.RecordDeed.Execute("hero", "see-of-york", DeedKind.Offering, 12f);

        Assert.Equal(15, favour);
        Assert.Equal(15, rig.Favour.FavourWith("hero", "see-of-york"));
    }

    [Fact]
    public void Execute_ClampsFavourAtOneHundred_WhenAnOfferingWouldExceedIt()
    {
        var rig = new Rig();
        rig.Favour.Set("hero", "see-of-york", 98);

        int favour = rig.RecordDeed.Execute("hero", "see-of-york", DeedKind.Offering, 12f);

        Assert.Equal(100, favour);
    }

    [Fact]
    public void Execute_WritesAnOfferingIntoTheLog_WhenAnOfferingIsRecorded()
    {
        var rig = new Rig();

        rig.RecordDeed.Execute("hero", "see-of-york", DeedKind.Offering, 12f);

        Assert.Equal(new Deed("hero", "see-of-york", DeedKind.Offering, 12f), Assert.Single(rig.DeedLog.DeedsOf("hero")));
    }

    [Fact]
    public void Execute_LogsDeedsOldestFirst_WhenSeveralAreRecorded()
    {
        var rig = new Rig();

        rig.RecordDeed.Execute("hero", "lord", DeedKind.BattleWon, 1f);
        rig.RecordDeed.Execute("hero", "lord", DeedKind.BattleLost, 2f);

        Assert.Equal(new[] { DeedKind.BattleWon, DeedKind.BattleLost }, rig.DeedLog.DeedsOf("hero").Select(deed => deed.Kind));
    }
}

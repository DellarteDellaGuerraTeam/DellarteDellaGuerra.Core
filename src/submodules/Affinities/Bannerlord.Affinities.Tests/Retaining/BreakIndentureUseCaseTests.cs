using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Patronage;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Domain.Service;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.RetainingTests;

public class BreakIndentureUseCaseTests
{
    [Fact]
    public void Execute_ReturnsNull_WhenTheHouseServesNobody()
    {
        var rig = new Rig();

        var ended = rig.BreakIndenture.Execute("retainer", dismissedByLord: true, 0f);

        Assert.Null(ended);
    }

    [Fact]
    public void Execute_JudgesNobody_WhenTheHouseServesNobody()
    {
        var rig = new Rig();

        rig.BreakIndenture.Execute("retainer", dismissedByLord: true, 0f);

        Assert.Null(rig.GoodLordshipLedger.Find("retainer"));
    }

    [Fact]
    public void Execute_RemovesAndReturnsTheIndenture_WhenTheRetainerWalksAway()
    {
        var rig = new Rig();
        rig.Indentures.Save(new Indenture("retainer", "lord", 2000, 4f));

        var ended = rig.BreakIndenture.Execute("retainer", dismissedByLord: false, 0f);

        Assert.Equal(new Indenture("retainer", "lord", 2000, 4f), ended);
        Assert.Null(rig.Indentures.FindByRetainer("retainer"));
    }

    [Fact]
    public void Execute_CostsTheLordNothing_WhenTheRetainerWalksAway()
    {
        var rig = new Rig();
        rig.Indentures.Save(new Indenture("retainer", "lord", 2000, 4f));

        rig.BreakIndenture.Execute("retainer", dismissedByLord: false, 0f);

        Assert.Null(rig.GoodLordshipLedger.Find("lord"));
    }

    [Fact]
    public void Execute_RemovesTheIndentureAndLowersTheLordsScoreByFive_WhenTheLordDismissesTheRetainer()
    {
        var rig = new Rig();
        rig.Indentures.Save(new Indenture("retainer", "lord", 2000, 4f));

        var ended = rig.BreakIndenture.Execute("retainer", dismissedByLord: true, 0f);

        Assert.Equal("lord", ended!.LordClanId);
        Assert.Null(rig.Indentures.FindByRetainer("retainer"));
        Assert.Equal(45, rig.GoodLordship.ScoreOf("lord"));
    }

    [Fact]
    public void Execute_LeavesTheLordsOtherRetainersBound_WhenOneIsDismissed()
    {
        var rig = new Rig();
        rig.Indentures.Save(new Indenture("one", "lord", 2000, 4f));
        rig.Indentures.Save(new Indenture("two", "lord", 2000, 4f));

        rig.BreakIndenture.Execute("one", dismissedByLord: true, 0f);

        Assert.Equal("lord", rig.Affinity.LordOf("two"));
    }

    [Fact]
    public void Execute_GivesBackTheOfficesTheLordGave_WhenTheRetainerWalksAway()
    {
        var rig = new Rig();
        rig.Indentures.Save(new Indenture("retainer", "lord", 2000, 4f));
        rig.Offices.Save(new Office("a", OfficeKind.Bailiff, "v1", "essex", "retainer", "lord"));

        rig.BreakIndenture.Execute("retainer", dismissedByLord: false, 0f);

        Assert.Empty(rig.Offices.HeldBy("retainer"));
    }

    [Fact]
    public void Execute_GivesBackTheOfficesTheLordGave_WhenTheLordDismissesTheRetainer()
    {
        var rig = new Rig();
        rig.Indentures.Save(new Indenture("retainer", "lord", 2000, 4f));
        rig.Offices.Save(new Office("a", OfficeKind.Bailiff, "v1", "essex", "retainer", "lord"));

        rig.BreakIndenture.Execute("retainer", dismissedByLord: true, 0f);

        Assert.Empty(rig.Offices.HeldBy("retainer"));
    }

    [Fact]
    public void Execute_KeepsTheOfficesHeldOfAnotherPatron_WhenTheIndentureEnds()
    {
        var rig = new Rig();
        rig.Indentures.Save(new Indenture("retainer", "lord", 2000, 4f));
        rig.Offices.Save(new Office("s", OfficeKind.Sheriff, "essex", "essex", "retainer", "crown"));

        rig.BreakIndenture.Execute("retainer", dismissedByLord: false, 0f);

        Assert.Equal("s", Assert.Single(rig.Offices.HeldBy("retainer")).Id);
    }

    [Fact]
    public void Execute_TakesAwayTheLordsFavour_WhenTheRetainerWalksAway()
    {
        var rig = new Rig();
        rig.World.AddHouse("retainer", "retainer-head");
        rig.Indentures.Save(new Indenture("retainer", "lord", 2000, 4f));
        rig.Favour.Set("retainer-head", "lord", 60);

        rig.BreakIndenture.Execute("retainer", dismissedByLord: false, 0f);

        Assert.Equal(0, rig.Favour.FavourWith("retainer-head", "lord"));
    }

    [Fact]
    public void Execute_KeepsTheFavourOfOtherPatrons_WhenTheRetainerWalksAway()
    {
        var rig = new Rig();
        rig.World.AddHouse("retainer", "retainer-head");
        rig.Indentures.Save(new Indenture("retainer", "lord", 2000, 4f));
        rig.Favour.Set("retainer-head", "crown", 40);

        rig.BreakIndenture.Execute("retainer", dismissedByLord: false, 0f);

        Assert.Equal(40, rig.Favour.FavourWith("retainer-head", "crown"));
    }

    [Fact]
    public void Execute_KeepsTheLordsFavour_WhenTheLordDismissesTheRetainer()
    {
        var rig = new Rig();
        rig.World.AddHouse("retainer", "retainer-head");
        rig.Indentures.Save(new Indenture("retainer", "lord", 2000, 4f));
        rig.Favour.Set("retainer-head", "lord", 60);

        rig.BreakIndenture.Execute("retainer", dismissedByLord: true, 0f);

        Assert.Equal(60, rig.Favour.FavourWith("retainer-head", "lord"));
    }

    [Fact]
    public void Execute_EndsNothing_WhenTheLordCastsOffAHouseHisOpenWordHolds()
    {
        var rig = new Rig();
        ArrangePromisedRetainer(rig, PromiseStatus.Open);
        rig.Offices.Save(new Office("gift", OfficeKind.Bailiff, "v1", "essex", "retainer", "lord"));

        var ended = rig.BreakIndenture.Execute("retainer", dismissedByLord: true, 0f);

        Assert.Null(ended);
        Assert.Equal("lord", rig.Affinity.LordOf("retainer"));
        Assert.Equal("retainer", rig.Offices.Find("gift")!.HolderClanId);
        Assert.Null(rig.GoodLordshipLedger.Find("lord"));
    }

    [Fact]
    public void Execute_LetsTheRetainerWalkAway_ThoughHisLordsWordStands()
    {
        var rig = new Rig();
        ArrangePromisedRetainer(rig, PromiseStatus.Open);

        var ended = rig.BreakIndenture.Execute("retainer", dismissedByLord: false, 0f);

        Assert.NotNull(ended);
        Assert.Null(rig.Affinity.LordOf("retainer"));
    }

    [Theory]
    [InlineData(PromiseStatus.Broken)]
    [InlineData(PromiseStatus.Kept)]
    [InlineData(PromiseStatus.Void)]
    public void Execute_CastsTheHouseOff_WhenTheLordsWordToItIsSettled(PromiseStatus status)
    {
        var rig = new Rig();
        ArrangePromisedRetainer(rig, status);

        var ended = rig.BreakIndenture.Execute("retainer", dismissedByLord: true, 0f);

        Assert.NotNull(ended);
        Assert.Null(rig.Affinity.LordOf("retainer"));
        Assert.Equal(45, rig.GoodLordship.ScoreOf("lord"));
    }


    [Fact]
    public void Execute_RemembersTheFavourLost_WhenTheRetainerWalksAway()
    {
        var rig = new Rig();
        rig.World.AddHouse("retainer", "retainer-head");
        rig.Indentures.Save(new Indenture("retainer", "lord", 2000, 4f));
        rig.Favour.Set("retainer-head", "lord", 60);

        rig.BreakIndenture.Execute("retainer", dismissedByLord: false, 21f);

        Assert.Equal(
            new FavourChange("retainer-head", "lord", 60, 0, FavourCause.IndentureBroken, null, 21f),
            Assert.Single(rig.FavourHistory.Changes));
    }

    [Fact]
    public void Execute_RemembersNothing_WhenTheRetainerWhoWalksAwayHadNoFavour()
    {
        var rig = new Rig();
        rig.World.AddHouse("retainer", "retainer-head");
        rig.Indentures.Save(new Indenture("retainer", "lord", 2000, 4f));

        rig.BreakIndenture.Execute("retainer", dismissedByLord: false, 21f);

        Assert.Empty(rig.FavourHistory.Changes);
    }

    [Fact]
    public void Release_EndsTheIndentureAndTakesTheSameFavour_ButWritesItAsAReleaseGranted()
    {
        var rig = new Rig();
        rig.World.AddHouse("retainer", "retainer-head");
        rig.Indentures.Save(new Indenture("retainer", "lord", 2000, 4f));
        rig.Favour.Set("retainer-head", "lord", 60);

        Indenture? ended = rig.BreakIndenture.Release("retainer", 21f);

        Assert.NotNull(ended);
        Assert.Null(rig.Affinity.LordOf("retainer"));
        Assert.Equal(
            new FavourChange("retainer-head", "lord", 60, 0, FavourCause.ReleaseGranted, null, 21f),
            Assert.Single(rig.FavourHistory.Changes));
    }

    [Fact]
    public void Release_EndsNothing_WhenTheHouseServesNobody()
    {
        var rig = new Rig();
        rig.World.AddHouse("retainer", "retainer-head");

        Assert.Null(rig.BreakIndenture.Release("retainer", 21f));
        Assert.Empty(rig.FavourHistory.Changes);
    }

    private static void ArrangePromisedRetainer(Rig rig, PromiseStatus status)
    {
        rig.World.AddHouse("retainer", "retainer-head");
        rig.Indentures.Save(new Indenture("retainer", "lord", 3500, 4f));
        rig.Promises.Save(
            new Promise("war-1:retainer-head", "lord", "retainer-head", "retainer", "barony-1", "war-1", 5f, status));
    }
}

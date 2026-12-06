using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Patronage;
using Bannerlord.Affinities.Domain.Service;
using Bannerlord.Affinities.Tests.Fakes;
using Bannerlord.Affinities.Tests.RetainingTests;
using Xunit;

namespace Bannerlord.Affinities.Tests.PatronageTests;

public class MakePromiseUseCaseTests
{
    [Fact]
    public void Execute_RecordsAnOpenPromiseOfTheBarony_WhenTheKnightQualifies()
    {
        var rig = new Rig();
        ArrangeKnightWithPatron(rig, favour: 80);

        var result = rig.MakePromise.Execute("hero", "clan", "patron", "enemy", "war-1", 14f);

        Assert.Equal(PromiseResult.Promised, result);
        var expected = new Promise("war-1:hero", "patron", "hero", "clan", "barony-1", "war-1", 14f, PromiseStatus.Open);
        Assert.Equal(expected, Assert.Single(rig.Promises.GetAll()));
    }

    [Fact]
    public void Execute_SpendsThirtyFavour_WhenThePromiseIsMade()
    {
        var rig = new Rig();
        ArrangeKnightWithPatron(rig, favour: 80);

        rig.MakePromise.Execute("hero", "clan", "patron", "enemy", "war-1", 14f);

        Assert.Equal(50, rig.Favour.FavourWith("hero", "patron"));
    }

    [Fact]
    public void Execute_Promises_WhenFavourIsExactlyFifty()
    {
        var rig = new Rig();
        ArrangeKnightWithPatron(rig, favour: 50);

        var result = rig.MakePromise.Execute("hero", "clan", "patron", "enemy", "war-1", 14f);

        Assert.Equal(PromiseResult.Promised, result);
        Assert.Equal(20, rig.Favour.FavourWith("hero", "patron"));
    }

    [Fact]
    public void Execute_ReturnsFavourTooLow_WhenFavourIsFortyNine()
    {
        var rig = new Rig();
        ArrangeKnightWithPatron(rig, favour: 49);

        var result = rig.MakePromise.Execute("hero", "clan", "patron", "enemy", "war-1", 14f);

        Assert.Equal(PromiseResult.FavourTooLow, result);
        Assert.Empty(rig.Promises.GetAll());
        Assert.Equal(49, rig.Favour.FavourWith("hero", "patron"));
    }

    [Theory]
    [InlineData(Dignity.Commoner)]
    [InlineData(Dignity.Gentleman)]
    [InlineData(Dignity.Esquire)]
    [InlineData(Dignity.Baron)]
    public void Execute_ReturnsNotAKnight_WhenTheHeroIsAnyOtherDegree(Dignity rank)
    {
        var rig = new Rig();
        ArrangeKnightWithPatron(rig, favour: 100);
        rig.StandingLadder.Place("hero", rank, 0f);

        var result = rig.MakePromise.Execute("hero", "clan", "patron", "enemy", "war-1", 14f);

        Assert.Equal(PromiseResult.NotAKnight, result);
        Assert.Empty(rig.Promises.GetAll());
    }

    [Fact]
    public void Execute_ReturnsNotAKnight_WhenTheHeroHasNoPlaceOnTheLadder()
    {
        var rig = new Rig();
        new HouseBuilder(rig).Retain("clan", "patron");
        rig.Favour.Set("hero", "patron", 100);
        rig.World.PromisableBaronies[("patron", "enemy")] = "barony-1";

        var result = rig.MakePromise.Execute("hero", "clan", "patron", "enemy", "war-1", 14f);

        Assert.Equal(PromiseResult.NotAKnight, result);
    }

    [Fact]
    public void Execute_ReturnsNotRetained_WhenTheHouseServesNobody()
    {
        var rig = new Rig();
        ArrangeKnightWithPatron(rig, favour: 100);
        rig.Indentures.Remove("clan");

        var result = rig.MakePromise.Execute("hero", "clan", "patron", "enemy", "war-1", 14f);

        Assert.Equal(PromiseResult.NotRetained, result);
    }

    [Fact]
    public void Execute_ReturnsNotRetained_WhenTheHouseServesAnotherLord()
    {
        var rig = new Rig();
        ArrangeKnightWithPatron(rig, favour: 100);
        rig.Indentures.Remove("clan");
        new HouseBuilder(rig).Retain("clan", "someone-else");

        var result = rig.MakePromise.Execute("hero", "clan", "patron", "enemy", "war-1", 14f);

        Assert.Equal(PromiseResult.NotRetained, result);
    }

    [Fact]
    public void Execute_ReturnsNotAKnight_BeforeCheckingTheHouseIsRetained()
    {
        var rig = new Rig();
        rig.StandingLadder.Place("hero", Dignity.Esquire, 0f);

        var result = rig.MakePromise.Execute("hero", "clan", "patron", "enemy", "war-1", 14f);

        Assert.Equal(PromiseResult.NotAKnight, result);
    }

    [Fact]
    public void Execute_ReturnsNotRetained_BeforeCheckingFavour()
    {
        var rig = new Rig();
        rig.StandingLadder.Place("hero", Dignity.Knight, 0f);

        var result = rig.MakePromise.Execute("hero", "clan", "patron", "enemy", "war-1", 14f);

        Assert.Equal(PromiseResult.NotRetained, result);
    }

    [Fact]
    public void Execute_ReturnsAlreadyPromised_WhenTheHeroHasAnOpenPromise()
    {
        var rig = new Rig();
        ArrangeKnightWithPatron(rig, favour: 100);
        rig.World.PromisableBaronies[("patron", "other-enemy")] = "barony-2";
        rig.MakePromise.Execute("hero", "clan", "patron", "enemy", "war-1", 14f);
        rig.Favour.Set("hero", "patron", 100);

        var result = rig.MakePromise.Execute("hero", "clan", "patron", "other-enemy", "war-2", 20f);

        Assert.Equal(PromiseResult.AlreadyPromised, result);
        Assert.Single(rig.Promises.GetAll());
        Assert.Equal(100, rig.Favour.FavourWith("hero", "patron"));
    }

    [Fact]
    public void Execute_Promises_WhenTheHerosEarlierPromiseIsSettled()
    {
        var rig = new Rig();
        ArrangeKnightWithPatron(rig, favour: 100);
        rig.Promises.Save(new Promise("war-0:hero", "patron", "hero", "clan", "barony-0", "war-0", 1f, PromiseStatus.Broken));

        var result = rig.MakePromise.Execute("hero", "clan", "patron", "enemy", "war-1", 14f);

        Assert.Equal(PromiseResult.Promised, result);
    }

    [Fact]
    public void Execute_Promises_WhenOnlyAnotherHeroHasAnOpenPromise()
    {
        var rig = new Rig();
        ArrangeKnightWithPatron(rig, favour: 100);
        rig.Promises.Save(new Promise("war-0:rival", "patron", "rival", "clan", "barony-0", "war-0", 1f));

        var result = rig.MakePromise.Execute("hero", "clan", "patron", "enemy", "war-1", 14f);

        Assert.Equal(PromiseResult.Promised, result);
    }

    [Fact]
    public void Execute_ReturnsFavourTooLow_BeforeCheckingForAnOpenPromise()
    {
        var rig = new Rig();
        ArrangeKnightWithPatron(rig, favour: 10);
        rig.Promises.Save(new Promise("war-0:hero", "patron", "hero", "clan", "barony-0", "war-0", 1f));

        var result = rig.MakePromise.Execute("hero", "clan", "patron", "enemy", "war-1", 14f);

        Assert.Equal(PromiseResult.FavourTooLow, result);
    }

    [Fact]
    public void Execute_ReturnsNothingToPromise_WhenThePatronHasNoBaronyToAward()
    {
        var rig = new Rig();
        ArrangeKnightWithPatron(rig, favour: 100);
        rig.World.PromisableBaronies.Clear();

        var result = rig.MakePromise.Execute("hero", "clan", "patron", "enemy", "war-1", 14f);

        Assert.Equal(PromiseResult.NothingToPromise, result);
        Assert.Empty(rig.Promises.GetAll());
        Assert.Equal(100, rig.Favour.FavourWith("hero", "patron"));
    }

    [Fact]
    public void Execute_ReturnsAlreadyPromised_BeforeLookingForABarony()
    {
        var rig = new Rig();
        ArrangeKnightWithPatron(rig, favour: 100);
        rig.Promises.Save(new Promise("war-0:hero", "patron", "hero", "clan", "barony-0", "war-0", 1f));
        rig.World.PromisableBaronies.Clear();

        var result = rig.MakePromise.Execute("hero", "clan", "patron", "enemy", "war-1", 14f);

        Assert.Equal(PromiseResult.AlreadyPromised, result);
    }

    [Fact]
    public void Execute_RemembersTheFavourSpentOnThePromise()
    {
        var rig = new Rig();
        ArrangeKnightWithPatron(rig, favour: 80);

        rig.MakePromise.Execute("hero", "clan", "patron", "enemy", "war-1", 14f);

        Assert.Equal(
            new FavourChange("hero", "patron", 80, 50, FavourCause.Promise, null, 14f),
            Assert.Single(rig.FavourHistory.Changes));
    }

    [Fact]
    public void Execute_ReturnsOutsideHisRealm_WhenTheEnemysBaronyLiesInAnotherRealm()
    {
        var rig = new Rig();
        ArrangeKnightWithPatron(rig, favour: 100);
        ArrangeRealms(rig, patronRealm: "scotland", seatRealm: "england");

        var result = rig.MakePromise.Execute("hero", "clan", "patron", "enemy", "war-1", 14f);

        Assert.Equal(PromiseResult.OutsideHisRealm, result);
        Assert.Empty(rig.Promises.GetAll());
        Assert.Equal(100, rig.Favour.FavourWith("hero", "patron"));
    }

    [Fact]
    public void Execute_ReturnsOutsideHisRealm_BeforeFavourIsWeighed()
    {
        var rig = new Rig();
        ArrangeKnightWithPatron(rig, favour: 10);
        ArrangeRealms(rig, patronRealm: "scotland", seatRealm: "england");

        var result = rig.MakePromise.Execute("hero", "clan", "patron", "enemy", "war-1", 14f);

        Assert.Equal(PromiseResult.OutsideHisRealm, result);
    }

    [Fact]
    public void Execute_Promises_WhenTheEnemysBaronyLiesInThePatronsOwnRealm()
    {
        var rig = new Rig();
        ArrangeKnightWithPatron(rig, favour: 100);
        ArrangeRealms(rig, patronRealm: "england", seatRealm: "england");

        var result = rig.MakePromise.Execute("hero", "clan", "patron", "enemy", "war-1", 14f);

        Assert.Equal(PromiseResult.Promised, result);
    }

    private static void ArrangeRealms(Rig rig, string patronRealm, string seatRealm)
    {
        rig.World.SeatHolders["barony-1"] = "enemy";
        rig.World.RealmByClan["patron"] = patronRealm;
        rig.World.RealmByClan["enemy"] = seatRealm;
    }

    private static void ArrangeKnightWithPatron(Rig rig, int favour)
    {
        new HouseBuilder(rig).House("clan", Dignity.Knight);
        rig.World.ClanByHero["hero"] = "clan";
        rig.StandingLadder.Place("hero", Dignity.Knight, 0f);
        new HouseBuilder(rig).Retain("clan", "patron");
        rig.Favour.Set("hero", "patron", favour);
        rig.World.PromisableBaronies[("patron", "enemy")] = "barony-1";
    }
}

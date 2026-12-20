using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Patronage;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Tests.Fakes;
using Bannerlord.Affinities.Tests.RetainingTests;
using Xunit;

namespace Bannerlord.Affinities.Tests.PatronageTests;

public class SettlePromisesUseCaseTests
{
    private static readonly string[] PatronWins = { "patron" };

    [Fact]
    public void Execute_KeepsThePromise_WhenThePatronWinsAndIsAGoodLord()
    {
        var rig = new Rig();
        ArrangePromise(rig);

        var settled = rig.SettlePromises.Execute("war-1", PatronWins, 30f, null);

        Assert.Equal(PromiseStatus.Kept, Assert.Single(settled).Status);
        Assert.Equal(PromiseStatus.Kept, Assert.Single(rig.Promises.GetAll()).Status);
    }

    [Fact]
    public void Execute_GrantsTheTitleAndRaisesTheHeroToBaron_WhenThePromiseIsKept()
    {
        var rig = new Rig();
        ArrangePromise(rig);

        rig.SettlePromises.Execute("war-1", PatronWins, 30f, null);

        Assert.Equal(("barony-1", "hero", 30f), Assert.Single(rig.World.Grants));
        Assert.Equal(Dignity.Baron, rig.StandingLadder.RankOf("hero"));
        Assert.Contains(rig.World.Proclamations, proclamation => proclamation == ("hero", Dignity.Knight, Dignity.Baron));
        Assert.Empty(rig.World.PromiseClaims);
    }

    [Fact]
    public void Execute_RaisesThePatronsGoodLordshipByFive_WhenThePromiseIsKept()
    {
        var rig = new Rig();
        ArrangePromise(rig);

        rig.SettlePromises.Execute("war-1", PatronWins, 30f, null);

        Assert.Equal(55, rig.GoodLordship.ScoreOf("patron"));
    }

    [Fact]
    public void Execute_KeepsThePromise_WhenThePatronsScoreIsExactlyForty()
    {
        var rig = new Rig();
        ArrangePromise(rig);
        rig.GoodLordshipLedger.Set("patron", 40);

        var settled = rig.SettlePromises.Execute("war-1", PatronWins, 30f, null);

        Assert.Equal(PromiseStatus.Kept, Assert.Single(settled).Status);
    }

    [Fact]
    public void Execute_BreaksThePromiseAndLeavesAClaim_WhenThePatronsScoreIsThirtyNine()
    {
        var rig = new Rig();
        ArrangePromise(rig);
        rig.GoodLordshipLedger.Set("patron", 39);

        var settled = rig.SettlePromises.Execute("war-1", PatronWins, 30f, null);

        Assert.Equal(PromiseStatus.Broken, Assert.Single(settled).Status);
        Assert.Equal(("barony-1", "clan", "hero"), Assert.Single(rig.World.PromiseClaims));
        Assert.Empty(rig.World.Grants);
        Assert.Equal(Dignity.Knight, rig.StandingLadder.RankOf("hero"));
    }

    [Fact]
    public void Execute_LowersThePatronsGoodLordshipByFifteen_WhenThePromiseIsBroken()
    {
        var rig = new Rig();
        ArrangePromise(rig);
        rig.GoodLordshipLedger.Set("patron", 39);

        rig.SettlePromises.Execute("war-1", PatronWins, 30f, null);

        Assert.Equal(24, rig.GoodLordship.ScoreOf("patron"));
    }

    [Fact]
    public void Execute_BreaksThePromiseAndLeavesAClaim_WhenTheTitleCannotBeGranted()
    {
        var rig = new Rig();
        ArrangePromise(rig);
        rig.World.UngrantableTitles.Add("barony-1");

        var settled = rig.SettlePromises.Execute("war-1", PatronWins, 30f, null);

        Assert.Equal(PromiseStatus.Broken, Assert.Single(settled).Status);
        Assert.Equal(("barony-1", "clan", "hero"), Assert.Single(rig.World.PromiseClaims));
        Assert.Empty(rig.World.Grants);
        Assert.Equal(35, rig.GoodLordship.ScoreOf("patron"));
        Assert.Equal(Dignity.Knight, rig.StandingLadder.RankOf("hero"));
    }

    [Fact]
    public void Execute_VoidsThePromiseWithNoClaimAndNoJudgement_WhenThePatronLoses()
    {
        var rig = new Rig();
        ArrangePromise(rig);

        var settled = rig.SettlePromises.Execute("war-1", new[] { "enemy" }, 30f, null);

        Assert.Equal(PromiseStatus.Void, Assert.Single(settled).Status);
        Assert.Empty(rig.World.Grants);
        Assert.Empty(rig.World.PromiseClaims);
        Assert.Equal(50, rig.GoodLordship.ScoreOf("patron"));
        Assert.Equal(Dignity.Knight, rig.StandingLadder.RankOf("hero"));
    }

    [Fact]
    public void Execute_VoidsThePromise_WhenTheWarEndedInAWhitePeace()
    {
        var rig = new Rig();
        ArrangePromise(rig);

        var settled = rig.SettlePromises.Execute("war-1", Array.Empty<string>(), 30f, null);

        Assert.Equal(PromiseStatus.Void, Assert.Single(settled).Status);
    }

    [Fact]
    public void Execute_VoidsEvenAPatronWhoWouldBreakHisWord_WhenHeLoses()
    {
        var rig = new Rig();
        ArrangePromise(rig);
        rig.GoodLordshipLedger.Set("patron", 10);

        var settled = rig.SettlePromises.Execute("war-1", new[] { "enemy" }, 30f, null);

        Assert.Equal(PromiseStatus.Void, Assert.Single(settled).Status);
        Assert.Empty(rig.World.PromiseClaims);
        Assert.Equal(10, rig.GoodLordship.ScoreOf("patron"));
    }

    [Fact]
    public void Execute_SettlesOnlyThePromisesOfThatWar()
    {
        var rig = new Rig();
        ArrangePromise(rig);
        rig.Promises.Save(new Promise("war-2:hero", "patron", "hero", "clan", "barony-2", "war-2", 6f));

        var settled = rig.SettlePromises.Execute("war-1", PatronWins, 30f, null);

        Assert.Equal("war-1:hero", Assert.Single(settled).Id);
        Assert.Equal(
            PromiseStatus.Open,
            rig.Promises.GetAll().Single(promise => promise.WarId == "war-2").Status);
        Assert.Single(rig.World.Grants);
    }

    [Theory]
    [InlineData(PromiseStatus.Kept)]
    [InlineData(PromiseStatus.Broken)]
    [InlineData(PromiseStatus.Void)]
    public void Execute_LeavesAnAlreadySettledPromiseAlone(PromiseStatus status)
    {
        var rig = new Rig();
        rig.Promises.Save(new Promise("war-1:hero", "patron", "hero", "clan", "barony-1", "war-1", 5f, status));

        var settled = rig.SettlePromises.Execute("war-1", PatronWins, 30f, null);

        Assert.Empty(settled);
        Assert.Equal(status, Assert.Single(rig.Promises.GetAll()).Status);
        Assert.Empty(rig.World.Grants);
        Assert.Empty(rig.World.PromiseClaims);
        Assert.Equal(50, rig.GoodLordship.ScoreOf("patron"));
    }

    [Fact]
    public void Execute_SettlesEachPromiseOnItsOwnPatronsSide_WhenSeveralPatronsFoughtTheWar()
    {
        var rig = new Rig();
        ArrangePromise(rig);
        rig.Promises.Save(new Promise("war-1:rival", "loser", "rival", "rival-clan", "barony-9", "war-1", 6f));
        rig.StandingLadder.Place("rival", Dignity.Knight, 0f);

        var settled = rig.SettlePromises.Execute("war-1", PatronWins, 30f, null);

        Assert.Equal(2, settled.Count);
        Assert.Equal(PromiseStatus.Kept, settled.Single(promise => promise.HeroId == "hero").Status);
        Assert.Equal(PromiseStatus.Void, settled.Single(promise => promise.HeroId == "rival").Status);
    }

    [Fact]
    public void Execute_ReturnsNothing_WhenNoPromiseWasMadeOnTheWar()
    {
        var rig = new Rig();

        var settled = rig.SettlePromises.Execute("war-1", PatronWins, 30f, null);

        Assert.Empty(settled);
    }

    [Fact]
    public void Execute_JudgesThePatronOncePerPromise_WhenHeBrokeTwoPromises()
    {
        var rig = new Rig();
        ArrangePromise(rig);
        rig.Promises.Save(new Promise("war-1:second", "patron", "second", "second-clan", "barony-2", "war-1", 6f));
        rig.World.UngrantableTitles.Add("barony-1");
        rig.World.UngrantableTitles.Add("barony-2");

        rig.SettlePromises.Execute("war-1", PatronWins, 30f, null);

        Assert.Equal(20, rig.GoodLordship.ScoreOf("patron"));
        Assert.Equal(2, rig.World.PromiseClaims.Count);
    }

    [Fact]
    public void Execute_KeepsThePromiseOfTheExemptHouse_HoweverLowItsNameForGoodLordship()
    {
        var rig = new Rig();
        ArrangePromise(rig);
        rig.GoodLordshipLedger.Set("patron", 0);

        var settled = rig.SettlePromises.Execute("war-1", PatronWins, 30f, "patron");

        Assert.Equal(PromiseStatus.Kept, Assert.Single(settled).Status);
        Assert.Equal(("barony-1", "hero", 30f), Assert.Single(rig.World.Grants));
        Assert.Equal(Dignity.Baron, rig.StandingLadder.RankOf("hero"));
        Assert.Equal(5, rig.GoodLordship.ScoreOf("patron"));
    }

    [Fact]
    public void Execute_BreaksThePromiseOfTheExemptHouse_WhenTheTitleCannotBeGranted()
    {
        var rig = new Rig();
        ArrangePromise(rig);
        rig.World.UngrantableTitles.Add("barony-1");

        var settled = rig.SettlePromises.Execute("war-1", PatronWins, 30f, "patron");

        Assert.Equal(PromiseStatus.Broken, Assert.Single(settled).Status);
        Assert.Equal(("barony-1", "clan", "hero"), Assert.Single(rig.World.PromiseClaims));
        Assert.Equal(35, rig.GoodLordship.ScoreOf("patron"));
    }

    [Fact]
    public void Execute_VoidsThePromiseOfTheExemptHouse_WhenItLosesTheWar()
    {
        var rig = new Rig();
        ArrangePromise(rig);

        var settled = rig.SettlePromises.Execute("war-1", new[] { "enemy" }, 30f, "patron");

        Assert.Equal(PromiseStatus.Void, Assert.Single(settled).Status);
        Assert.Empty(rig.World.Grants);
        Assert.Empty(rig.World.PromiseClaims);
        Assert.Equal(50, rig.GoodLordship.ScoreOf("patron"));
    }

    [Fact]
    public void Execute_StillBreaksTheWordOfAFaithlessLord_WhenAnotherHouseIsTheExemptOne()
    {
        var rig = new Rig();
        ArrangePromise(rig);
        rig.GoodLordshipLedger.Set("patron", 39);

        var settled = rig.SettlePromises.Execute("war-1", PatronWins, 30f, "player");

        Assert.Equal(PromiseStatus.Broken, Assert.Single(settled).Status);
    }

    [Fact]
    public void Execute_LeavesTheNewBaronInHisLordsLivery_WhenThePromiseIsKept()
    {
        var rig = new Rig();
        var houses = new HouseBuilder(rig);
        houses.House("patron", Dignity.Baron);
        houses.House("knight", Dignity.Knight);
        houses.Retain("knight", "patron");
        rig.Promises.Save(new Promise("war-1:knight-head", "patron", "knight-head", "knight", "barony-1", "war-1", 5f));

        rig.SettlePromises.Execute("war-1", PatronWins, 30f, "patron");

        Assert.Equal(Dignity.Baron, rig.DignityRoll.Of("knight"));
        Assert.Equal(new Indenture("knight", "patron", 1000, 0f), rig.Indentures.FindByRetainer("knight"));
    }

    [Fact]
    public void Execute_VoidsThePromiseAndJudgesNobody_WhenTheHeroIsDead()
    {
        var rig = new Rig();
        ArrangePromise(rig);
        rig.World.DeadHeroes.Add("hero");

        var settled = rig.SettlePromises.Execute("war-1", PatronWins, 30f, null);

        Assert.Equal(PromiseStatus.Void, Assert.Single(settled).Status);
        Assert.Empty(rig.World.PromiseClaims);
        Assert.Empty(rig.World.Grants);
        Assert.Empty(rig.World.Proclamations);
        Assert.Equal(50, rig.GoodLordship.ScoreOf("patron"));
    }

    [Fact]
    public void Execute_KeepsThePromise_WhenAHouseThatWasBeatenStillHoldsTheSeat()
    {
        var rig = new Rig();
        ArrangePromise(rig);
        rig.World.SeatHolders["barony-1"] = "enemy";

        var settled = rig.SettlePromises.Execute("war-1", PatronWins, 30f, null, new[] { "enemy" });

        Assert.Equal(PromiseStatus.Kept, Assert.Single(settled).Status);
        Assert.Equal(("barony-1", "hero", 30f), Assert.Single(rig.World.Grants));
    }

    [Fact]
    public void Execute_KeepsThePromise_WhenThePatronHoldsTheSeatHimself()
    {
        var rig = new Rig();
        ArrangePromise(rig);
        rig.World.SeatHolders["barony-1"] = "patron";

        var settled = rig.SettlePromises.Execute("war-1", PatronWins, 30f, null, new[] { "enemy" });

        Assert.Equal(PromiseStatus.Kept, Assert.Single(settled).Status);
    }

    [Fact]
    public void Execute_VoidsThePromiseAndJudgesNobody_WhenAThirdHouseHoldsTheSeat()
    {
        var rig = new Rig();
        ArrangePromise(rig);
        rig.World.SeatHolders["barony-1"] = "stranger";

        var settled = rig.SettlePromises.Execute("war-1", PatronWins, 30f, null, new[] { "enemy" });

        Assert.Equal(PromiseStatus.Void, Assert.Single(settled).Status);
        Assert.Empty(rig.World.PromiseClaims);
        Assert.Empty(rig.World.Grants);
        Assert.Equal(Dignity.Knight, rig.StandingLadder.RankOf("hero"));
        Assert.Equal(50, rig.GoodLordship.ScoreOf("patron"));
    }

    [Fact]
    public void Execute_VoidsThePromise_WhenNobodyHoldsTheSeat()
    {
        var rig = new Rig();
        ArrangePromise(rig);

        var settled = rig.SettlePromises.Execute("war-1", PatronWins, 30f, null, new[] { "enemy" });

        Assert.Equal(PromiseStatus.Void, Assert.Single(settled).Status);
        Assert.Empty(rig.World.PromiseClaims);
        Assert.Empty(rig.World.Grants);
    }

    [Fact]
    public void Execute_VoidsThePromiseOfTheExemptHouseToo_WhenAThirdHouseHoldsTheSeat()
    {
        var rig = new Rig();
        ArrangePromise(rig);
        rig.World.SeatHolders["barony-1"] = "stranger";

        var settled = rig.SettlePromises.Execute("war-1", PatronWins, 30f, "patron", new[] { "enemy" });

        Assert.Equal(PromiseStatus.Void, Assert.Single(settled).Status);
        Assert.Empty(rig.World.PromiseClaims);
        Assert.Equal(50, rig.GoodLordship.ScoreOf("patron"));
    }

    [Fact]
    public void Execute_VoidsTheWordOfAFaithlessLordUnjudged_WhenAThirdHouseHoldsTheSeat()
    {
        var rig = new Rig();
        ArrangePromise(rig);
        rig.GoodLordshipLedger.Set("patron", 39);
        rig.World.SeatHolders["barony-1"] = "stranger";

        var settled = rig.SettlePromises.Execute("war-1", PatronWins, 30f, null, new[] { "enemy" });

        Assert.Equal(PromiseStatus.Void, Assert.Single(settled).Status);
        Assert.Empty(rig.World.PromiseClaims);
        Assert.Equal(39, rig.GoodLordship.ScoreOf("patron"));
    }

    [Fact]
    public void Execute_StillBreaksTheWordOfAFaithlessLord_WhenTheSeatIsHisToGive()
    {
        var rig = new Rig();
        ArrangePromise(rig);
        rig.GoodLordshipLedger.Set("patron", 39);
        rig.World.SeatHolders["barony-1"] = "enemy";

        var settled = rig.SettlePromises.Execute("war-1", PatronWins, 30f, null, new[] { "enemy" });

        Assert.Equal(PromiseStatus.Broken, Assert.Single(settled).Status);
        Assert.Equal(("barony-1", "clan", "hero"), Assert.Single(rig.World.PromiseClaims));
        Assert.Equal(24, rig.GoodLordship.ScoreOf("patron"));
    }

    [Fact]
    public void Execute_DoesNotAskWhoHoldsTheSeat_WhenTheLosersAreNotTold()
    {
        var rig = new Rig();
        ArrangePromise(rig);
        rig.World.SeatHolders["barony-1"] = "stranger";

        var settled = rig.SettlePromises.Execute("war-1", PatronWins, 30f, null);

        Assert.Equal(PromiseStatus.Kept, Assert.Single(settled).Status);
    }

    [Fact]
    public void Execute_VoidsThePromise_WhenTheBaronyLiesOutsideThePatronsRealm()
    {
        var rig = new Rig();
        ArrangePromise(rig);
        rig.World.SeatHolders["barony-1"] = "enemy";
        rig.World.RealmByClan["patron"] = "scotland";
        rig.World.RealmByClan["enemy"] = "england";

        var settled = rig.SettlePromises.Execute("war-1", PatronWins, 30f, "patron");

        Assert.Equal(PromiseStatus.Void, Assert.Single(settled).Status);
        Assert.Empty(rig.World.Grants);
        Assert.Empty(rig.World.PromiseClaims);
        Assert.Equal(Dignity.Knight, rig.StandingLadder.RankOf("hero"));
        Assert.Null(rig.GoodLordshipLedger.Find("patron"));
    }

    [Fact]
    public void Execute_VoidsThePromiseAndJudgesNobody_WhenTheHouseIsSwornToAnotherRealm()
    {
        var rig = new Rig();
        ArrangePromise(rig);
        rig.World.RealmByClan["patron"] = "scotland";
        rig.World.RealmByClan["clan"] = "england";

        var settled = rig.SettlePromises.Execute("war-1", PatronWins, 30f, "patron");

        Assert.Equal(PromiseStatus.Void, Assert.Single(settled).Status);
        Assert.Empty(rig.World.Grants);
        Assert.Empty(rig.World.PromiseClaims);
        Assert.Equal(Dignity.Knight, rig.StandingLadder.RankOf("hero"));
        Assert.Null(rig.GoodLordshipLedger.Find("patron"));
    }

    [Fact]
    public void Execute_KeepsThePromise_WhenTheHouseOnlyServesAnotherRealmForPay()
    {
        var rig = new Rig();
        ArrangePromise(rig);
        rig.World.RealmByClan["patron"] = "scotland";
        rig.World.RealmByClan["clan"] = "england";
        rig.World.Mercenaries.Add("clan");

        var settled = rig.SettlePromises.Execute("war-1", PatronWins, 30f, "patron");

        Assert.Equal(PromiseStatus.Kept, Assert.Single(settled).Status);
        Assert.Equal(("barony-1", "hero", 30f), Assert.Single(rig.World.Grants));
    }

    [Fact]
    public void Execute_VoidsThePromiseAndJudgesNobody_WhenTheHouseHasFallen()
    {
        var rig = new Rig();
        ArrangePromise(rig);
        rig.World.FallenHouses.Add("clan");

        var settled = rig.SettlePromises.Execute("war-1", PatronWins, 30f, null);

        Assert.Equal(PromiseStatus.Void, Assert.Single(settled).Status);
        Assert.Empty(rig.World.Grants);
        Assert.Empty(rig.World.PromiseClaims);
        Assert.Equal(50, rig.GoodLordship.ScoreOf("patron"));
    }

    private static void ArrangePromise(Rig rig)
    {
        rig.StandingLadder.Place("hero", Dignity.Knight, 0f);
        rig.Promises.Save(new Promise("war-1:hero", "patron", "hero", "clan", "barony-1", "war-1", 5f));
    }
}

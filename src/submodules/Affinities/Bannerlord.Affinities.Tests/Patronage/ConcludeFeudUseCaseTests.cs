using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Patronage;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.PatronageTests;

public class ConcludeFeudUseCaseTests
{
    private static readonly string[] Winners = { "patron", "ally" };
    private static readonly string[] Losers = { "enemy" };

    [Fact]
    public void Execute_RaisesEachWinnersGoodLordshipByTen()
    {
        var rig = new Rig();

        Conclude(rig).Execute("war-1", Winners, Losers, 30f, null);

        Assert.Equal(60, rig.GoodLordship.ScoreOf("patron"));
        Assert.Equal(60, rig.GoodLordship.ScoreOf("ally"));
    }

    [Fact]
    public void Execute_LowersEachLosersGoodLordshipByTen()
    {
        var rig = new Rig();

        Conclude(rig).Execute("war-1", Winners, new[] { "enemy", "other" }, 30f, null);

        Assert.Equal(40, rig.GoodLordship.ScoreOf("enemy"));
        Assert.Equal(40, rig.GoodLordship.ScoreOf("other"));
    }

    [Fact]
    public void Execute_CapsAWinnersGoodLordshipAtOneHundred()
    {
        var rig = new Rig();
        rig.GoodLordshipLedger.Set("patron", 95);

        Conclude(rig).Execute("war-1", Winners, Losers, 30f, null);

        Assert.Equal(100, rig.GoodLordship.ScoreOf("patron"));
    }

    [Fact]
    public void Execute_NeverLowersALosersGoodLordshipBelowZero()
    {
        var rig = new Rig();
        rig.GoodLordshipLedger.Set("enemy", 4);

        Conclude(rig).Execute("war-1", Winners, Losers, 30f, null);

        Assert.Equal(0, rig.GoodLordship.ScoreOf("enemy"));
    }

    [Fact]
    public void Execute_JudgesNobody_WhenTheWarEndedInAWhitePeace()
    {
        var rig = new Rig();
        rig.GoodLordshipLedger.Set("patron", 70);

        Conclude(rig).Execute("war-1", Array.Empty<string>(), Array.Empty<string>(), 30f, null);

        Assert.Equal(70, rig.GoodLordship.ScoreOf("patron"));
        Assert.Null(rig.GoodLordshipLedger.Find("enemy"));
    }

    [Fact]
    public void Execute_VoidsEveryOpenPromiseOfTheWar_WhenTheWarEndedInAWhitePeace()
    {
        var rig = new Rig();
        ArrangePromise(rig, "war-1:hero", "patron", "hero", "war-1");
        ArrangePromise(rig, "war-1:other", "ally", "other", "war-1");

        var settled = Conclude(rig).Execute("war-1", Array.Empty<string>(), Array.Empty<string>(), 30f, null);

        Assert.Equal(2, settled.Count);
        Assert.All(settled, promise => Assert.Equal(PromiseStatus.Void, promise.Status));
        Assert.Empty(rig.World.Grants);
        Assert.Empty(rig.World.PromiseClaims);
    }

    [Fact]
    public void Execute_LeavesThePromisesOfAnotherWarUntouched()
    {
        var rig = new Rig();
        ArrangePromise(rig, "war-1:hero", "patron", "hero", "war-1");
        ArrangePromise(rig, "war-2:hero", "patron", "hero", "war-2");

        var settled = Conclude(rig).Execute("war-1", Array.Empty<string>(), Array.Empty<string>(), 30f, null);

        Assert.Equal("war-1:hero", Assert.Single(settled).Id);
        Assert.Equal(
            PromiseStatus.Open,
            rig.Promises.GetAll().Single(promise => promise.WarId == "war-2").Status);
    }

    [Fact]
    public void Execute_VoidsThePromiseOfALosingPatron_WithoutAClaim()
    {
        var rig = new Rig();
        ArrangePromise(rig, "war-1:hero", "enemy", "hero", "war-1");

        var settled = Conclude(rig).Execute("war-1", Winners, Losers, 30f, null);

        Assert.Equal(PromiseStatus.Void, Assert.Single(settled).Status);
        Assert.Empty(rig.World.PromiseClaims);
        Assert.Equal(40, rig.GoodLordship.ScoreOf("enemy"));
    }

    [Fact]
    public void Execute_KeepsThePromise_WhenTheWarWonBonusLiftsThePatronToTheThreshold()
    {
        var rig = new Rig();
        ArrangePromise(rig, "war-1:hero", "patron", "hero", "war-1");
        rig.GoodLordshipLedger.Set("patron", 30);

        var settled = Conclude(rig).Execute("war-1", Winners, Losers, 30f, null);

        Assert.Equal(PromiseStatus.Kept, Assert.Single(settled).Status);
        Assert.Single(rig.World.Grants);
        Assert.Empty(rig.World.PromiseClaims);
        Assert.Equal(45, rig.GoodLordship.ScoreOf("patron"));
    }

    [Fact]
    public void Execute_KeepsThePromise_WhenThePatronWasOnePointBelowTheThreshold()
    {
        var rig = new Rig();
        ArrangePromise(rig, "war-1:hero", "patron", "hero", "war-1");
        rig.GoodLordshipLedger.Set("patron", 39);

        var settled = Conclude(rig).Execute("war-1", Winners, Losers, 30f, null);

        Assert.Equal(PromiseStatus.Kept, Assert.Single(settled).Status);
        Assert.Equal(54, rig.GoodLordship.ScoreOf("patron"));
    }

    [Fact]
    public void Execute_BreaksThePromise_WhenThePatronStaysBelowTheThresholdEvenWithTheBonus()
    {
        var rig = new Rig();
        ArrangePromise(rig, "war-1:hero", "patron", "hero", "war-1");
        rig.GoodLordshipLedger.Set("patron", 29);

        var settled = Conclude(rig).Execute("war-1", Winners, Losers, 30f, null);

        Assert.Equal(PromiseStatus.Broken, Assert.Single(settled).Status);
        Assert.Equal(("barony-1", "clan", "hero"), Assert.Single(rig.World.PromiseClaims));
        Assert.Empty(rig.World.Grants);
        Assert.Equal(24, rig.GoodLordship.ScoreOf("patron"));
    }

    [Fact]
    public void Execute_ReturnsNothing_WhenNoPromiseWasMadeOnTheWar()
    {
        var rig = new Rig();

        var settled = Conclude(rig).Execute("war-1", Winners, Losers, 30f, null);

        Assert.Empty(settled);
    }

    [Fact]
    public void Execute_KeepsThePromiseOfTheExemptHouse_HoweverLowItsNameForGoodLordship()
    {
        var rig = new Rig();
        ArrangePromise(rig, "war-1:hero", "patron", "hero", "war-1");
        rig.GoodLordshipLedger.Set("patron", 0);

        var settled = Conclude(rig).Execute("war-1", Winners, Losers, 30f, "patron");

        Assert.Equal(PromiseStatus.Kept, Assert.Single(settled).Status);
        Assert.Single(rig.World.Grants);
        Assert.Equal(15, rig.GoodLordship.ScoreOf("patron"));
    }

    [Fact]
    public void Execute_VoidsThePromise_WhenTheSeatIsHeldByAHouseThatWasNotBeatenInTheWar()
    {
        var rig = new Rig();
        ArrangePromise(rig, "war-1:hero", "patron", "hero", "war-1");
        rig.World.SeatHolders["barony-1"] = "stranger";

        var settled = Conclude(rig).Execute("war-1", Winners, Losers, 30f, null);

        Assert.Equal(PromiseStatus.Void, Assert.Single(settled).Status);
        Assert.Empty(rig.World.PromiseClaims);
        Assert.Empty(rig.World.Grants);
    }

    private static ConcludeFeudUseCase Conclude(Rig rig) => new(rig.GoodLordship, rig.SettlePromises);

    private static void ArrangePromise(Rig rig, string id, string patronClanId, string heroId, string warId)
    {
        rig.StandingLadder.Place(heroId, Dignity.Knight, 0f);
        rig.Promises.Save(new Promise(id, patronClanId, heroId, "clan", "barony-1", warId, 5f));
        rig.World.SeatHolders["barony-1"] = "enemy";
    }
}

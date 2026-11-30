using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.RetainingTests;

public class GoodLordshipTests
{
    [Fact]
    public void ScoreOf_IsFifty_WhenTheLordHasNeverBeenJudged()
    {
        var rig = new Rig();

        int score = rig.GoodLordship.ScoreOf("lord");

        Assert.Equal(50, score);
    }

    [Fact]
    public void ScoreOf_ReturnsTheStoredScore_WhenTheLordHasBeenJudged()
    {
        var rig = new Rig();
        rig.GoodLordshipLedger.Set("lord", 73);

        int score = rig.GoodLordship.ScoreOf("lord");

        Assert.Equal(73, score);
    }

    [Fact]
    public void ScoreOf_UsesTheConfiguredStart_WhenTheLordHasNeverBeenJudged()
    {
        var rig = new Rig();
        var goodLordship = new GoodLordship(rig.GoodLordshipLedger, new RetainingRules(StartingGoodLordship: 70));

        int score = goodLordship.ScoreOf("lord");

        Assert.Equal(70, score);
    }

    [Theory]
    [InlineData(LordshipEvent.BattleWon, 52)]
    [InlineData(LordshipEvent.BattleLost, 48)]
    [InlineData(LordshipEvent.WarWon, 60)]
    [InlineData(LordshipEvent.WarLost, 40)]
    [InlineData(LordshipEvent.PromiseKept, 55)]
    [InlineData(LordshipEvent.PromiseBroken, 35)]
    [InlineData(LordshipEvent.RetainerRewarded, 53)]
    [InlineData(LordshipEvent.RetainerDismissed, 45)]
    [InlineData(LordshipEvent.Captured, 45)]
    [InlineData(LordshipEvent.SeatWon, 54)]
    [InlineData(LordshipEvent.SeatLost, 46)]
    [InlineData(LordshipEvent.OfficeTakenBack, 46)]
    [InlineData(LordshipEvent.FeesUnpaid, 47)]
    public void Judge_ChangesTheScoreByTheEventsDelta_ForEveryEvent(LordshipEvent lordshipEvent, int expected)
    {
        var rig = new Rig();

        int score = rig.GoodLordship.Judge("lord", lordshipEvent);

        Assert.Equal(expected, score);
    }

    [Fact]
    public void Judge_StoresTheNewScore_InTheLedger()
    {
        var rig = new Rig();

        rig.GoodLordship.Judge("lord", LordshipEvent.WarWon);

        Assert.Equal(60, rig.GoodLordshipLedger.Find("lord"));
    }

    [Fact]
    public void Judge_BuildsOnThePreviousScore_WhenJudgedTwice()
    {
        var rig = new Rig();
        rig.GoodLordship.Judge("lord", LordshipEvent.WarWon);

        int score = rig.GoodLordship.Judge("lord", LordshipEvent.BattleLost);

        Assert.Equal(58, score);
    }

    [Fact]
    public void Judge_LeavesOtherLordsAlone()
    {
        var rig = new Rig();

        rig.GoodLordship.Judge("lord", LordshipEvent.WarWon);

        Assert.Equal(50, rig.GoodLordship.ScoreOf("other"));
    }

    [Theory]
    [InlineData(LordshipEvent.WarWon, 95)]
    [InlineData(LordshipEvent.WarWon, 100)]
    [InlineData(LordshipEvent.BattleWon, 99)]
    public void Judge_StopsAtOneHundred_WhenTheEventWouldGoOver(LordshipEvent lordshipEvent, int start)
    {
        var rig = new Rig();
        rig.GoodLordshipLedger.Set("lord", start);

        int score = rig.GoodLordship.Judge("lord", lordshipEvent);

        Assert.Equal(100, score);
    }

    [Theory]
    [InlineData(LordshipEvent.WarLost, 5)]
    [InlineData(LordshipEvent.WarLost, 0)]
    [InlineData(LordshipEvent.PromiseBroken, 14)]
    [InlineData(LordshipEvent.RetainerDismissed, 4)]
    public void Judge_StopsAtZero_WhenTheEventWouldGoUnder(LordshipEvent lordshipEvent, int start)
    {
        var rig = new Rig();
        rig.GoodLordshipLedger.Set("lord", start);

        int score = rig.GoodLordship.Judge("lord", lordshipEvent);

        Assert.Equal(0, score);
    }

    [Fact]
    public void Judge_ReachesExactlyTheBounds_WithoutClamping()
    {
        var rig = new Rig();
        rig.GoodLordshipLedger.Set("high", 98);
        rig.GoodLordshipLedger.Set("low", 2);

        int high = rig.GoodLordship.Judge("high", LordshipEvent.BattleWon);
        int low = rig.GoodLordship.Judge("low", LordshipEvent.BattleLost);

        Assert.Equal((100, 0), (high, low));
    }

    [Theory]
    [InlineData(LordshipEvent.Captured, 5, 0)]
    [InlineData(LordshipEvent.Captured, 3, 0)]
    [InlineData(LordshipEvent.SeatLost, 4, 0)]
    [InlineData(LordshipEvent.SeatLost, 1, 0)]
    [InlineData(LordshipEvent.SeatWon, 97, 100)]
    [InlineData(LordshipEvent.SeatWon, 100, 100)]
    public void Judge_StopsAtTheBounds_ForTheNewEvents(LordshipEvent lordshipEvent, int start, int expected)
    {
        var rig = new Rig();
        rig.GoodLordshipLedger.Set("lord", start);

        int score = rig.GoodLordship.Judge("lord", lordshipEvent);

        Assert.Equal(expected, score);
    }

    [Fact]
    public void Shift_MovesTheScoreByThePointsFromTheStart_WhenTheLordHasNeverBeenJudged()
    {
        var rig = new Rig();

        int score = rig.GoodLordship.Shift("lord", 7);

        Assert.Equal(57, score);
    }

    [Fact]
    public void Shift_MovesTheScoreDown_WhenThePointsAreNegative()
    {
        var rig = new Rig();
        rig.GoodLordshipLedger.Set("lord", 60);

        int score = rig.GoodLordship.Shift("lord", -1);

        Assert.Equal(59, score);
    }

    [Fact]
    public void Shift_StoresTheNewScore_InTheLedger()
    {
        var rig = new Rig();

        rig.GoodLordship.Shift("lord", -1);

        Assert.Equal(49, rig.GoodLordshipLedger.Find("lord"));
    }

    [Fact]
    public void Shift_StopsAtOneHundred_WhenThePointsWouldGoOver()
    {
        var rig = new Rig();
        rig.GoodLordshipLedger.Set("lord", 90);

        int score = rig.GoodLordship.Shift("lord", 500);

        Assert.Equal(100, score);
        Assert.Equal(100, rig.GoodLordshipLedger.Find("lord"));
    }

    [Fact]
    public void Shift_StopsAtZero_WhenThePointsWouldGoUnder()
    {
        var rig = new Rig();
        rig.GoodLordshipLedger.Set("lord", 10);

        int score = rig.GoodLordship.Shift("lord", -500);

        Assert.Equal(0, score);
        Assert.Equal(0, rig.GoodLordshipLedger.Find("lord"));
    }

    [Fact]
    public void Shift_StartsFromTheConfiguredStart_WhenTheLordHasNeverBeenJudged()
    {
        var rig = new Rig();
        var goodLordship = new GoodLordship(rig.GoodLordshipLedger, new RetainingRules(StartingGoodLordship: 70));

        int score = goodLordship.Shift("lord", 2);

        Assert.Equal(72, score);
    }

    [Fact]
    public void Judge_TakesTheConfiguredCost_WhenAnOfficeIsTakenBack()
    {
        var rig = new Rig();
        var goodLordship = new GoodLordship(rig.GoodLordshipLedger, new RetainingRules(OfficeTakenBackCost: 7));

        int score = goodLordship.Judge("lord", LordshipEvent.OfficeTakenBack);

        Assert.Equal(43, score);
    }

    [Fact]
    public void Judge_TakesTheConfiguredCost_WhenFeesGoUnpaid()
    {
        var rig = new Rig();
        var goodLordship = new GoodLordship(rig.GoodLordshipLedger, new RetainingRules(FeesUnpaidCost: 7));

        int score = goodLordship.Judge("lord", LordshipEvent.FeesUnpaid);

        Assert.Equal(43, score);
    }

    [Fact]
    public void Judge_ChangesNothing_WhenTheEventIsUnknown()
    {
        var rig = new Rig();

        int score = rig.GoodLordship.Judge("lord", (LordshipEvent)99);

        Assert.Equal(50, score);
    }
}

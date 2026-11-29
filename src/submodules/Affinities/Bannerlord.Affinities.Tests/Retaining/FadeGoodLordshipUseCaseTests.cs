using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.RetainingTests;

public class FadeGoodLordshipUseCaseTests
{
    private readonly Rig _rig = new();

    private FadeGoodLordshipUseCase Fade() => new(_rig.GoodLordship, _rig.RetainingRules);

    [Fact]
    public void Execute_LowersAScoreAboveTheStartByOne()
    {
        _rig.GoodLordshipLedger.Set("lord", 70);

        Fade().Execute(new[] { "lord" });

        Assert.Equal(69, _rig.GoodLordship.ScoreOf("lord"));
    }

    [Fact]
    public void Execute_RaisesAScoreBelowTheStartByOne()
    {
        _rig.GoodLordshipLedger.Set("lord", 20);

        Fade().Execute(new[] { "lord" });

        Assert.Equal(21, _rig.GoodLordship.ScoreOf("lord"));
    }

    [Fact]
    public void Execute_LeavesAScoreAtTheStartAlone_AndWritesNothingForIt()
    {
        _rig.GoodLordshipLedger.Set("lord", 50);
        int writes = _rig.GoodLordshipLedger.Writes;

        int faded = Fade().Execute(new[] { "lord", "unjudged" });

        Assert.Equal(0, faded);
        Assert.Equal(50, _rig.GoodLordship.ScoreOf("lord"));
        Assert.Equal(writes, _rig.GoodLordshipLedger.Writes);
        Assert.Null(_rig.GoodLordshipLedger.Find("unjudged"));
    }

    [Fact]
    public void Execute_ReturnsHowManyHousesMoved()
    {
        _rig.GoodLordshipLedger.Set("high", 80);
        _rig.GoodLordshipLedger.Set("low", 10);
        _rig.GoodLordshipLedger.Set("middle", 50);

        int faded = Fade().Execute(new[] { "high", "low", "middle", "unjudged" });

        Assert.Equal(2, faded);
    }

    [Fact]
    public void Execute_LeavesHousesNotInTheListUntouched()
    {
        _rig.GoodLordshipLedger.Set("listed", 80);
        _rig.GoodLordshipLedger.Set("other", 80);

        Fade().Execute(new[] { "listed" });

        Assert.Equal(80, _rig.GoodLordship.ScoreOf("other"));
    }

    [Fact]
    public void Execute_ReturnsZeroAndChangesNothing_WhenNoHousesAreGiven()
    {
        _rig.GoodLordshipLedger.Set("lord", 80);

        int faded = Fade().Execute(Array.Empty<string>());

        Assert.Equal(0, faded);
        Assert.Equal(80, _rig.GoodLordship.ScoreOf("lord"));
    }

    [Fact]
    public void Execute_MovesAScoreOneStepAtATimeToTheStart_AndStopsThere()
    {
        _rig.GoodLordshipLedger.Set("high", 53);
        _rig.GoodLordshipLedger.Set("low", 47);
        var fade = Fade();

        int first = fade.Execute(new[] { "high", "low" });
        fade.Execute(new[] { "high", "low" });
        int third = fade.Execute(new[] { "high", "low" });
        int fourth = fade.Execute(new[] { "high", "low" });

        Assert.Equal((2, 2, 0), (first, third, fourth));
        Assert.Equal((50, 50), (_rig.GoodLordship.ScoreOf("high"), _rig.GoodLordship.ScoreOf("low")));
    }

    [Fact]
    public void Execute_FadesTowardsTheConfiguredStart()
    {
        var rules = new RetainingRules(StartingGoodLordship: 70);
        var goodLordship = new GoodLordship(_rig.GoodLordshipLedger, rules);
        _rig.GoodLordshipLedger.Set("lord", 50);

        new FadeGoodLordshipUseCase(goodLordship, rules).Execute(new[] { "lord" });

        Assert.Equal(51, goodLordship.ScoreOf("lord"));
    }
}

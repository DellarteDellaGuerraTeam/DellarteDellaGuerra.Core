using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.RetainingTests;

public class ReviewAffinitiesUseCaseTests
{
    [Fact]
    public void Execute_EndsTheIndenture_WhenTheLordsScoreIsTwentyFour()
    {
        var rig = new Rig();
        new HouseBuilder(rig).Retain("retainer", "lord");
        rig.GoodLordshipLedger.Set("lord", 24);

        var ended = rig.ReviewAffinities.Execute(null);

        Assert.Equal("retainer", Assert.Single(ended).RetainerClanId);
        Assert.Null(rig.Affinity.LordOf("retainer"));
    }

    [Fact]
    public void Execute_KeepsTheIndenture_WhenTheLordsScoreIsTwentyFive()
    {
        var rig = new Rig();
        new HouseBuilder(rig).Retain("retainer", "lord");
        rig.GoodLordshipLedger.Set("lord", 25);

        var ended = rig.ReviewAffinities.Execute(null);

        Assert.Empty(ended);
        Assert.Equal("lord", rig.Affinity.LordOf("retainer"));
    }

    [Fact]
    public void Execute_KeepsTheIndenture_WhenTheLordHasNeverBeenJudged()
    {
        var rig = new Rig();
        new HouseBuilder(rig).Retain("retainer", "lord");

        var ended = rig.ReviewAffinities.Execute(null);

        Assert.Empty(ended);
    }

    [Fact]
    public void Execute_EndsEveryIndentureOfALordWhoHasFallen_AndNoOthers()
    {
        var rig = new Rig();
        var houses = new HouseBuilder(rig);
        houses.Retain("one", "fallen");
        houses.Retain("two", "fallen");
        houses.Retain("three", "good");
        rig.GoodLordshipLedger.Set("fallen", 10);

        var ended = rig.ReviewAffinities.Execute(null);

        Assert.Equal(new[] { "one", "two" }, ended.Select(indenture => indenture.RetainerClanId).OrderBy(id => id));
        Assert.Equal("good", rig.Affinity.LordOf("three"));
    }

    [Fact]
    public void Execute_LeavesTheExemptHouseBound_WhenItsLordHasFallen()
    {
        var rig = new Rig();
        var houses = new HouseBuilder(rig);
        houses.Retain("player", "fallen");
        houses.Retain("other", "fallen");
        rig.GoodLordshipLedger.Set("fallen", 0);

        var ended = rig.ReviewAffinities.Execute("player");

        Assert.Equal("other", Assert.Single(ended).RetainerClanId);
        Assert.Equal("fallen", rig.Affinity.LordOf("player"));
    }

    [Fact]
    public void Execute_ReturnsNothing_WhenNobodyIsRetained()
    {
        var rig = new Rig();

        var ended = rig.ReviewAffinities.Execute(null);

        Assert.Empty(ended);
    }

    [Fact]
    public void Execute_JudgesNobody_WhenARetainerLeaves()
    {
        var rig = new Rig();
        new HouseBuilder(rig).Retain("retainer", "lord");
        rig.GoodLordshipLedger.Set("lord", 10);

        rig.ReviewAffinities.Execute(null);

        Assert.Equal(10, rig.GoodLordship.ScoreOf("lord"));
    }
}

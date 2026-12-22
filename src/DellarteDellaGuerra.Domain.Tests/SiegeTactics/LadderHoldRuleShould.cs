using DellarteDellaGuerra.Domain.SiegeTactics;

namespace DellarteDellaGuerra.Domain.Tests.SiegeTactics;

public class LadderHoldRuleShould
{
    private readonly LadderHoldRule _ladderHoldRule = new();

    [Fact]
    public void HoldTheLaddersWhileARamIsOnItsWay()
    {
        Assert.False(_ladderHoldRule.AreLaddersReleased(wereReleased: false, ramsOnTheirWay: 1, isALadderOrdered: false, breaches: 1));
    }

    [Fact]
    public void ReleaseTheLaddersOnceNoRamIsOnItsWay()
    {
        Assert.True(_ladderHoldRule.AreLaddersReleased(wereReleased: false, ramsOnTheirWay: 0, isALadderOrdered: false, breaches: 0));
    }

    [Fact]
    public void ReleaseTheLaddersWhenThePlayerOrdersOne()
    {
        Assert.True(_ladderHoldRule.AreLaddersReleased(wereReleased: false, ramsOnTheirWay: 1, isALadderOrdered: true, breaches: 0));
    }

    [Fact]
    public void ReleaseTheLaddersOnceTwoBreachesAreOpen()
    {
        Assert.True(_ladderHoldRule.AreLaddersReleased(wereReleased: false, ramsOnTheirWay: 1, isALadderOrdered: false, breaches: 2));
    }

    [Fact]
    public void KeepTheLaddersReleasedForGood()
    {
        Assert.True(_ladderHoldRule.AreLaddersReleased(wereReleased: true, ramsOnTheirWay: 1, isALadderOrdered: false, breaches: 0));
    }
}

using DellarteDellaGuerra.Domain.SiegeTactics;

namespace DellarteDellaGuerra.Domain.Tests.SiegeTactics;

public class StarvedLadderLaneRuleShould
{
    private readonly StarvedLadderLaneRule _starvedLadderLaneRule = new();

    [Fact]
    public void EvenOutAStarvedLadderLane()
    {
        Assert.Equal(286, _starvedLadderLaneRule.MenToHandOver(starvedCount: 3, crowdedCount: 576));
    }

    [Fact]
    public void LeaveTwoRoughlyEvenLanes()
    {
        Assert.Equal(0, _starvedLadderLaneRule.MenToHandOver(starvedCount: 220, crowdedCount: 300));
    }

    [Fact]
    public void LeaveASmallArmyWhoseGapIsNotWorthTheWalk()
    {
        Assert.Equal(0, _starvedLadderLaneRule.MenToHandOver(starvedCount: 2, crowdedCount: 30));
    }
}

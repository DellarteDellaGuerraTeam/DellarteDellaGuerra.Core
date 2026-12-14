using DellarteDellaGuerra.Domain.SiegeTactics;

namespace DellarteDellaGuerra.Domain.Tests.SiegeTactics;

public class DefenderMopUpRuleShould
{
    private readonly DefenderMopUpRule _defenderMopUpRule = new();

    [Fact]
    public void FindTheSiegeLostWithAFewStragglersAgainstAFarLargerArmy()
    {
        // Coventry, t1578.
        Assert.True(_defenderMopUpRule.IsLost(defendersActive: 2, defendersToSpawn: 0, defendersFleeing: 1, attackersActive: 143));
    }

    [Fact]
    public void FindTheSiegeLostWhenEveryDefenderIsFleeing()
    {
        Assert.True(_defenderMopUpRule.IsLost(defendersActive: 30, defendersToSpawn: 0, defendersFleeing: 30, attackersActive: 40));
    }

    [Fact]
    public void KeepFightingWhileDefendersAreLeftToSpawn()
    {
        Assert.False(_defenderMopUpRule.IsLost(defendersActive: 2, defendersToSpawn: 50, defendersFleeing: 2, attackersActive: 143));
    }

    [Fact]
    public void KeepFightingWhenTheStragglersFaceAnArmyOfLikeSize()
    {
        Assert.False(_defenderMopUpRule.IsLost(defendersActive: 5, defendersToSpawn: 0, defendersFleeing: 0, attackersActive: 49));
    }

    [Fact]
    public void KeepFightingWhileMoreThanAHandfulStandAndFight()
    {
        Assert.False(_defenderMopUpRule.IsLost(defendersActive: 6, defendersToSpawn: 0, defendersFleeing: 5, attackersActive: 300));
    }

    [Fact]
    public void LeaveAnEmptySideToTheGame()
    {
        Assert.False(_defenderMopUpRule.IsLost(defendersActive: 0, defendersToSpawn: 0, defendersFleeing: 0, attackersActive: 143));
    }

    [Fact]
    public void GiveTheAttackersThirtySecondsFirst()
    {
        Assert.False(_defenderMopUpRule.ShouldMopUp(29f));
        Assert.True(_defenderMopUpRule.ShouldMopUp(30f));
    }
}

using DellarteDellaGuerra.Domain.SiegeTactics;

namespace DellarteDellaGuerra.Domain.Tests.SiegeTactics;

public class StormTargetRuleShould
{
    private readonly StormTargetRule _stormTargetRule = new();

    [Fact]
    public void PassOverTheNearestWhenNoPathReachesIt()
    {
        Assert.Equal(1, _stormTargetRule.Choose(men: new[] { 40, 58 }, metresFromLadders: new[] { 5f, 30f },
            reachable: new[] { false, true }));
    }

    [Fact]
    public void PreferARealFormationToANearerStraggler()
    {
        Assert.Equal(1, _stormTargetRule.Choose(men: new[] { 1, 58 }, metresFromLadders: new[] { 5f, 30f },
            reachable: new[] { true, true }));
    }

    [Fact]
    public void ChargeAReachableStragglerWhenNothingElseCanBeReached()
    {
        Assert.Equal(0, _stormTargetRule.Choose(men: new[] { 1, 58 }, metresFromLadders: new[] { 5f, 30f },
            reachable: new[] { true, false }));
    }

    [Fact]
    public void FallBackToTheNearestWhenNothingCanBeReached()
    {
        Assert.Equal(0, _stormTargetRule.Choose(men: new[] { 1, 58 }, metresFromLadders: new[] { 5f, 30f },
            reachable: new[] { false, false }));
    }

    [Fact]
    public void ChooseNothingWhenNoEnemyIsLeft()
    {
        Assert.Equal(-1, _stormTargetRule.Choose(men: new int[0], metresFromLadders: new float[0], reachable: new bool[0]));
    }
}

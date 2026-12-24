using DellarteDellaGuerra.Domain.Cavalry;

namespace DellarteDellaGuerra.Domain.Tests.Cavalry;

public class EnemyStrengthTests
{
    [Fact]
    public void AnEnemyNotYetSeenIsNotBroken()
    {
        Assert.False(new EnemyStrength().IsBroken);
    }

    [Fact]
    public void AnEnemyStillFightingIsNotBroken()
    {
        var enemy = new EnemyStrength();

        enemy.Observe(150);
        enemy.Observe(30);

        Assert.False(enemy.IsBroken);
    }

    [Fact]
    public void AnEnemyDownToAFewFightersIsBroken()
    {
        var enemy = new EnemyStrength();

        enemy.Observe(150);
        enemy.Observe(22);

        Assert.True(enemy.IsBroken);
    }

    [Fact]
    public void ReinforcementsRaiseTheStrengthItIsMeasuredAgainst()
    {
        var enemy = new EnemyStrength();

        enemy.Observe(100);
        enemy.Observe(200);
        enemy.Observe(25);

        Assert.True(enemy.IsBroken);
    }
}

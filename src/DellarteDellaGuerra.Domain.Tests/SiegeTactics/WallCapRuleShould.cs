using DellarteDellaGuerra.Domain.SiegeTactics;

namespace DellarteDellaGuerra.Domain.Tests.SiegeTactics;

public class WallCapRuleShould
{
    private readonly WallCapRule _wallCapRule = new();

    [Fact]
    public void LetMenClimbBelowTheCap()
    {
        Assert.True(_wallCapRule.MayClimb(attackersOnTheWall: 14, attackerCap: 15));
    }

    [Fact]
    public void StopTheClimbOnceTheCapStandsOnTheWall()
    {
        Assert.False(_wallCapRule.MayClimb(attackersOnTheWall: 15, attackerCap: 15));
    }

    [Fact]
    public void LetEveryoneClimbWithoutACap()
    {
        Assert.True(_wallCapRule.MayClimb(attackersOnTheWall: 200, attackerCap: 0));
    }

    [Fact]
    public void HoldBackTheDefendersBeyondTheCapBeforeTheLaneIsAttacked()
    {
        Assert.Equal(105, _wallCapRule.DefendersToHoldBack(freeDefenders: 120, onTheWallOrClimbing: 0, defenderCap: 15, laneIsUnderAttack: false));
    }

    [Fact]
    public void HoldBackNoOneWhileTheWallIsShortOfTheCap()
    {
        Assert.Equal(0, _wallCapRule.DefendersToHoldBack(freeDefenders: 30, onTheWallOrClimbing: 8, defenderCap: 15, laneIsUnderAttack: true));
    }

    [Fact]
    public void HoldBackNewcomersOnceTheWallHasItsCap()
    {
        Assert.Equal(5, _wallCapRule.DefendersToHoldBack(freeDefenders: 20, onTheWallOrClimbing: 15, defenderCap: 15, laneIsUnderAttack: true));
    }

    [Fact]
    public void LetGoAManForEachMissingOnTheWall()
    {
        Assert.Equal(15, _wallCapRule.DefendersToLetGo(onTheWallOrClimbing: 0, heldBack: 47, defenderCap: 15, laneIsUnderAttack: true));
    }

    [Fact]
    public void KeepTheReserveWhileTheWallHasItsCap()
    {
        Assert.Equal(0, _wallCapRule.DefendersToLetGo(onTheWallOrClimbing: 15, heldBack: 47, defenderCap: 15, laneIsUnderAttack: true));
    }

    [Fact]
    public void KeepTheReserveBeforeTheLaneIsAttacked()
    {
        Assert.Equal(0, _wallCapRule.DefendersToLetGo(onTheWallOrClimbing: 0, heldBack: 47, defenderCap: 15, laneIsUnderAttack: false));
    }

    [Fact]
    public void LetEveryoneGoWithoutACap()
    {
        Assert.Equal(47, _wallCapRule.DefendersToLetGo(onTheWallOrClimbing: 0, heldBack: 47, defenderCap: 0, laneIsUnderAttack: true));
    }
}

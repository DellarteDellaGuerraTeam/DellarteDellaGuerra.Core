using DellarteDellaGuerra.Domain.SiegeTactics;

namespace DellarteDellaGuerra.Domain.Tests.SiegeTactics;

public class WallCapRuleShould
{
    private readonly WallCapRule _wallCapRule = new();

    [Fact]
    public void CapACrampedWallBelowTheConfiguredCap()
    {
        Assert.Equal(14, _wallCapRule.CapForTheSpace(wallSquareMetres: 100f, configuredCap: 40, squareMetresPerMan: 3.5f));
    }

    [Fact]
    public void GiveMoreRoomPerManWithAHigherDensitySetting()
    {
        Assert.Equal(12, _wallCapRule.CapForTheSpace(wallSquareMetres: 100f, configuredCap: 40, squareMetresPerMan: 4f));
    }

    [Fact]
    public void KeepTheConfiguredCapOnAWideWall()
    {
        Assert.Equal(40, _wallCapRule.CapForTheSpace(wallSquareMetres: 400f, configuredCap: 40, squareMetresPerMan: 3.5f));
    }

    [Fact]
    public void NeverCapATinyWallBelowTen()
    {
        Assert.Equal(10, _wallCapRule.CapForTheSpace(wallSquareMetres: 12f, configuredCap: 40, squareMetresPerMan: 3.5f));
    }

    [Fact]
    public void LeaveTheCapOffWhenItIsTurnedOff()
    {
        Assert.Equal(0, _wallCapRule.CapForTheSpace(wallSquareMetres: 85f, configuredCap: 0, squareMetresPerMan: 3.5f));
    }

    [Fact]
    public void HoldDefendersWithACap()
    {
        Assert.True(_wallCapRule.HoldsDefenders(defenderCap: 40));
    }

    [Fact]
    public void HoldNoDefendersWithoutACap()
    {
        Assert.False(_wallCapRule.HoldsDefenders(defenderCap: 0));
    }

    [Fact]
    public void LeaveRoomForTheMenMissingFromTheCap()
    {
        Assert.Equal(10, _wallCapRule.RoomOnTheWall(onTheWall: 30, onTheirWay: 0, cap: 40));
    }

    [Fact]
    public void CountTheMenOnTheirWayAgainstTheCap()
    {
        Assert.Equal(0, _wallCapRule.RoomOnTheWall(onTheWall: 30, onTheirWay: 10, cap: 40));
    }

    [Fact]
    public void LeaveRoomForOneManWhenOneDiesOnAFullWall()
    {
        Assert.Equal(1, _wallCapRule.RoomOnTheWall(onTheWall: 29, onTheirWay: 10, cap: 40));
    }

    [Fact]
    public void LeaveNoRoomOnAWallPastItsCap()
    {
        Assert.Equal(0, _wallCapRule.RoomOnTheWall(onTheWall: 55, onTheirWay: 3, cap: 40));
    }

    [Fact]
    public void LeaveEveryoneRoomWithoutACap()
    {
        Assert.Equal(int.MaxValue, _wallCapRule.RoomOnTheWall(onTheWall: 200, onTheirWay: 50, cap: 0));
    }

    [Fact]
    public void HoldBackTheDefendersOnTheirWayBeyondTheCap()
    {
        Assert.Equal(26, _wallCapRule.DefendersToHoldBack(onTheWall: 0, onTheirWay: 66, cap: 40));
    }

    [Fact]
    public void HoldBackTheDefendersOnTheirWayWhenOthersAlreadyFillTheWall()
    {
        Assert.Equal(10, _wallCapRule.DefendersToHoldBack(onTheWall: 35, onTheirWay: 15, cap: 40));
    }

    [Fact]
    public void TakeTheDefendersAboveTheCapOffTheWall()
    {
        Assert.Equal(8, _wallCapRule.DefendersToTakeOffTheWall(onTheWall: 20, cap: 12));
    }

    [Fact]
    public void TakeNoOneOffAWallAtOrBelowTheCap()
    {
        Assert.Equal(0, _wallCapRule.DefendersToTakeOffTheWall(onTheWall: 12, cap: 12));
    }

    [Fact]
    public void TakeNoOneOffTheWallWithoutACap()
    {
        Assert.Equal(0, _wallCapRule.DefendersToTakeOffTheWall(onTheWall: 20, cap: 0));
    }

    [Fact]
    public void HoldBackOnlyMenOnTheirWayNeverMenOnTheWall()
    {
        Assert.Equal(5, _wallCapRule.DefendersToHoldBack(onTheWall: 60, onTheirWay: 5, cap: 40));
    }

    [Fact]
    public void HoldBackNoOneWhileTheWallIsShortOfTheCap()
    {
        Assert.Equal(0, _wallCapRule.DefendersToHoldBack(onTheWall: 25, onTheirWay: 10, cap: 40));
    }

    [Fact]
    public void HoldBackNoOneWithoutACap()
    {
        Assert.Equal(0, _wallCapRule.DefendersToHoldBack(onTheWall: 0, onTheirWay: 120, cap: 0));
    }
}

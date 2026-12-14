using DellarteDellaGuerra.Domain.SiegeTactics;

namespace DellarteDellaGuerra.Domain.Tests.SiegeTactics;

public class FlankPartyRuleShould
{
    private readonly FlankPartyRule _flankPartyRule = new();

    [Fact]
    public void FindAFormationStalledWhenMostOfItsMenInsideStandIdle()
    {
        Assert.True(_flankPartyRule.IsStalled(menInside: 96, menFighting: 14, menIdle: 82));
    }

    [Fact]
    public void FindNoStallWhileMostMenFight()
    {
        Assert.False(_flankPartyRule.IsStalled(menInside: 73, menFighting: 44, menIdle: 29));
    }

    [Fact]
    public void FindNoStallWithoutAFight()
    {
        Assert.False(_flankPartyRule.IsStalled(menInside: 96, menFighting: 0, menIdle: 96));
    }

    [Fact]
    public void FindNoStallWithFewMenInside()
    {
        Assert.False(_flankPartyRule.IsStalled(menInside: 19, menFighting: 2, menIdle: 17));
    }

    [Fact]
    public void WaitBeforeSplittingAStall()
    {
        Assert.False(_flankPartyRule.HasStalledLongEnough(29f));
        Assert.True(_flankPartyRule.HasStalledLongEnough(30f));
    }

    [Fact]
    public void StayTogetherWhenTheOnlyWayIsThroughTheFight()
    {
        // Coventry's left formation: 33 m to the gate, 10 m to the fight on the stairs and 23 m on.
        Assert.False(_flankPartyRule.GoesAroundTheFight(toGoal: 33f, toFront: 10f, frontToGoal: 23f, canWalkBack: true));
    }

    [Fact]
    public void SplitWhenAnotherWayGoesRoundTheFight()
    {
        Assert.True(_flankPartyRule.GoesAroundTheFight(toGoal: 40f, toFront: 30f, frontToGoal: 25f, canWalkBack: true));
    }

    [Fact]
    public void SplitWhenTheFightHasNoWayToTheGoal()
    {
        Assert.True(_flankPartyRule.GoesAroundTheFight(toGoal: 40f, toFront: 10f, frontToGoal: float.MaxValue, canWalkBack: true));
    }

    [Fact]
    public void StayTogetherWhenTheWayIsADropWithNoWayBack()
    {
        Assert.False(_flankPartyRule.GoesAroundTheFight(toGoal: 5f, toFront: 16f, frontToGoal: 23f, canWalkBack: false));
    }

    [Fact]
    public void StayTogetherWhenTheGoalCannotBeReached()
    {
        Assert.False(_flankPartyRule.GoesAroundTheFight(toGoal: float.MaxValue, toFront: 10f, frontToGoal: 23f, canWalkBack: true));
    }

    [Fact]
    public void SendHalfTheIdleMenAtMostThirty()
    {
        Assert.Equal(14, _flankPartyRule.PartySize(29));
        Assert.Equal(30, _flankPartyRule.PartySize(82));
    }

    [Fact]
    public void OfferWaypointsNearestTheGoalFirst()
    {
        var waypoints = _flankPartyRule.WaypointsAround(452f, 156f);

        Assert.Equal(15f, Distance(waypoints[0], 452f, 156f), 3);
        Assert.Equal(75f, Distance(waypoints[^1], 452f, 156f), 3);
    }

    [Fact]
    public void OfferAWaypointNearCoventrysEastStairFoot()
    {
        var waypoints = _flankPartyRule.WaypointsAround(452f, 156f);

        Assert.Contains(waypoints, waypoint => Distance(waypoint, 512f, 157f) < 5f);
    }

    private static float Distance((float X, float Y) point, float x, float y)
    {
        return (float)System.Math.Sqrt((point.X - x) * (point.X - x) + (point.Y - y) * (point.Y - y));
    }
}

using DellarteDellaGuerra.Domain.SiegeTactics;

namespace DellarteDellaGuerra.Domain.Tests.SiegeTactics;

public class GateCourtRuleShould
{
    private readonly GateCourtRule _gateCourtRule = new();

    [Fact]
    public void BreakTheGateWhenABreachLeadsOnlyToItsOuterSide()
    {
        Assert.True(_gateCourtRule.ShouldBreakInnerGate(laneIsBreachOrGate: true, canReachCourtSide: true,
            canReachInnerSide: false, isBreakingGate: false));
    }

    [Fact]
    public void LeaveTheGateWhenTheInteriorCanBeReachedAnotherWay()
    {
        Assert.False(_gateCourtRule.ShouldBreakInnerGate(laneIsBreachOrGate: true, canReachCourtSide: true,
            canReachInnerSide: true, isBreakingGate: false));
    }

    [Fact]
    public void LeaveTheGateToALadderLane()
    {
        Assert.False(_gateCourtRule.ShouldBreakInnerGate(laneIsBreachOrGate: false, canReachCourtSide: true,
            canReachInnerSide: false, isBreakingGate: false));
    }

    [Fact]
    public void LeaveTheGateWhenItCannotBeReached()
    {
        Assert.False(_gateCourtRule.ShouldBreakInnerGate(laneIsBreachOrGate: true, canReachCourtSide: false,
            canReachInnerSide: false, isBreakingGate: false));
    }

    [Fact]
    public void KeepBreakingTheGateWhilePackedAgainstIt()
    {
        Assert.True(_gateCourtRule.ShouldBreakInnerGate(laneIsBreachOrGate: true, canReachCourtSide: false,
            canReachInnerSide: false, isBreakingGate: true));
    }

    [Fact]
    public void StopBreakingTheGateOnceAnotherWayInOpens()
    {
        Assert.False(_gateCourtRule.ShouldBreakInnerGate(laneIsBreachOrGate: true, canReachCourtSide: true,
            canReachInnerSide: true, isBreakingGate: true));
    }
}

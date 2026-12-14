using DellarteDellaGuerra.Domain.SiegeTactics;

namespace DellarteDellaGuerra.Domain.Tests.SiegeTactics;

public class GateCourtRuleShould
{
    private readonly GateCourtRule _gateCourtRule = new();

    [Fact]
    public void BreakTheGateWhenABreachLeadsOnlyToItsOuterSide()
    {
        Assert.True(_gateCourtRule.ShouldBreakInnerGate(laneIsBreach: true, laneIsGate: false, outerGateIsOpen: false, canReachCourtSide: true,
            canReachInnerSide: false, isBreakingGate: false));
    }

    [Fact]
    public void LeaveTheGateWhenTheInteriorCanBeReachedAnotherWay()
    {
        Assert.False(_gateCourtRule.ShouldBreakInnerGate(laneIsBreach: true, laneIsGate: false, outerGateIsOpen: false, canReachCourtSide: true,
            canReachInnerSide: true, isBreakingGate: false));
    }

    [Fact]
    public void LeaveTheGateToALadderLane()
    {
        Assert.False(_gateCourtRule.ShouldBreakInnerGate(laneIsBreach: false, laneIsGate: false, outerGateIsOpen: false, canReachCourtSide: true,
            canReachInnerSide: false, isBreakingGate: false));
    }

    [Fact]
    public void LeaveTheGateWhenItCannotBeReached()
    {
        Assert.False(_gateCourtRule.ShouldBreakInnerGate(laneIsBreach: true, laneIsGate: false, outerGateIsOpen: false, canReachCourtSide: false,
            canReachInnerSide: false, isBreakingGate: false));
    }

    [Fact]
    public void KeepBreakingTheGateWhilePackedAgainstIt()
    {
        Assert.True(_gateCourtRule.ShouldBreakInnerGate(laneIsBreach: true, laneIsGate: false, outerGateIsOpen: false, canReachCourtSide: false,
            canReachInnerSide: false, isBreakingGate: true));
    }

    [Fact]
    public void StopBreakingTheGateOnceAnotherWayInOpens()
    {
        Assert.False(_gateCourtRule.ShouldBreakInnerGate(laneIsBreach: true, laneIsGate: false, outerGateIsOpen: false, canReachCourtSide: true,
            canReachInnerSide: true, isBreakingGate: true));
    }

    [Fact]
    public void LeaveTheShutInnerGateWhileTheGateLaneIsStillOutsideTheOuterGate()
    {
        Assert.False(_gateCourtRule.ShouldBreakInnerGate(laneIsBreach: false, laneIsGate: true, outerGateIsOpen: false,
            canReachCourtSide: true, canReachInnerSide: false, isBreakingGate: false));
    }

    [Fact]
    public void BreakTheInnerGateOnceTheGateLanesOuterGateIsOpen()
    {
        Assert.True(_gateCourtRule.ShouldBreakInnerGate(laneIsBreach: false, laneIsGate: true, outerGateIsOpen: true,
            canReachCourtSide: true, canReachInnerSide: false, isBreakingGate: false));
    }
}

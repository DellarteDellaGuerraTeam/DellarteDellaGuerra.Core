using DellarteDellaGuerra.Domain.SiegeTactics;

namespace DellarteDellaGuerra.Domain.Tests.SiegeTactics;

public class RamCrewRuleShould
{
    private readonly RamCrewRule _ramCrewRule = new();

    [Fact]
    public void CrewARamLeftWithAHandfulOfArchers()
    {
        Assert.Equal(18, _ramCrewRule.MenToHandOver(ramIsPushingAtAShutGate: true, ramLaneCount: 2, giverCount: 271));
    }

    [Fact]
    public void LeaveAFullCrewAlone()
    {
        Assert.Equal(0, _ramCrewRule.MenToHandOver(ramIsPushingAtAShutGate: true, ramLaneCount: 20, giverCount: 271));
    }

    [Fact]
    public void LeaveTheLanesAloneOnceTheGateIsOpen()
    {
        Assert.Equal(0, _ramCrewRule.MenToHandOver(ramIsPushingAtAShutGate: false, ramLaneCount: 2, giverCount: 271));
    }

    [Fact]
    public void TakeNoMoreThanHalfOfASmallGiver()
    {
        Assert.Equal(5, _ramCrewRule.MenToHandOver(ramIsPushingAtAShutGate: true, ramLaneCount: 2, giverCount: 10));
    }
}

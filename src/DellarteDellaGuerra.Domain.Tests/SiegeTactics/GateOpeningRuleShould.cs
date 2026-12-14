using DellarteDellaGuerra.Domain.SiegeTactics;

namespace DellarteDellaGuerra.Domain.Tests.SiegeTactics;

public class GateOpeningRuleShould
{
    private readonly GateOpeningRule _gateOpeningRule = new();

    [Fact]
    public void LeaveTheGatesWhileOnlyAFewMenAreOverTheWall()
    {
        Assert.Equal(GateToOpen.None, _gateOpeningRule.GateFor(menInside: 9, innerGateIsShut: true, outerGateIsShut: true));
    }

    [Fact]
    public void OpenTheInnerGateFirst()
    {
        Assert.Equal(GateToOpen.Inner, _gateOpeningRule.GateFor(menInside: 10, innerGateIsShut: true, outerGateIsShut: true));
    }

    [Fact]
    public void OpenTheOuterGateOnceTheInnerGateIsOpen()
    {
        Assert.Equal(GateToOpen.Outer, _gateOpeningRule.GateFor(menInside: 40, innerGateIsShut: false, outerGateIsShut: true));
    }

    [Fact]
    public void LeaveTheGatesOnceBothAreOpen()
    {
        Assert.Equal(GateToOpen.None, _gateOpeningRule.GateFor(menInside: 40, innerGateIsShut: false, outerGateIsShut: false));
    }
}

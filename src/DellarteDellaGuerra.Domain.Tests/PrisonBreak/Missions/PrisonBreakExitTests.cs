using DellarteDellaGuerra.Domain.PrisonBreak.Missions;

namespace DellarteDellaGuerra.Domain.Tests.PrisonBreak.Missions;

public class PrisonBreakExitTests
{
    private readonly PrisonBreakExit _prisonBreakExit = new();

    [Fact]
    public void PrisonerStillLocked_KeepsTheExitShut()
    {
        Assert.False(_prisonBreakExit.IsOpen(Situation(isPrisonerFreed: false, isPrisonerNear: true)));
    }

    [Fact]
    public void FreedPrisonerFarBehind_KeepsTheExitShut()
    {
        Assert.False(_prisonBreakExit.IsOpen(Situation(isPrisonerNear: false)));
    }

    [Fact]
    public void FreedPrisonerClose_OpensTheExit()
    {
        Assert.True(_prisonBreakExit.IsOpen(Situation(isPrisonerNear: true)));
    }

    [Fact]
    public void EveryGuardDown_OpensTheExitWhereverThePrisonerIs()
    {
        Assert.True(_prisonBreakExit.IsOpen(Situation(isPrisonerNear: false, isAnyGuardLeft: false)));
    }

    [Fact]
    public void AnAlarmedGuard_KeepsTheExitShut()
    {
        Assert.False(_prisonBreakExit.IsOpen(Situation(isPrisonerNear: true, isAnyGuardAlarmed: true)));
    }

    [Fact]
    public void PrisonerDown_OpensTheExitWhileNoGuardIsAlarmed()
    {
        Assert.True(_prisonBreakExit.IsOpen(Situation(isPrisonerDown: true, isPrisonerFreed: false)));
        Assert.False(_prisonBreakExit.IsOpen(Situation(isPrisonerDown: true, isAnyGuardAlarmed: true)));
    }

    private static PrisonBreakSituation Situation(bool isPrisonerDown = false, bool isPrisonerFreed = true,
        bool isPrisonerNear = false, bool isAnyGuardLeft = true, bool isAnyGuardAlarmed = false) =>
        new(isPrisonerDown, isPrisonerFreed, isPrisonerNear, isAnyGuardLeft, isAnyGuardAlarmed);
}

using DellarteDellaGuerra.Domain.PrisonBreak.Prisoner;

namespace DellarteDellaGuerra.Domain.Tests.PrisonBreak.Prisoner;

public class PrisonBreakPrisonerSideTests
{
    private readonly PrisonBreakPrisonerSide _prisonBreakPrisonerSide = new();

    [Fact]
    public void FreedPrisoner_FightsWhileAGuardIsAlarmed()
    {
        Assert.True(_prisonBreakPrisonerSide.ShouldFight(isFreed: true, isAnyGuardAlarmed: true));
        Assert.False(_prisonBreakPrisonerSide.ShouldFight(isFreed: true, isAnyGuardAlarmed: false));
    }

    [Fact]
    public void LockedPrisoner_NeverFights()
    {
        Assert.False(_prisonBreakPrisonerSide.ShouldFight(isFreed: false, isAnyGuardAlarmed: true));
    }

    [Fact]
    public void LockedPrisoner_IsOnNoSide()
    {
        Assert.False(_prisonBreakPrisonerSide.IsOnPlayerSide(isFreed: false, isFighting: false, areGuardsDown: true));
    }

    [Fact]
    public void FightingPrisoner_IsOnThePlayersSide()
    {
        Assert.True(_prisonBreakPrisonerSide.IsOnPlayerSide(isFreed: true, isFighting: true, areGuardsDown: false));
    }

    [Fact]
    public void PrisonerAfterAFight_LeavesThePlayersSideWhileGuardsStand()
    {
        Assert.False(_prisonBreakPrisonerSide.IsOnPlayerSide(isFreed: true, isFighting: false, areGuardsDown: false));
    }

    [Fact]
    public void PrisonerOnceEveryGuardIsDown_StaysOnThePlayersSide()
    {
        Assert.True(_prisonBreakPrisonerSide.IsOnPlayerSide(isFreed: true, isFighting: false, areGuardsDown: true));
    }
}

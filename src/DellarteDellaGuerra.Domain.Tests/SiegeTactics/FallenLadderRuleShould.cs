using DellarteDellaGuerra.Domain.SiegeTactics;
using Xunit;

namespace DellarteDellaGuerra.Domain.Tests.SiegeTactics;

public class FallenLadderRuleShould
{
    private readonly FallenLadderRule _fallenLadderRule = new();

    [Fact]
    public void LetFourMenGoToRaiseALadderNobodyIsGoingTo()
    {
        Assert.Equal(4, _fallenLadderRule.MenToFree(ladderIsDown: true, raisingPointsTakenOrApproached: 0, secondsSinceLastFreed: 60f));
    }

    [Fact]
    public void LetNobodyGoWhileSomeoneIsRaisingIt()
    {
        Assert.Equal(0, _fallenLadderRule.MenToFree(ladderIsDown: true, raisingPointsTakenOrApproached: 1, secondsSinceLastFreed: 60f));
    }

    [Fact]
    public void LetNobodyGoForALadderThatIsUp()
    {
        Assert.Equal(0, _fallenLadderRule.MenToFree(ladderIsDown: false, raisingPointsTakenOrApproached: 0, secondsSinceLastFreed: 60f));
    }

    [Fact]
    public void GiveTheMenLetGoTenSecondsBeforeLettingOthersGo()
    {
        Assert.Equal(0, _fallenLadderRule.MenToFree(ladderIsDown: true, raisingPointsTakenOrApproached: 0, secondsSinceLastFreed: 5f));
    }

    [Fact]
    public void LeaveAManLetGoToTheGameWhileTheLadderIsDown()
    {
        Assert.True(_fallenLadderRule.StaysFree(ladderIsDown: true, secondsSinceFreed: 20f));
    }

    [Fact]
    public void TakeAManBackOnceTheLadderIsUpOrThirtySecondsHavePassed()
    {
        Assert.False(_fallenLadderRule.StaysFree(ladderIsDown: false, secondsSinceFreed: 5f));
        Assert.False(_fallenLadderRule.StaysFree(ladderIsDown: true, secondsSinceFreed: 31f));
    }
}

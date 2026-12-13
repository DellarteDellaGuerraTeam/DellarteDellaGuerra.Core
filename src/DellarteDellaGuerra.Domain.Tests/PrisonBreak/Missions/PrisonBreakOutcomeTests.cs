using DellarteDellaGuerra.Domain.PrisonBreak.Missions;

namespace DellarteDellaGuerra.Domain.Tests.PrisonBreak.Missions;

public class PrisonBreakOutcomeTests
{
    private readonly PrisonBreakOutcome _prisonBreakOutcome = new();

    [Fact]
    public void BothUp_Succeeds()
    {
        Assert.Equal(PrisonBreakResult.Success, _prisonBreakOutcome.For(isPlayerUp: true, isPrisonerUp: true));
    }

    [Fact]
    public void PrisonerDown_Fails()
    {
        Assert.Equal(PrisonBreakResult.PrisonerUnconscious, _prisonBreakOutcome.For(isPlayerUp: true, isPrisonerUp: false));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void PlayerDown_FailsOnThePlayerWhateverBecameOfThePrisoner(bool isPrisonerUp)
    {
        Assert.Equal(PrisonBreakResult.PlayerUnconscious, _prisonBreakOutcome.For(isPlayerUp: false, isPrisonerUp));
    }
}

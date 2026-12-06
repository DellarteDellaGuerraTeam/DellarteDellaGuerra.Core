using Bannerlord.Affinities.Affairs;
using Xunit;

namespace Bannerlord.Affinities.Tests.AffairsTests;

public class OutcomeTests
{
    [Fact]
    public void FollowOn_RunsWhatTheOutcomeSetsGoing_OnlyWhenAsked()
    {
        int calls = 0;
        var outcome = new Outcome(true, "You buy Aylesbury Grange.", () => calls++);

        Assert.Equal(0, calls);
        outcome.FollowOn();

        Assert.Equal(1, calls);
    }

    [Fact]
    public void FollowOn_DoesNothing_WhenTheOutcomeSetsNothingGoing()
    {
        new Outcome(false, "You wear nobody's livery.").FollowOn();
    }
}

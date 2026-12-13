using DellarteDellaGuerra.Domain.PrisonBreak.Noise;

namespace DellarteDellaGuerra.Domain.Tests.PrisonBreak.Noise;

public class PrisonBreakStoneHintTests
{
    private readonly PrisonBreakStoneHint _prisonBreakStoneHint = new();

    [Fact]
    public void HasStonesAndNotShownYet_Shows()
    {
        Assert.True(_prisonBreakStoneHint.ShouldShow(true, false));
    }

    [Fact]
    public void HasStonesButAlreadyShown_DoesNotShow()
    {
        Assert.False(_prisonBreakStoneHint.ShouldShow(true, true));
    }

    [Fact]
    public void NoStones_DoesNotShow()
    {
        Assert.False(_prisonBreakStoneHint.ShouldShow(false, false));
    }

    [Fact]
    public void NoStonesAndAlreadyShown_DoesNotShow()
    {
        Assert.False(_prisonBreakStoneHint.ShouldShow(false, true));
    }
}

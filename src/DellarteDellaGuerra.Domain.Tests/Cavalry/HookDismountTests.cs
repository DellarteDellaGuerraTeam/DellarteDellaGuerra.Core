using DellarteDellaGuerra.Domain.Cavalry;

namespace DellarteDellaGuerra.Domain.Tests.Cavalry;

public class HookDismountTests
{
    private readonly HookDismount _hookDismount = new();

    [Fact]
    public void AStalledRiderIsPulledDownOnALowRoll()
    {
        Assert.True(_hookDismount.PullsOff(polearmSwingOnFoot: true, horseSpeed: 1f, roll: 0.1f));
    }

    [Fact]
    public void AStalledRiderStaysUpOnAHighRoll()
    {
        Assert.False(_hookDismount.PullsOff(polearmSwingOnFoot: true, horseSpeed: 1f, roll: 0.5f));
    }

    [Fact]
    public void AMovingRiderStaysUp()
    {
        Assert.False(_hookDismount.PullsOff(polearmSwingOnFoot: true, horseSpeed: 6f, roll: 0f));
    }

    [Fact]
    public void OtherBlowsLeaveTheRiderUp()
    {
        Assert.False(_hookDismount.PullsOff(polearmSwingOnFoot: false, horseSpeed: 0f, roll: 0f));
    }
}

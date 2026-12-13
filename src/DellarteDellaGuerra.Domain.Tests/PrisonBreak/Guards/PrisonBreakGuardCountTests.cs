using DellarteDellaGuerra.Domain.PrisonBreak.Guards;

namespace DellarteDellaGuerra.Domain.Tests.PrisonBreak.Guards;

public class PrisonBreakGuardCountTests
{
    private readonly PrisonBreakGuardCount _prisonBreakGuardCount = new();

    [Theory]
    [InlineData(1, 3)]
    [InlineData(2, 4)]
    [InlineData(3, 5)]
    public void AverageSecurity_GivesTwoPlusTheWallLevel(int wallLevel, int expectedGuards)
    {
        Assert.Equal(expectedGuards, _prisonBreakGuardCount.For(wallLevel, 55f));
    }

    [Fact]
    public void LowSecurity_RemovesAGuard()
    {
        Assert.Equal(2, _prisonBreakGuardCount.For(1, 39.9f));
    }

    [Fact]
    public void HighSecurity_AddsAGuard()
    {
        Assert.Equal(6, _prisonBreakGuardCount.For(3, 70.1f));
    }

    [Theory]
    [InlineData(40f)]
    [InlineData(70f)]
    public void SecurityOnABoundary_ChangesNothing(float security)
    {
        Assert.Equal(4, _prisonBreakGuardCount.For(2, security));
    }
}

using DellarteDellaGuerra.Domain.PrisonBreak.Guards;

namespace DellarteDellaGuerra.Domain.Tests.PrisonBreak.Guards;

public class PrisonBreakReinforcementTests
{
    private readonly PrisonBreakReinforcement _prisonBreakReinforcement = new();

    [Theory]
    [InlineData(0f)]
    [InlineData(19.9f)]
    public void VeryLowSecurity_SendsNobody(float security)
    {
        Assert.Equal(ReinforcementTier.None, _prisonBreakReinforcement.For(security));
    }

    [Theory]
    [InlineData(20f)]
    [InlineData(50f)]
    [InlineData(70f)]
    public void OrdinarySecurity_SendsARegularGuard(float security)
    {
        Assert.Equal(ReinforcementTier.Regular, _prisonBreakReinforcement.For(security));
    }

    [Theory]
    [InlineData(70.1f)]
    [InlineData(100f)]
    public void HighSecurity_SendsAVeteran(float security)
    {
        Assert.Equal(ReinforcementTier.Veteran, _prisonBreakReinforcement.For(security));
    }
}

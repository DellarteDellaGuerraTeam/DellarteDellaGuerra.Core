using DellarteDellaGuerra.Domain.PrisonBreak.Noise;

namespace DellarteDellaGuerra.Domain.Tests.PrisonBreak.Noise;

public class ThrownNoiseTests
{
    private readonly ThrownNoise _thrownNoise = new();

    [Theory]
    [InlineData(13.1f)]
    [InlineData(9f)]
    [InlineData(7f)]
    public void MissilesLanding_AreThrownNoises(float loudness)
    {
        Assert.True(_thrownNoise.IsThrown(loudness));
    }

    [Theory]
    [InlineData(8f)]
    [InlineData(10f)]
    [InlineData(15f)]
    public void ClangsYellsAndBrokenShields_AreNotThrownNoises(float loudness)
    {
        Assert.False(_thrownNoise.IsThrown(loudness));
    }

    [Fact]
    public void StoneFiveMetresAway_AddsLoudnessSquaredOverTwentyPlusDistanceSquared()
    {
        Assert.Equal(13.1f * 13.1f / 45f, _thrownNoise.AlarmFactor(13.1f, 25f), 4);
    }

    [Fact]
    public void StoneBeyondAboutFifteenMetres_IsNotHeard()
    {
        Assert.Equal(0f, _thrownNoise.AlarmFactor(13.1f, 15.1f * 15.1f));
    }

    [Fact]
    public void StoneJustInsideRange_IsHeard()
    {
        Assert.True(_thrownNoise.AlarmFactor(13.1f, 14.9f * 14.9f) > 0f);
    }

    [Fact]
    public void ArrowCarriesLessFarThanAStone()
    {
        Assert.Equal(0f, _thrownNoise.AlarmFactor(7f, 8f * 8f));
        Assert.True(_thrownNoise.AlarmFactor(13.1f, 8f * 8f) > 0f);
    }

    [Fact]
    public void StoneHeardByFourGuards_ReachesOnlyTheTwoNearest()
    {
        float[] distancesSquared = { 9f * 9f, 2f * 2f, 6f * 6f, 4f * 4f };

        Assert.Equal(new[] { 1, 3 }, _thrownNoise.Listeners(13.1f, distancesSquared));
    }

    [Fact]
    public void GuardsOutOfEarshot_AreNotListeners()
    {
        float[] distancesSquared = { 20f * 20f, 3f * 3f, 16f * 16f };

        Assert.Equal(new[] { 1 }, _thrownNoise.Listeners(13.1f, distancesSquared));
    }

    [Fact]
    public void NoGuardInEarshot_HasNoListeners()
    {
        float[] distancesSquared = { 20f * 20f };

        Assert.Empty(_thrownNoise.Listeners(13.1f, distancesSquared));
    }
}

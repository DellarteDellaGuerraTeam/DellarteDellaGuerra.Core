using Bannerlord.Affinities.Domain.Mustering;
using Xunit;

namespace Bannerlord.Affinities.Tests.MusteringTests;

public class EscortSightingTests
{
    private readonly EscortSighting _escortSighting = new(new MusterRules());

    [Fact]
    public void Sight_SaysAPartyRidesWithItsLord_WhenItEscortsHimAtHisSideOrInHisTown()
    {
        Assert.Equal(EscortSight.WithLord, _escortSighting.Sight(true, false, 2f));
        Assert.Equal(EscortSight.WithLord, _escortSighting.Sight(true, true, 40f));
    }

    [Fact]
    public void Sight_SaysAPartyRidesToItsLord_WhenItEscortsHimFromAfar()
    {
        Assert.Equal(EscortSight.RidingToLord, _escortSighting.Sight(true, false, 20f));
    }

    [Fact]
    public void Sight_SaysAPartyIsElsewhere_WhenItsOwnOrdersAreAnythingButEscortingItsLord()
    {
        Assert.Equal(EscortSight.Elsewhere, _escortSighting.Sight(false, false, 1f));
    }
}

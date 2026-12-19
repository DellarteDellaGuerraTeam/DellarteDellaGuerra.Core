using DellarteDellaGuerra.Domain.SiegeTactics;

namespace DellarteDellaGuerra.Domain.Tests.SiegeTactics;

public class WaitingStanceRuleShould
{
    private readonly WaitingStanceRule _waitingStanceRule = new();

    [Fact]
    public void FaceFromTheWaitingPlaceToTheWall()
    {
        var facing = _waitingStanceRule.Facing((10f, 10f), (10f, 40f));

        Assert.Equal(0f, facing.X, 3);
        Assert.Equal(1f, facing.Y, 3);
    }

    [Fact]
    public void FaceAlongAUnitVectorWhateverTheDistance()
    {
        var facing = _waitingStanceRule.Facing((0f, 0f), (30f, -40f));

        Assert.Equal(0.6f, facing.X, 3);
        Assert.Equal(-0.8f, facing.Y, 3);
    }

    [Fact]
    public void FaceAlongXWhenThePlaceIsTheWallItself()
    {
        Assert.Equal((1f, 0f), _waitingStanceRule.Facing((5f, 5f), (5f, 5f)));
    }

    [Fact]
    public void HoldTheShieldForwardInTheFrontRank()
    {
        Assert.Equal(ShieldGuard.Front, _waitingStanceRule.GuardFor(0));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(3)]
    public void HoldTheShieldOverheadBehindTheFrontRank(int rank)
    {
        Assert.Equal(ShieldGuard.Overhead, _waitingStanceRule.GuardFor(rank));
    }
}

using DellarteDellaGuerra.Domain.SiegeTactics;

namespace DellarteDellaGuerra.Domain.Tests.SiegeTactics;

public class BarricadeCoverRuleShould
{
    // Ladders at the origin, the lane's waiting spot 40 m out along -Y.
    private static readonly (float X, float Y) Ladders = (0f, 0f);
    private static readonly (float X, float Y) WaitingSpot = (0f, -40f);

    private readonly BarricadeCoverRule _barricadeCoverRule = new();

    [Fact]
    public void ShelterTheLaneBehindABarricadeNearItsWaitingSpot()
    {
        Assert.True(_barricadeCoverRule.IsCoverFor((5f, -30f), WaitingSpot, Ladders, metresToNearestOtherWaitingSpot: 80f));
    }

    [Fact]
    public void NotUseABarricadeInsideTheCastle()
    {
        Assert.False(_barricadeCoverRule.IsCoverFor((0f, 20f), WaitingSpot, Ladders, metresToNearestOtherWaitingSpot: 100f));
    }

    [Fact]
    public void NotUseABarricadeFarFromTheWaitingSpot()
    {
        Assert.False(_barricadeCoverRule.IsCoverFor((0f, -110f), WaitingSpot, Ladders, metresToNearestOtherWaitingSpot: 200f));
    }

    [Fact]
    public void LeaveABarricadeToTheLaneWhoseWaitingSpotIsNearer()
    {
        Assert.False(_barricadeCoverRule.IsCoverFor((30f, -30f), WaitingSpot, Ladders, metresToNearestOtherWaitingSpot: 10f));
    }

    [Fact]
    public void StandFourRanksBackFromTheBarricadeLeavingItsFootToTheArchers()
    {
        var places = _barricadeCoverRule.Places((0f, -30f), Ladders, widthMetres: 3f);

        Assert.Equal(20, places.Count);
        Assert.All(places, place => Assert.True(place.Y < -30f));
        Assert.Equal(-32f, places[0].Y, 3);
        Assert.Equal(-35f, places[19].Y, 3);
        Assert.Equal(3, places[19].Arc);
    }

    [Fact]
    public void SpreadEachRankAlongTheBarricadeAndAMetrePastItsEnds()
    {
        var places = _barricadeCoverRule.Places((0f, -30f), Ladders, widthMetres: 3f);

        Assert.Equal(new[] { -2f, -1f, 0f, 1f, 2f }, places.Take(5).Select(place => (float)Math.Round(place.X, 3)).OrderBy(x => x));
    }
}

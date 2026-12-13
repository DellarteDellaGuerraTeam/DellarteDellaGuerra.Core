using DellarteDellaGuerra.Domain.PrisonBreak.Guards;

namespace DellarteDellaGuerra.Domain.Tests.PrisonBreak.Guards;

public class PrisonBreakCorpseSearchTests
{
    private readonly PrisonBreakCorpseSearch _prisonBreakCorpseSearch = new();

    [Fact]
    public void SearchesFourSpotsFourMetresFromTheBody()
    {
        SearchSpot body = new(10f, 20f);

        IReadOnlyList<SearchSpot> spots = _prisonBreakCorpseSearch.SpotsAround(body, new SearchSpot(3f, 17f));

        Assert.Equal(4, spots.Count);
        Assert.All(spots, spot => Assert.Equal(4f, Distance(body, spot), 3));
    }

    [Fact]
    public void FirstSpotIsStraightOnPastTheBody()
    {
        IReadOnlyList<SearchSpot> spots = _prisonBreakCorpseSearch.SpotsAround(new SearchSpot(10f, 20f), new SearchSpot(10f, 12f));

        Assert.Equal(10f, spots[0].X, 3);
        Assert.Equal(24f, spots[0].Y, 3);
    }

    [Fact]
    public void SpotsCircleTheBodyAQuarterTurnApart()
    {
        IReadOnlyList<SearchSpot> spots = _prisonBreakCorpseSearch.SpotsAround(new SearchSpot(0f, 0f), new SearchSpot(-1f, 0f));

        Assert.Equal(4f, spots[0].X, 3);
        Assert.Equal(4f, spots[1].Y, 3);
        Assert.Equal(-4f, spots[2].X, 3);
        Assert.Equal(-4f, spots[3].Y, 3);
    }

    [Fact]
    public void GuardStandingOnTheBody_StillSearchesFourSpots()
    {
        SearchSpot body = new(5f, 5f);

        IReadOnlyList<SearchSpot> spots = _prisonBreakCorpseSearch.SpotsAround(body, body);

        Assert.Equal(4, spots.Count);
        Assert.All(spots, spot => Assert.Equal(4f, Distance(body, spot), 3));
    }

    private static float Distance(SearchSpot from, SearchSpot to) =>
        MathF.Sqrt((to.X - from.X) * (to.X - from.X) + (to.Y - from.Y) * (to.Y - from.Y));
}

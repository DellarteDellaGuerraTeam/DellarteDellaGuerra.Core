using DellarteDellaGuerra.Domain.SiegeTactics;

namespace DellarteDellaGuerra.Domain.Tests.SiegeTactics;

public class LadderQueueRuleShould
{
    private readonly LadderQueueRule _ladderQueueRule = new();

    [Fact]
    public void LayTheFirstArcThreeMetresOutFromTheFoot()
    {
        var places = _ladderQueueRule.ArcPlaces((10f, 20f), (0f, -1f), 5);

        Assert.All(places, place => Assert.Equal(3f, Distance(place, (10f, 20f)), 3));
        Assert.All(places, place => Assert.Equal(0, place.Arc));
    }

    [Fact]
    public void LeaveAnAisleToTheFootClearForItsClimbers()
    {
        var places = _ladderQueueRule.ArcPlaces((0f, 0f), (0f, -1f), 100);

        Assert.All(places, place => Assert.True(System.Math.Abs(place.X) >= 0.8f));
    }

    [Fact]
    public void LayTheArcsOutFromTheWall()
    {
        var places = _ladderQueueRule.ArcPlaces((0f, 0f), (0f, -1f), 100);

        Assert.All(places, place => Assert.True(place.Y < 0.01f));
    }

    [Fact]
    public void FitThreeHundredMenWithinFourteenMetres()
    {
        var places = _ladderQueueRule.ArcPlaces((0f, 0f), (1f, 0f), 300);

        Assert.All(places, place => Assert.True(Distance(place, (0f, 0f)) <= 14f));
    }

    [Fact]
    public void PutNoTwoPlacesWithinHalfAMetre()
    {
        var places = _ladderQueueRule.ArcPlaces((0f, 0f), (1f, 0f), 200);

        for (var one = 0; one < places.Count; one++)
        {
            for (var other = one + 1; other < places.Count; other++)
            {
                Assert.True(Distance(places[one], (places[other].X, places[other].Y)) >= 0.5f);
            }
        }
    }

    [Fact]
    public void GiveAJoiningManTheFreePlaceNearestHim()
    {
        var places = new[] { (0f, 0f, 0), (5f, 0f, 1), (10f, 0f, 2) };

        Assert.Equal(1, _ladderQueueRule.PlaceFor(places, new[] { 2 }, (9f, 0f)));
    }

    [Fact]
    public void GiveNoPlaceWhenEveryPlaceIsTaken()
    {
        var places = new[] { (0f, 0f, 0), (5f, 0f, 1) };

        Assert.Equal(-1, _ladderQueueRule.PlaceFor(places, new[] { 0, 1 }, (1f, 0f)));
    }

    [Fact]
    public void PutAShieldBearerInTheFrontRankEvenWhenARearPlaceIsNearer()
    {
        var places = new[] { (0f, 0f, 0), (4f, 0f, 0), (0f, -1f, 1), (4f, -1f, 1) };

        Assert.Equal(1, _ladderQueueRule.PlaceFor(places, new int[0], (4f, -1.5f), hasShield: true));
    }

    [Fact]
    public void PutAShieldBearerInTheNextRankOnceTheFrontRankIsFull()
    {
        var places = new[] { (0f, 0f, 0), (0f, -1f, 1), (0f, -2f, 2) };

        Assert.Equal(1, _ladderQueueRule.PlaceFor(places, new[] { 0 }, (0f, -2f), hasShield: true));
    }

    [Fact]
    public void KeepAManWithoutAShieldOutOfTheFrontRank()
    {
        var places = new[] { (0f, 0f, 0), (0f, -1f, 1), (0f, -2f, 2) };

        Assert.Equal(1, _ladderQueueRule.PlaceFor(places, new int[0], (0f, 0.5f), hasShield: false));
    }

    [Fact]
    public void LetAManWithoutAShieldIntoTheFrontRankOnceTheRanksBehindAreFull()
    {
        var places = new[] { (0f, 0f, 0), (0f, -1f, 1), (0f, -2f, 2) };

        Assert.Equal(0, _ladderQueueRule.PlaceFor(places, new[] { 1, 2 }, (0f, -2f), hasShield: false));
    }

    [Fact]
    public void GiveNoRankPlaceWhenEveryPlaceIsTaken()
    {
        var places = new[] { (0f, 0f, 0), (0f, -1f, 1) };

        Assert.Equal(-1, _ladderQueueRule.PlaceFor(places, new[] { 0, 1 }, (0f, 0f), hasShield: true));
    }

    [Fact]
    public void StepTheNearestManOnTheNextArcIntoAnEmptiedPlace()
    {
        var places = new[] { (0f, 0f, 0), (1f, 4f, 1), (1f, 1f, 1), (0f, 2f, 2) };

        Assert.Equal(2, _ladderQueueRule.StepInto(places, new[] { 1, 2, 3 }, 0));
    }

    [Fact]
    public void StepAManInFromFurtherOutWhenTheNextArcIsEmpty()
    {
        var places = new[] { (0f, 0f, 0), (1f, 1f, 1), (0f, 2f, 2) };

        Assert.Equal(2, _ladderQueueRule.StepInto(places, new[] { 2 }, 0));
    }

    [Fact]
    public void StepNobodyInWhenNobodyStandsFurtherOut()
    {
        var places = new[] { (0f, 0f, 0), (1f, 0f, 0), (0f, 2f, 1) };

        Assert.Equal(-1, _ladderQueueRule.StepInto(places, new[] { 1 }, 2));
    }

    [Fact]
    public void QueueOnlyAHandfulAtTheFoot()
    {
        Assert.Equal(12, _ladderQueueRule.MenToQueue(0));
        Assert.Equal(2, _ladderQueueRule.MenToQueue(10));
        Assert.Equal(0, _ladderQueueRule.MenToQueue(15));
    }

    [Fact]
    public void StandTheFrontRankThroughTheWaitingSpotSquareToTheWall()
    {
        // The wall lies north (+Y): the front rank runs east-west through (100, 50).
        var places = _ladderQueueRule.RankPlaces((100f, 50f), (0f, 1f), 12f, 11);

        Assert.All(places, place => Assert.Equal(50f, place.Y, 3));
        Assert.All(places, place => Assert.Equal(0, place.Arc));
        Assert.Equal(100f, places.Average(place => place.X), 3);
    }

    [Fact]
    public void StandTheNextRanksBehindTheFrontOne()
    {
        var places = _ladderQueueRule.RankPlaces((100f, 50f), (0f, 1f), 12f, 30);

        Assert.Equal(48.8f, places[11].Y, 3);
        Assert.Equal(1, places[11].Arc);
        Assert.Equal(2, places[29].Arc);
    }

    [Fact]
    public void WidenTheRanksToKeepALargeLaneFourDeep()
    {
        // 160 men four deep: 40 to a rank, 1.2 m apart.
        Assert.Equal(48f, _ladderQueueRule.RankWidth(sceneWidthMetres: 12f, men: 160), 3);
    }

    [Fact]
    public void KeepTheScenesWidthForASmallLane()
    {
        Assert.Equal(12f, _ladderQueueRule.RankWidth(sceneWidthMetres: 12f, men: 20), 3);
    }

    [Fact]
    public void NotWidenTheRanksPastSixtyMetres()
    {
        Assert.Equal(60f, _ladderQueueRule.RankWidth(sceneWidthMetres: 12f, men: 500), 3);
    }

    private static float Distance((float X, float Y, int Arc) place, (float X, float Y) point)
    {
        var x = place.X - point.X;
        var y = place.Y - point.Y;

        return (float)Math.Sqrt(x * x + y * y);
    }
}

using DellarteDellaGuerra.Domain.SiegeTactics;

namespace DellarteDellaGuerra.Domain.Tests.SiegeTactics;

public class BreachHoldRuleShould
{
    private readonly BreachHoldRule _breachHoldRule = new();

    [Fact]
    public void HoldAManOutsideToHisOwnBreach()
    {
        Assert.True(_breachHoldRule.ShouldHold(isInside: false, hasBeenInside: false, metresToBreach: 30f, metresToOtherBreach: 30f));
    }

    [Fact]
    public void LetGoAManStandingAtHisBreach()
    {
        Assert.False(_breachHoldRule.ShouldHold(isInside: false, hasBeenInside: false, metresToBreach: 3f, metresToOtherBreach: 100f));
    }

    [Fact]
    public void LetGoAManInsideTheWalls()
    {
        Assert.False(_breachHoldRule.ShouldHold(isInside: true, hasBeenInside: true, metresToBreach: 30f, metresToOtherBreach: 100f));
    }

    [Fact]
    public void LetGoAManWhoHasBeenInsideAndSteppedBackOut()
    {
        Assert.False(_breachHoldRule.ShouldHold(isInside: false, hasBeenInside: true, metresToBreach: 30f, metresToOtherBreach: 100f));
    }

    [Fact]
    public void HoldAManAsNearTheOtherBreachAsHisOwn()
    {
        Assert.True(_breachHoldRule.ShouldHold(isInside: false, hasBeenInside: false, metresToBreach: 30f, metresToOtherBreach: 33f));
    }

    [Fact]
    public void LetGoAManClearlyNearerHisOwnBreach()
    {
        Assert.False(_breachHoldRule.ShouldHold(isInside: false, hasBeenInside: false, metresToBreach: 30f, metresToOtherBreach: 45f));
    }

    [Fact]
    public void BarTheOtherBreachesRubbleFaces()
    {
        Assert.Equal(new[] { 371, 381, 361 }, _breachHoldRule.BreachFacesToBar(new[] { 371, 381, 361 }, currentFace: 5));
    }

    [Fact]
    public void NeverBarTheFaceTheManStandsOn()
    {
        Assert.Equal(new[] { 371, 361 }, _breachHoldRule.BreachFacesToBar(new[] { 371, 381, 361 }, currentFace: 381));
    }

    [Fact]
    public void SkipMissingFaceIdsAndDuplicates()
    {
        Assert.Equal(new[] { 371 }, _breachHoldRule.BreachFacesToBar(new[] { -1, 0, 371, 371 }, currentFace: 5));
    }
}

using DellarteDellaGuerra.Domain.Cavalry;

namespace DellarteDellaGuerra.Domain.Tests.Cavalry;

public class InfantryBraceTests
{
    private const float Gallop = 12f;
    private const float Straight = 1f;

    [Fact]
    public void AFormationStartsNotHolding()
    {
        Assert.False(new InfantryBrace().IsHolding);
    }

    [Fact]
    public void CavalryChargingInFromAFewSecondsOutMakesItHold()
    {
        var brace = new InfantryBrace();

        Assert.False(brace.Advance(At(0f, distance: 80f, Gallop, Straight)));
        Assert.True(brace.Advance(At(1f, distance: 70f, Gallop, Straight)));
    }

    [Fact]
    public void CavalryRidingPastIsNoReasonToHold()
    {
        var brace = new InfantryBrace();

        Assert.False(brace.Advance(At(0f, distance: 40f, Gallop, heading: 0.4f)));
    }

    [Fact]
    public void CavalryStandingCloseIsNoReasonToHold()
    {
        var brace = new InfantryBrace();

        Assert.False(brace.Advance(At(0f, distance: 10f, cavalrySpeed: 1f, Straight)));
    }

    [Fact]
    public void AHoldLastsThroughTheImpact()
    {
        var brace = Holding(at: 0f);

        Assert.True(brace.Advance(At(4f, distance: 8f, cavalrySpeed: 2f, heading: 0f)));
    }

    [Fact]
    public void AHoldEndsOnceTheHorsemenRideOff()
    {
        var brace = Holding(at: 0f);

        Assert.False(brace.Advance(At(6f, distance: 30f, Gallop, heading: -1f)));
    }

    [Fact]
    public void AHoldNeverOutlastsFifteenSeconds()
    {
        var brace = Holding(at: 0f);

        Assert.True(brace.Advance(At(14.5f, distance: 8f, cavalrySpeed: 2f, heading: 0f)));
        Assert.False(brace.Advance(At(15f, distance: 8f, cavalrySpeed: 2f, heading: 0f)));
    }

    [Fact]
    public void AHoldThatRanItsCourseRestsBeforeHoldingAgain()
    {
        var brace = Holding(at: 0f);
        brace.Advance(At(15f, distance: 8f, cavalrySpeed: 2f, heading: 0f));

        Assert.False(brace.Advance(At(16f, distance: 50f, Gallop, Straight)));
        Assert.True(brace.Advance(At(18f, distance: 50f, Gallop, Straight)));
    }

    [Fact]
    public void ACavalryChargingBackMakesItHoldAgain()
    {
        var brace = Holding(at: 0f);
        brace.Advance(At(6f, distance: 30f, Gallop, heading: -1f));

        Assert.True(brace.Advance(At(30f, distance: 60f, Gallop, Straight)));
    }

    private static InfantryBrace Holding(float at)
    {
        var brace = new InfantryBrace();

        brace.Advance(At(at, distance: 50f, Gallop, Straight));

        Assert.True(brace.IsHolding);
        return brace;
    }

    private static BraceSituation At(float time, float distance, float cavalrySpeed, float heading) =>
        new(time, distance, cavalrySpeed, heading);
}

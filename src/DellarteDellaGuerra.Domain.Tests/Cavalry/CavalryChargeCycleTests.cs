using DellarteDellaGuerra.Domain.Cavalry;

namespace DellarteDellaGuerra.Domain.Tests.Cavalry;

public class CavalryChargeCycleTests
{
    private const float Moving = 0.8f;
    private const float Stalled = 0.1f;

    [Fact]
    public void ACycleStartsCharging()
    {
        Assert.Equal(CavalryChargePhase.Charging, new CavalryChargeCycle().Phase);
    }

    [Fact]
    public void AFormationStillApproachingKeepsCharging()
    {
        var cycle = new CavalryChargeCycle();

        cycle.Advance(At(0f, distance: 80f, Stalled));
        var phase = cycle.Advance(At(30f, distance: 60f, Stalled));

        Assert.Equal(CavalryChargePhase.Charging, phase);
        Assert.Equal(0f, cycle.ContactSeconds(30f));
    }

    [Fact]
    public void ComingOutTheFarSideRidesOut()
    {
        var cycle = new CavalryChargeCycle();

        cycle.Advance(At(0f, distance: 10f, Moving));
        var phase = cycle.Advance(At(4f, distance: 36f, Moving));

        Assert.Equal(CavalryChargePhase.Withdrawing, phase);
    }

    [Fact]
    public void StayingWithinReachKeepsCharging()
    {
        var cycle = new CavalryChargeCycle();

        cycle.Advance(At(0f, distance: 10f, Moving));
        var phase = cycle.Advance(At(4f, distance: 30f, Moving));

        Assert.Equal(CavalryChargePhase.Charging, phase);
        Assert.Equal(4f, cycle.ContactSeconds(4f));
    }

    [Fact]
    public void AFormationBoggedDownRidesOut()
    {
        var cycle = new CavalryChargeCycle();

        cycle.Advance(At(0f, distance: 10f, Stalled));
        var phase = cycle.Advance(At(6f, distance: 10f, Stalled));

        Assert.Equal(CavalryChargePhase.Withdrawing, phase);
    }

    [Fact]
    public void ABriefStallKeepsCharging()
    {
        var cycle = new CavalryChargeCycle();

        cycle.Advance(At(0f, distance: 10f, Stalled));
        var phase = cycle.Advance(At(5f, distance: 10f, Stalled));

        Assert.Equal(CavalryChargePhase.Charging, phase);
    }

    [Fact]
    public void AnyMeleeEndsAfterFifteenSeconds()
    {
        var cycle = new CavalryChargeCycle();

        cycle.Advance(At(0f, distance: 10f, Moving));
        var phase = cycle.Advance(At(15f, distance: 10f, Moving));

        Assert.Equal(CavalryChargePhase.Withdrawing, phase);
    }

    [Fact]
    public void AFightAgainstHorsemenNeverRidesOut()
    {
        var cycle = new CavalryChargeCycle();

        cycle.Advance(At(0f, distance: 10f, Stalled, targetIsMounted: true));
        var phase = cycle.Advance(At(30f, distance: 40f, Stalled, targetIsMounted: true));

        Assert.Equal(CavalryChargePhase.Charging, phase);
    }

    [Fact]
    public void ATargetWithNoRoomToRideOutStaysAMelee()
    {
        var cycle = new CavalryChargeCycle();

        cycle.Advance(At(0f, distance: 10f, Stalled, rideOutReach: 60f));
        var phase = cycle.Advance(At(30f, distance: 10f, Stalled, rideOutReach: 60f));

        Assert.Equal(CavalryChargePhase.Charging, phase);
    }

    [Fact]
    public void AWithdrawEndsOnceMostRidersAreOut()
    {
        var cycle = Withdrawing(at: 4f);

        Assert.Equal(CavalryChargePhase.Withdrawing, cycle.Advance(At(10f, distance: 120f, Moving, runUp: 0.7f)));
        Assert.Equal(CavalryChargePhase.Reforming, cycle.Advance(At(11f, distance: 130f, Moving, runUp: 0.8f)));
    }

    [Fact]
    public void ARestartedCycleChargesAgain()
    {
        var cycle = Withdrawing(at: 4f);

        cycle.Restart(6f);

        Assert.Equal(CavalryChargePhase.Charging, cycle.Phase);
        Assert.Equal(CavalryChargePhase.Charging, cycle.Advance(At(7f, distance: 60f, Moving, runUp: 0.1f)));
    }

    [Fact]
    public void AWithdrawWaitsForRidersStillStuckInTheMelee()
    {
        var cycle = Withdrawing(at: 4f);

        var phase = cycle.Advance(At(120f, distance: 110f, Stalled, runUp: 0.7f));

        Assert.Equal(CavalryChargePhase.Withdrawing, phase);
    }

    [Fact]
    public void AReformWaitsForTheStragglers()
    {
        var cycle = Reforming(at: 20f);

        var phase = cycle.Advance(At(60f, distance: 140f, Moving, runUp: 0.7f));

        Assert.Equal(CavalryChargePhase.Reforming, phase);
    }

    [Fact]
    public void AReformedFormationChargesOnceMostRidersAreOut()
    {
        var cycle = Reforming(at: 20f);

        Assert.Equal(CavalryChargePhase.Reforming, cycle.Advance(At(20.5f, distance: 140f, Moving, runUp: 1f)));
        Assert.Equal(CavalryChargePhase.Charging, cycle.Advance(At(21f, distance: 140f, Moving, runUp: 0.8f)));
    }

    [Fact]
    public void AReformWhoseRidersDriftedOffRidesOutAgain()
    {
        var cycle = Reforming(at: 20f);

        var phase = cycle.Advance(At(40f, distance: 127f, Moving, runUp: 0.4f));

        Assert.Equal(CavalryChargePhase.Withdrawing, phase);
    }

    [Fact]
    public void AReformingFormationChargesAnEnemyThatComesNear()
    {
        var cycle = Reforming(at: 20f);

        var phase = cycle.Advance(At(20.2f, distance: 100f, Moving, runUp: 0.2f, enemyNear: true));

        Assert.Equal(CavalryChargePhase.Charging, phase);
    }

    [Fact]
    public void OnlyANearbyEnemyCutsTheReformShort()
    {
        var cycle = Reforming(at: 20f);

        var phase = cycle.Advance(At(20.5f, distance: 40f, Moving, runUp: 0.9f));

        Assert.Equal(CavalryChargePhase.Reforming, phase);
    }

    [Fact]
    public void ANewChargeStartsWithoutContact()
    {
        var cycle = Reforming(at: 20f);

        cycle.Advance(At(22f, distance: 140f, Moving, runUp: 1f));
        var phase = cycle.Advance(At(30f, distance: 40f, Moving));

        Assert.Equal(CavalryChargePhase.Charging, phase);
        Assert.Equal(0f, cycle.ContactSeconds(30f));
    }

    private static CavalryChargeCycle Withdrawing(float at)
    {
        var cycle = new CavalryChargeCycle();

        cycle.Advance(At(0f, distance: 10f, Moving));
        cycle.Advance(At(at, distance: 40f, Moving));

        Assert.Equal(CavalryChargePhase.Withdrawing, cycle.Phase);
        return cycle;
    }

    private static CavalryChargeCycle Reforming(float at)
    {
        var cycle = Withdrawing(at: 4f);

        cycle.Advance(At(at, distance: 140f, Moving, runUp: 0.95f));

        Assert.Equal(CavalryChargePhase.Reforming, cycle.Phase);
        return cycle;
    }

    private static CavalryChargeSituation At(float time, float distance, float speedRatio,
        bool targetIsMounted = false, float runUp = 0f, bool enemyNear = false, float rideOutReach = 150f) =>
        new(time, distance, speedRatio, targetIsMounted, runUp, enemyNear, rideOutReach);
}

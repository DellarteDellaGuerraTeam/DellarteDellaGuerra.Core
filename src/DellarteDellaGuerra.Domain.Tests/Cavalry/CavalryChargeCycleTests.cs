using DellarteDellaGuerra.Domain.Cavalry;

namespace DellarteDellaGuerra.Domain.Tests.Cavalry;

public class CavalryChargeCycleTests
{
    private const float Moving = 0.8f;
    private const float Stalled = 0.1f;
    private const float Slowing = 0.4f;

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
    public void AWithdrawEndsOnceHalfTheRidersAreOut()
    {
        var cycle = Withdrawing(at: 4f);

        Assert.Equal(CavalryChargePhase.Withdrawing, cycle.Advance(At(10f, distance: 70f, Moving, runUp: 0.4f)));
        Assert.Equal(CavalryChargePhase.Reforming, cycle.Advance(At(11f, distance: 80f, Moving, runUp: 0.5f)));
    }

    [Fact]
    public void AWithdrawGivesUpAfterTwentySeconds()
    {
        var cycle = Withdrawing(at: 4f);

        Assert.Equal(CavalryChargePhase.Withdrawing, cycle.Advance(At(23.5f, distance: 60f, Moving, runUp: 0.1f)));
        Assert.Equal(CavalryChargePhase.Reforming, cycle.Advance(At(24f, distance: 60f, Moving, runUp: 0.1f)));
    }

    [Fact]
    public void AWithdrawThatHasComeToAHaltEnds()
    {
        var cycle = Withdrawing(at: 4f);

        Assert.Equal(CavalryChargePhase.Withdrawing, cycle.Advance(At(6f, distance: 50f, Stalled, runUp: 0.1f)));
        Assert.Equal(CavalryChargePhase.Reforming, cycle.Advance(At(8f, distance: 50f, Stalled, runUp: 0.1f)));
    }

    [Fact]
    public void AWithdrawSlowingOnlyBrieflyKeepsRidingOut()
    {
        var cycle = Withdrawing(at: 4f);

        cycle.Advance(At(9f, distance: 50f, Stalled, runUp: 0.1f));
        cycle.Advance(At(10f, distance: 50f, Moving, runUp: 0.1f));
        cycle.Advance(At(11f, distance: 50f, Stalled, runUp: 0.1f));
        var phase = cycle.Advance(At(12.5f, distance: 50f, Stalled, runUp: 0.1f));

        Assert.Equal(CavalryChargePhase.Withdrawing, phase);
    }

    [Fact]
    public void AReformWaitsBrieflyForTheStragglers()
    {
        var cycle = Reforming(at: 20f);

        var phase = cycle.Advance(At(22f, distance: 100f, Slowing, runUp: 0.5f));

        Assert.Equal(CavalryChargePhase.Reforming, phase);
    }

    [Fact]
    public void AReformedFormationChargesOnceMostRidersAreOut()
    {
        var cycle = Reforming(at: 20f);

        Assert.Equal(CavalryChargePhase.Reforming, cycle.Advance(At(20.5f, distance: 100f, Slowing, runUp: 0.9f)));
        Assert.Equal(CavalryChargePhase.Charging, cycle.Advance(At(21f, distance: 100f, Slowing, runUp: 0.6f)));
    }

    [Fact]
    public void AReformNeverLastsMoreThanFourSeconds()
    {
        var cycle = Reforming(at: 20f);

        Assert.Equal(CavalryChargePhase.Reforming, cycle.Advance(At(23.5f, distance: 100f, Slowing, runUp: 0.2f)));
        Assert.Equal(CavalryChargePhase.Charging, cycle.Advance(At(24f, distance: 100f, Slowing, runUp: 0.2f)));
    }

    [Fact]
    public void AReformingFormationChargesAnEnemyThatComesNear()
    {
        var cycle = Reforming(at: 20f);

        var phase = cycle.Advance(At(20.2f, distance: 100f, Slowing, runUp: 0.2f, enemyNear: true));

        Assert.Equal(CavalryChargePhase.Charging, phase);
    }

    [Fact]
    public void AReformThatHasAllButStoppedChargesAtOnce()
    {
        var cycle = Reforming(at: 20f);

        var phase = cycle.Advance(At(20.2f, distance: 90f, speedRatio: 0.2f, runUp: 0f));

        Assert.Equal(CavalryChargePhase.Charging, phase);
    }

    [Fact]
    public void OnlyANearbyEnemyCutsTheReformShort()
    {
        var cycle = Reforming(at: 20f);

        var phase = cycle.Advance(At(20.5f, distance: 40f, Slowing, runUp: 0.2f));

        Assert.Equal(CavalryChargePhase.Reforming, phase);
    }

    [Fact]
    public void ANewChargeStartsWithoutContact()
    {
        var cycle = Reforming(at: 20f);

        cycle.Advance(At(22f, distance: 100f, Slowing, runUp: 0.9f));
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

        cycle.Advance(At(at, distance: 90f, Moving, runUp: 0.6f));

        Assert.Equal(CavalryChargePhase.Reforming, cycle.Phase);
        return cycle;
    }

    private static CavalryChargeSituation At(float time, float distance, float speedRatio,
        bool targetIsMounted = false, float runUp = 0f, bool enemyNear = false) =>
        new(time, distance, speedRatio, targetIsMounted, runUp, enemyNear);
}

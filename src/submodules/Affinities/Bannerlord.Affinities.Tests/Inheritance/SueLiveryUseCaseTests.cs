using Bannerlord.Affinities.Domain.Estates;
using Bannerlord.Affinities.Domain.Inheritance;
using Bannerlord.Affinities.Tests.EstatesTests;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.InheritanceTests;

public sealed class SueLiveryUseCaseTests
{
    private const string House = "house";
    private const string Heir = "heir";
    private const string Lord = "lord";
    private const string LordHero = "lordH";

    private static Rig SceneWithManorInLivery(int heirGold, int baseline = 0, int rent = 3600)
    {
        var rig = new Rig();
        rig.World.AddHouse(House, Heir, heirGold);
        rig.World.AddHouse(Lord, LordHero, 0);
        rig.World.LordBySettlement["v1"] = Lord;
        rig.Manors.Save(ManorScene.Lesser("m1", House, rent) with
        {
            Status = ManorStatus.InLivery,
            GuardianClanId = Lord,
            LiveryServiceBaseline = baseline
        });

        return rig;
    }

    [Fact]
    public void ReliefOf_IsOneYearsRent_ForAnyManor()
    {
        var rig = SceneWithManorInLivery(0);

        int relief = rig.SueLivery.ReliefOf(ManorScene.Lesser("m1", House, 3600));

        Assert.Equal(3600, relief);
    }

    [Fact]
    public void ServiceOwedFor_IsTwentyDays_WhenTheHeirHasServedNothingSinceTheDeath()
    {
        var rig = SceneWithManorInLivery(0);

        int owed = rig.SueLivery.ServiceOwedFor(Heir, rig.Manors.Find("m1")!);

        Assert.Equal(20, owed);
    }

    [Fact]
    public void ServiceOwedFor_CountsDownFromTwenty_ForDaysServedToTheGuardianSinceTheDeath()
    {
        var rig = SceneWithManorInLivery(0, baseline: 10);
        rig.ServiceRoll.Set(Heir, Lord, 15);

        int owed = rig.SueLivery.ServiceOwedFor(Heir, rig.Manors.Find("m1")!);

        Assert.Equal(15, owed);
    }

    [Fact]
    public void ServiceOwedFor_IgnoresDaysServedBeforeTheDeath_ForTheBaseline()
    {
        var rig = SceneWithManorInLivery(0, baseline: 30);
        rig.ServiceRoll.Set(Heir, Lord, 30);

        int owed = rig.SueLivery.ServiceOwedFor(Heir, rig.Manors.Find("m1")!);

        Assert.Equal(20, owed);
    }

    [Fact]
    public void ServiceOwedFor_IgnoresDaysServedToOtherLords_ForTheGuardiansManor()
    {
        var rig = SceneWithManorInLivery(0);
        rig.ServiceRoll.Set(Heir, "someoneElse", 50);

        int owed = rig.SueLivery.ServiceOwedFor(Heir, rig.Manors.Find("m1")!);

        Assert.Equal(20, owed);
    }

    [Fact]
    public void ServiceOwedFor_IsOne_WhenNineteenDaysHaveBeenServed()
    {
        var rig = SceneWithManorInLivery(0);
        rig.ServiceRoll.Set(Heir, Lord, 19);

        int owed = rig.SueLivery.ServiceOwedFor(Heir, rig.Manors.Find("m1")!);

        Assert.Equal(1, owed);
    }

    [Fact]
    public void ServiceOwedFor_IsZero_WhenTwentyDaysHaveBeenServed()
    {
        var rig = SceneWithManorInLivery(0);
        rig.ServiceRoll.Set(Heir, Lord, 20);

        int owed = rig.SueLivery.ServiceOwedFor(Heir, rig.Manors.Find("m1")!);

        Assert.Equal(0, owed);
    }

    [Fact]
    public void ServiceOwedFor_NeverGoesBelowZero_WhenMoreThanTwentyDaysHaveBeenServed()
    {
        var rig = SceneWithManorInLivery(0);
        rig.ServiceRoll.Set(Heir, Lord, 45);

        int owed = rig.SueLivery.ServiceOwedFor(Heir, rig.Manors.Find("m1")!);

        Assert.Equal(0, owed);
    }

    [Fact]
    public void ServiceOwedFor_IsZero_ForAManorWithNoGuardian()
    {
        var rig = SceneWithManorInLivery(0);
        Manor unguarded = rig.Manors.Find("m1")! with { GuardianClanId = null };

        int owed = rig.SueLivery.ServiceOwedFor(Heir, unguarded);

        Assert.Equal(0, owed);
    }

    [Fact]
    public void PayRelief_DeliversTheManor_WhenTheHeirPaysAYearsRent()
    {
        var rig = SceneWithManorInLivery(5000);

        LiveryResult result = rig.SueLivery.PayRelief(Heir, House, "m1");

        Manor manor = rig.Manors.Find("m1")!;
        Assert.Equal(LiveryResult.Delivered, result);
        Assert.Equal(ManorStatus.Held, manor.Status);
        Assert.Null(manor.GuardianClanId);
        Assert.Equal(0, manor.LiveryServiceBaseline);
        Assert.Equal(House, manor.HolderClanId);
    }

    [Fact]
    public void PayRelief_TakesTheReliefFromTheHeir_WhenTheManorIsDelivered()
    {
        var rig = SceneWithManorInLivery(5000);

        rig.SueLivery.PayRelief(Heir, House, "m1");

        Assert.Equal(1400, rig.World.GoldOf(Heir));
    }

    [Fact]
    public void PayRelief_PaysTheReliefToTheGuardiansHead_WhenTheManorIsDelivered()
    {
        var rig = SceneWithManorInLivery(5000);

        rig.SueLivery.PayRelief(Heir, House, "m1");

        Assert.Equal(3600, rig.World.GoldOf(LordHero));
    }

    [Fact]
    public void PayRelief_DeliversTheManor_WhenTheHeirHasExactlyTheRelief()
    {
        var rig = SceneWithManorInLivery(3600);

        LiveryResult result = rig.SueLivery.PayRelief(Heir, House, "m1");

        Assert.Equal(LiveryResult.Delivered, result);
        Assert.Equal(0, rig.World.GoldOf(Heir));
    }

    [Fact]
    public void PayRelief_ReturnsCannotAfford_WhenTheHeirIsOneGoldShort()
    {
        var rig = SceneWithManorInLivery(3599);

        LiveryResult result = rig.SueLivery.PayRelief(Heir, House, "m1");

        Assert.Equal(LiveryResult.CannotAfford, result);
    }

    [Fact]
    public void PayRelief_ChangesNothing_WhenTheHeirCannotAfford()
    {
        var rig = SceneWithManorInLivery(3599);

        rig.SueLivery.PayRelief(Heir, House, "m1");

        Assert.Equal(ManorStatus.InLivery, rig.Manors.Find("m1")!.Status);
        Assert.Equal(3599, rig.World.GoldOf(Heir));
        Assert.Equal(0, rig.World.GoldOf(LordHero));
    }

    [Fact]
    public void PayRelief_DeliversTheManor_WhenTheGuardianHasNoHead()
    {
        var rig = SceneWithManorInLivery(5000);
        rig.World.HeadByClan.Remove(Lord);

        LiveryResult result = rig.SueLivery.PayRelief(Heir, House, "m1");

        Assert.Equal(LiveryResult.Delivered, result);
        Assert.Equal(ManorStatus.Held, rig.Manors.Find("m1")!.Status);
    }

    [Fact]
    public void PayRelief_ReturnsNotInLivery_WhenTheManorDoesNotExist()
    {
        var rig = SceneWithManorInLivery(5000);

        LiveryResult result = rig.SueLivery.PayRelief(Heir, House, "missing");

        Assert.Equal(LiveryResult.NotInLivery, result);
    }

    [Fact]
    public void PayRelief_ReturnsNotInLivery_WhenTheManorIsHeldOutright()
    {
        var rig = SceneWithManorInLivery(5000);
        rig.Manors.Save(rig.Manors.Find("m1")! with { Status = ManorStatus.Held });

        LiveryResult result = rig.SueLivery.PayRelief(Heir, House, "m1");

        Assert.Equal(LiveryResult.NotInLivery, result);
        Assert.Equal(5000, rig.World.GoldOf(Heir));
    }

    [Fact]
    public void PayRelief_ReturnsNotInLivery_WhenTheManorIsStillInWardship()
    {
        var rig = SceneWithManorInLivery(5000);
        rig.Manors.Save(rig.Manors.Find("m1")! with { Status = ManorStatus.InWardship });

        LiveryResult result = rig.SueLivery.PayRelief(Heir, House, "m1");

        Assert.Equal(LiveryResult.NotInLivery, result);
    }

    [Fact]
    public void PayRelief_ReturnsNotInLivery_WhenTheManorBelongsToAnotherHouse()
    {
        var rig = SceneWithManorInLivery(5000);

        LiveryResult result = rig.SueLivery.PayRelief(Heir, "other", "m1");

        Assert.Equal(LiveryResult.NotInLivery, result);
    }

    [Fact]
    public void ByService_DeliversTheManor_WhenTwentyDaysHaveBeenServed()
    {
        var rig = SceneWithManorInLivery(0, baseline: 5);
        rig.ServiceRoll.Set(Heir, Lord, 25);

        LiveryResult result = rig.SueLivery.ByService(Heir, House, "m1");

        Manor manor = rig.Manors.Find("m1")!;
        Assert.Equal(LiveryResult.Delivered, result);
        Assert.Equal(ManorStatus.Held, manor.Status);
        Assert.Null(manor.GuardianClanId);
        Assert.Equal(0, manor.LiveryServiceBaseline);
    }

    [Fact]
    public void ByService_TakesNoGold_WhenTheManorIsDelivered()
    {
        var rig = SceneWithManorInLivery(1000, baseline: 0);
        rig.ServiceRoll.Set(Heir, Lord, 20);

        rig.SueLivery.ByService(Heir, House, "m1");

        Assert.Equal(1000, rig.World.GoldOf(Heir));
        Assert.Equal(0, rig.World.GoldOf(LordHero));
    }

    [Fact]
    public void ByService_ReturnsServiceOwed_WhenNothingHasBeenServed()
    {
        var rig = SceneWithManorInLivery(0);

        LiveryResult result = rig.SueLivery.ByService(Heir, House, "m1");

        Assert.Equal(LiveryResult.ServiceOwed, result);
        Assert.Equal(ManorStatus.InLivery, rig.Manors.Find("m1")!.Status);
    }

    [Fact]
    public void ByService_ReturnsServiceOwed_WhenNineteenDaysHaveBeenServed()
    {
        var rig = SceneWithManorInLivery(0);
        rig.ServiceRoll.Set(Heir, Lord, 19);

        LiveryResult result = rig.SueLivery.ByService(Heir, House, "m1");

        Assert.Equal(LiveryResult.ServiceOwed, result);
    }

    [Fact]
    public void ByService_DeliversTheManor_WhenExactlyTwentyDaysHaveBeenServed()
    {
        var rig = SceneWithManorInLivery(0);
        rig.ServiceRoll.Set(Heir, Lord, 20);

        LiveryResult result = rig.SueLivery.ByService(Heir, House, "m1");

        Assert.Equal(LiveryResult.Delivered, result);
    }

    [Fact]
    public void ByService_ReturnsServiceOwed_WhenTheDaysWereServedBeforeTheDeath()
    {
        var rig = SceneWithManorInLivery(0, baseline: 40);
        rig.ServiceRoll.Set(Heir, Lord, 40);

        LiveryResult result = rig.SueLivery.ByService(Heir, House, "m1");

        Assert.Equal(LiveryResult.ServiceOwed, result);
    }

    [Fact]
    public void ByService_ReturnsNotInLivery_WhenTheManorIsInWardship()
    {
        var rig = SceneWithManorInLivery(0);
        rig.ServiceRoll.Set(Heir, Lord, 99);
        rig.Manors.Save(rig.Manors.Find("m1")! with { Status = ManorStatus.InWardship });

        LiveryResult result = rig.SueLivery.ByService(Heir, House, "m1");

        Assert.Equal(LiveryResult.NotInLivery, result);
    }

    [Fact]
    public void ByService_ReturnsNotInLivery_WhenTheManorDoesNotExist()
    {
        var rig = SceneWithManorInLivery(0);

        LiveryResult result = rig.SueLivery.ByService(Heir, House, "missing");

        Assert.Equal(LiveryResult.NotInLivery, result);
    }

    [Fact]
    public void ByService_ReturnsNotInLivery_WhenTheManorBelongsToAnotherHouse()
    {
        var rig = SceneWithManorInLivery(0);
        rig.ServiceRoll.Set(Heir, Lord, 99);

        LiveryResult result = rig.SueLivery.ByService(Heir, "other", "m1");

        Assert.Equal(LiveryResult.NotInLivery, result);
    }
}

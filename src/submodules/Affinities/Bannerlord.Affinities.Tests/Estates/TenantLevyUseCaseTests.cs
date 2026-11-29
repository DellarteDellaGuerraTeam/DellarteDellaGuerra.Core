using Bannerlord.Affinities.Domain.Estates;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.EstatesTests;

public sealed class TenantLevyUseCaseTests
{
    private static Rig SceneWithManor(int rent = 3600)
    {
        var rig = ManorScene.Create();
        rig.Manors.Save(ManorScene.Lesser("m1", ManorScene.Holder, rent));

        return rig;
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(599, 1)]
    [InlineData(600, 1)]
    [InlineData(1199, 1)]
    [InlineData(1200, 2)]
    [InlineData(3600, 6)]
    [InlineData(7200, 12)]
    public void Execute_CallsUpRentOverSixHundredMen_WithAtLeastOne(int rent, int expected)
    {
        var rig = SceneWithManor(rent);

        int men = rig.TenantLevy.Execute(ManorScene.Holder, ManorScene.Village, 10f);

        Assert.Equal(expected, men);
    }

    [Theory]
    [InlineData(7200)]
    [InlineData(7800)]
    [InlineData(30000)]
    public void Execute_CallsUpNoMoreThanTwelveMen_FromOneManor(int rent)
    {
        var rig = SceneWithManor(rent);

        int men = rig.TenantLevy.Execute(ManorScene.Holder, ManorScene.Village, 10f);

        Assert.Equal(12, men);
    }

    [Fact]
    public void Available_CallsUpNoMoreThanTwelveMen_FromOneManor()
    {
        var rig = SceneWithManor(30000);

        int men = rig.TenantLevy.Available(ManorScene.Holder, ManorScene.Village, 10f);

        Assert.Equal(12, men);
    }

    [Fact]
    public void Execute_SumsTheMenOfEveryManorTheHouseHoldsInTheVillage_ForSeveralManors()
    {
        var rig = SceneWithManor(3600);
        rig.Manors.Save(ManorScene.Lesser("m2", ManorScene.Holder, 7200));

        int men = rig.TenantLevy.Execute(ManorScene.Holder, ManorScene.Village, 10f);

        Assert.Equal(18, men);
    }

    [Fact]
    public void Execute_RecordsTheLevyDay_WhenTenantsAreCalledUp()
    {
        var rig = SceneWithManor();

        rig.TenantLevy.Execute(ManorScene.Holder, ManorScene.Village, 10f);

        Assert.Equal(10f, rig.Manors.Find("m1")!.LastLevyDay);
    }

    [Fact]
    public void Execute_ReturnsNobody_OnTheSameDayAgain()
    {
        var rig = SceneWithManor();
        rig.TenantLevy.Execute(ManorScene.Holder, ManorScene.Village, 10f);

        int men = rig.TenantLevy.Execute(ManorScene.Holder, ManorScene.Village, 10f);

        Assert.Equal(0, men);
    }

    [Fact]
    public void Execute_ReturnsNobody_TwentyDaysAfterTheLastLevy()
    {
        var rig = SceneWithManor();
        rig.TenantLevy.Execute(ManorScene.Holder, ManorScene.Village, 10f);

        int men = rig.TenantLevy.Execute(ManorScene.Holder, ManorScene.Village, 30f);

        Assert.Equal(0, men);
    }

    [Fact]
    public void Execute_CallsTheTenantsUpAgain_TwentyOneDaysAfterTheLastLevy()
    {
        var rig = SceneWithManor();
        rig.TenantLevy.Execute(ManorScene.Holder, ManorScene.Village, 10f);

        int men = rig.TenantLevy.Execute(ManorScene.Holder, ManorScene.Village, 31f);

        Assert.Equal(6, men);
        Assert.Equal(31f, rig.Manors.Find("m1")!.LastLevyDay);
    }

    [Fact]
    public void Execute_CallsUpOnlyTheManorsThatAreReady_WhenOneWasLeviedRecently()
    {
        var rig = SceneWithManor(3600);
        rig.Manors.Save(ManorScene.Lesser("m2", ManorScene.Holder, 1200) with { LastLevyDay = 25f });

        int men = rig.TenantLevy.Execute(ManorScene.Holder, ManorScene.Village, 30f);

        Assert.Equal(6, men);
    }

    [Fact]
    public void Execute_LeavesTheLevyDayAlone_WhenNothingIsCalledUp()
    {
        var rig = SceneWithManor();
        rig.Manors.Save(ManorScene.Lesser("m1", ManorScene.Holder) with { LastLevyDay = 5f });

        rig.TenantLevy.Execute(ManorScene.Holder, ManorScene.Village, 10f);

        Assert.Equal(5f, rig.Manors.Find("m1")!.LastLevyDay);
    }

    [Fact]
    public void Execute_ReturnsNobody_ForManorsInAnotherVillage()
    {
        var rig = SceneWithManor();

        int men = rig.TenantLevy.Execute(ManorScene.Holder, "v2", 10f);

        Assert.Equal(0, men);
    }

    [Fact]
    public void Execute_ReturnsNobody_ForManorsHeldByAnotherHouse()
    {
        var rig = SceneWithManor();

        int men = rig.TenantLevy.Execute(ManorScene.Lord, ManorScene.Village, 10f);

        Assert.Equal(0, men);
        Assert.Null(rig.Manors.Find("m1")!.LastLevyDay);
    }

    [Theory]
    [InlineData(ManorStatus.InLivery)]
    [InlineData(ManorStatus.InWardship)]
    public void Execute_ReturnsNobody_ForAManorInLiveryOrWardship(ManorStatus status)
    {
        var rig = SceneWithManor();
        rig.Manors.Save(ManorScene.Lesser("m1", ManorScene.Holder) with { Status = status, GuardianClanId = ManorScene.Lord });

        int men = rig.TenantLevy.Execute(ManorScene.Holder, ManorScene.Village, 10f);

        Assert.Equal(0, men);
    }

    [Fact]
    public void Execute_ReturnsNobody_WhenTheVillageIsRavaged()
    {
        var rig = SceneWithManor();
        rig.World.RavagedVillages.Add(ManorScene.Village);

        int men = rig.TenantLevy.Execute(ManorScene.Holder, ManorScene.Village, 10f);

        Assert.Equal(0, men);
    }

    [Fact]
    public void Execute_ReturnsNobody_WhenTheHolderIsAtWarWithTheLord()
    {
        var rig = SceneWithManor();
        rig.World.SetAtWar(ManorScene.Holder, ManorScene.Lord);

        int men = rig.TenantLevy.Execute(ManorScene.Holder, ManorScene.Village, 10f);

        Assert.Equal(0, men);
    }

    [Fact]
    public void Execute_ReturnsNobody_ForChurchLand()
    {
        var rig = SceneWithManor();
        rig.Manors.Save(ManorScene.Lesser("m1", ManorScene.Holder) with { IsChurchLand = true });

        int men = rig.TenantLevy.Execute(ManorScene.Holder, ManorScene.Village, 10f);

        Assert.Equal(0, men);
    }

    [Fact]
    public void Available_CountsTheMenTheHouseCouldCallUp_ForItsManors()
    {
        var rig = SceneWithManor(3600);
        rig.Manors.Save(ManorScene.Lesser("m2", ManorScene.Holder, 1200));

        int men = rig.TenantLevy.Available(ManorScene.Holder, ManorScene.Village, 10f);

        Assert.Equal(8, men);
    }

    [Fact]
    public void Available_CallsNobodyUp_WhenAskedBeforeALevy()
    {
        var rig = SceneWithManor();

        rig.TenantLevy.Available(ManorScene.Holder, ManorScene.Village, 10f);

        Assert.Null(rig.Manors.Find("m1")!.LastLevyDay);
    }

    [Fact]
    public void Available_AgreesWithTheLevy_ForTheSameDay()
    {
        var rig = SceneWithManor(7200);
        int available = rig.TenantLevy.Available(ManorScene.Holder, ManorScene.Village, 10f);

        int men = rig.TenantLevy.Execute(ManorScene.Holder, ManorScene.Village, 10f);

        Assert.Equal(available, men);
    }

    [Fact]
    public void Available_ReturnsNobody_ForTwentyDaysAfterALevy()
    {
        var rig = SceneWithManor();
        rig.TenantLevy.Execute(ManorScene.Holder, ManorScene.Village, 10f);

        int men = rig.TenantLevy.Available(ManorScene.Holder, ManorScene.Village, 30f);

        Assert.Equal(0, men);
    }

    [Fact]
    public void Available_ReturnsMen_TwentyOneDaysAfterALevy()
    {
        var rig = SceneWithManor();
        rig.TenantLevy.Execute(ManorScene.Holder, ManorScene.Village, 10f);

        int men = rig.TenantLevy.Available(ManorScene.Holder, ManorScene.Village, 31f);

        Assert.Equal(6, men);
    }

    [Fact]
    public void Available_ReturnsNobody_ForAHouseThatDoesNotCollectTheRent()
    {
        var rig = SceneWithManor();
        rig.World.SetAtWar(ManorScene.Holder, ManorScene.Lord);

        int men = rig.TenantLevy.Available(ManorScene.Holder, ManorScene.Village, 10f);

        Assert.Equal(0, men);
    }
}

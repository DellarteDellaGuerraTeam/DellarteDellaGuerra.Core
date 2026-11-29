using Bannerlord.Affinities.Domain.Estates;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.EstatesTests;

public sealed class SellManorUseCaseTests
{
    private const int Proceeds = 7200;

    private static Rig SceneWithHeldManor(int lordGold = 10000)
    {
        var rig = ManorScene.Create(holderGold: 100, lordGold: lordGold);
        rig.Manors.Save(ManorScene.Lesser("m1", ManorScene.Holder, 3600));

        return rig;
    }

    [Fact]
    public void ProceedsOf_IsTwoYearsRent_ForAnyManor()
    {
        var rig = SceneWithHeldManor();

        int proceeds = rig.SellManor.ProceedsOf(ManorScene.Lesser("m1", ManorScene.Holder, 3600));

        Assert.Equal(Proceeds, proceeds);
    }

    [Fact]
    public void Execute_ReturnsSold_WhenTheHolderSellsAHeldManor()
    {
        var rig = SceneWithHeldManor();

        SaleResult result = rig.SellManor.Execute(ManorScene.Holder, "m1");

        Assert.Equal(SaleResult.Sold, result);
    }

    [Fact]
    public void Execute_PaysTheProceedsToTheSellersHead_WhenTheManorIsSold()
    {
        var rig = SceneWithHeldManor();

        rig.SellManor.Execute(ManorScene.Holder, "m1");

        Assert.Equal(100 + Proceeds, rig.World.GoldOf(ManorScene.HolderHero));
    }

    [Fact]
    public void Execute_TakesTheProceedsFromTheLordsHead_WhenTheManorIsSold()
    {
        var rig = SceneWithHeldManor(lordGold: 10000);

        rig.SellManor.Execute(ManorScene.Holder, "m1");

        Assert.Equal(10000 - Proceeds, rig.World.GoldOf(ManorScene.LordHero));
    }

    [Fact]
    public void Execute_CreatesNoGold_WhenTheManorIsSold()
    {
        var rig = SceneWithHeldManor();
        int before = rig.World.GoldOf(ManorScene.HolderHero) + rig.World.GoldOf(ManorScene.LordHero);

        rig.SellManor.Execute(ManorScene.Holder, "m1");

        Assert.Equal(before, rig.World.GoldOf(ManorScene.HolderHero) + rig.World.GoldOf(ManorScene.LordHero));
    }

    [Fact]
    public void Execute_ReturnsTheManorToTheLordOfTheVillage_WhenTheManorIsSold()
    {
        var rig = SceneWithHeldManor();

        rig.SellManor.Execute(ManorScene.Holder, "m1");

        Assert.Equal(ManorScene.Lord, rig.Manors.Find("m1")!.HolderClanId);
    }

    [Fact]
    public void Execute_ReturnsTheManorToTheCurrentLordAndTakesHisGold_WhenTheLordshipHasChanged()
    {
        var rig = SceneWithHeldManor();
        rig.World.AddHouse("newlord", "newlordH", 9000);
        rig.World.LordBySettlement[ManorScene.Village] = "newlord";

        SaleResult result = rig.SellManor.Execute(ManorScene.Holder, "m1");

        Assert.Equal(SaleResult.Sold, result);
        Assert.Equal("newlord", rig.Manors.Find("m1")!.HolderClanId);
        Assert.Equal(9000 - Proceeds, rig.World.GoldOf("newlordH"));
        Assert.Equal(10000, rig.World.GoldOf(ManorScene.LordHero));
    }

    [Fact]
    public void Execute_ClearsTheHostileClock_WhenTheManorIsSold()
    {
        var rig = SceneWithHeldManor();
        rig.Manors.Save(ManorScene.Lesser("m1", ManorScene.Holder) with { HostileSinceDay = 3f });

        rig.SellManor.Execute(ManorScene.Holder, "m1");

        Assert.Null(rig.Manors.Find("m1")!.HostileSinceDay);
    }

    [Fact]
    public void Execute_ReturnsSold_WhenTheLordHasExactlyTheProceeds()
    {
        var rig = SceneWithHeldManor(lordGold: Proceeds);

        SaleResult result = rig.SellManor.Execute(ManorScene.Holder, "m1");

        Assert.Equal(SaleResult.Sold, result);
        Assert.Equal(0, rig.World.GoldOf(ManorScene.LordHero));
        Assert.Equal(ManorScene.Lord, rig.Manors.Find("m1")!.HolderClanId);
    }

    [Fact]
    public void Execute_ReturnsLordCannotPay_WhenTheLordIsOneGoldShort()
    {
        var rig = SceneWithHeldManor(lordGold: Proceeds - 1);

        SaleResult result = rig.SellManor.Execute(ManorScene.Holder, "m1");

        Assert.Equal(SaleResult.LordCannotPay, result);
    }

    [Fact]
    public void Execute_ChangesNothing_WhenTheLordIsOneGoldShort()
    {
        var rig = SceneWithHeldManor(lordGold: Proceeds - 1);

        rig.SellManor.Execute(ManorScene.Holder, "m1");

        Assert.Equal(ManorScene.Holder, rig.Manors.Find("m1")!.HolderClanId);
        Assert.Equal(100, rig.World.GoldOf(ManorScene.HolderHero));
        Assert.Equal(Proceeds - 1, rig.World.GoldOf(ManorScene.LordHero));
    }

    [Fact]
    public void Execute_KeepsTheHostileClock_WhenTheLordCannotPay()
    {
        var rig = SceneWithHeldManor(lordGold: 0);
        rig.Manors.Save(ManorScene.Lesser("m1", ManorScene.Holder) with { HostileSinceDay = 3f });

        rig.SellManor.Execute(ManorScene.Holder, "m1");

        Assert.Equal(3f, rig.Manors.Find("m1")!.HostileSinceDay);
    }

    [Fact]
    public void Execute_ReturnsLordCannotPay_WhenTheVillageHasNoLord()
    {
        var rig = SceneWithHeldManor();
        rig.World.LordBySettlement.Remove(ManorScene.Village);

        SaleResult result = rig.SellManor.Execute(ManorScene.Holder, "m1");

        Assert.Equal(SaleResult.LordCannotPay, result);
        Assert.Equal(ManorScene.Holder, rig.Manors.Find("m1")!.HolderClanId);
        Assert.Equal(100, rig.World.GoldOf(ManorScene.HolderHero));
    }

    [Fact]
    public void Execute_ReturnsLordCannotPay_WhenTheLordHouseHasNoHead()
    {
        var rig = SceneWithHeldManor();
        rig.World.HeadByClan.Remove(ManorScene.Lord);

        SaleResult result = rig.SellManor.Execute(ManorScene.Holder, "m1");

        Assert.Equal(SaleResult.LordCannotPay, result);
        Assert.Equal(ManorScene.Holder, rig.Manors.Find("m1")!.HolderClanId);
        Assert.Equal(100, rig.World.GoldOf(ManorScene.HolderHero));
    }

    [Fact]
    public void Execute_ReturnsLordCannotPay_WhenTheSellerIsTheLordOfTheVillage()
    {
        var rig = ManorScene.Create(holderGold: 100, lordGold: 100000);
        rig.Manors.Save(ManorScene.Lesser("m1", ManorScene.Lord, 3600));

        SaleResult result = rig.SellManor.Execute(ManorScene.Lord, "m1");

        Assert.Equal(SaleResult.LordCannotPay, result);
        Assert.Equal(ManorScene.Lord, rig.Manors.Find("m1")!.HolderClanId);
        Assert.Equal(100000, rig.World.GoldOf(ManorScene.LordHero));
    }

    [Fact]
    public void Execute_ReturnsNotYours_WhenTheManorDoesNotExist()
    {
        var rig = SceneWithHeldManor();

        SaleResult result = rig.SellManor.Execute(ManorScene.Holder, "missing");

        Assert.Equal(SaleResult.NotYours, result);
    }

    [Fact]
    public void Execute_ReturnsNotYours_WhenTheSellerHouseHasNoHead()
    {
        var rig = SceneWithHeldManor();
        rig.World.HeadByClan.Remove(ManorScene.Holder);

        SaleResult result = rig.SellManor.Execute(ManorScene.Holder, "m1");

        Assert.Equal(SaleResult.NotYours, result);
    }

    [Fact]
    public void Execute_ReturnsNotYours_ForTheDemesne()
    {
        var rig = SceneWithHeldManor();
        rig.Manors.Save(ManorScene.Demesne("d1", ManorScene.Holder));

        SaleResult result = rig.SellManor.Execute(ManorScene.Holder, "d1");

        Assert.Equal(SaleResult.NotYours, result);
    }

    [Fact]
    public void Execute_ReturnsNotYours_ForChurchLand()
    {
        var rig = SceneWithHeldManor();
        rig.Manors.Save(ManorScene.Lesser("c1", null) with { IsChurchLand = true });

        SaleResult result = rig.SellManor.Execute(ManorScene.Holder, "c1");

        Assert.Equal(SaleResult.NotYours, result);
    }

    [Fact]
    public void Execute_ReturnsNotYours_WhenTheSellerIsNotTheHolder()
    {
        var rig = SceneWithHeldManor();

        SaleResult result = rig.SellManor.Execute(ManorScene.Lord, "m1");

        Assert.Equal(SaleResult.NotYours, result);
    }

    [Theory]
    [InlineData(ManorStatus.InLivery)]
    [InlineData(ManorStatus.InWardship)]
    public void Execute_ReturnsNotYours_ForAManorInLiveryOrWardship(ManorStatus status)
    {
        var rig = SceneWithHeldManor();
        rig.Manors.Save(ManorScene.Lesser("m1", ManorScene.Holder) with { Status = status, GuardianClanId = ManorScene.Lord });

        SaleResult result = rig.SellManor.Execute(ManorScene.Holder, "m1");

        Assert.Equal(SaleResult.NotYours, result);
    }

    [Fact]
    public void Execute_ReturnsNotYours_WhenTheManorIsNotTheSellersAndTheLordCannotPay()
    {
        var rig = SceneWithHeldManor(lordGold: 0);

        SaleResult result = rig.SellManor.Execute(ManorScene.Lord, "m1");

        Assert.Equal(SaleResult.NotYours, result);
    }

    [Fact]
    public void Execute_ChangesNothing_WhenTheSaleIsRefusedAsNotYours()
    {
        var rig = SceneWithHeldManor();

        rig.SellManor.Execute(ManorScene.Lord, "m1");

        Assert.Equal(ManorScene.Holder, rig.Manors.Find("m1")!.HolderClanId);
        Assert.Equal(100, rig.World.GoldOf(ManorScene.HolderHero));
        Assert.Equal(10000, rig.World.GoldOf(ManorScene.LordHero));
    }
}

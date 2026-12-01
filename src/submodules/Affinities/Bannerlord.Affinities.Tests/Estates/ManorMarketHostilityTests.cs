using Bannerlord.Affinities.Domain.Estates;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.EstatesTests;

/// <summary>The house "buyer" has gold to spare, and the manor "m1" in the village "v1" is the holder's.</summary>
public sealed class ManorMarketHostilityTests
{
    private const string Buyer = "buyer";
    private const string BuyerHero = "buyerH";
    private const int Gold = 10000000;

    private readonly Rig _rig = ManorScene.Create(holderGold: 100, lordGold: Gold);

    public ManorMarketHostilityTests()
    {
        _rig.World.AddHouse(Buyer, BuyerHero, Gold);
        _rig.Manors.Save(ManorScene.Lesser("m1", ManorScene.Holder, 3600));
    }

    [Fact]
    public void Execute_ReturnsLordHostile_WhenTheBuyerIsAtWarWithTheLordOfTheVillage()
    {
        _rig.World.SetAtWar(Buyer, ManorScene.Lord);

        PurchaseResult result = _rig.PurchaseManor.Execute(Buyer, "m1");

        Assert.Equal(PurchaseResult.LordHostile, result);
        Assert.Equal(ManorScene.Holder, _rig.Manors.Find("m1")!.HolderClanId);
        Assert.Equal(Gold, _rig.World.GoldOf(BuyerHero));
    }

    [Fact]
    public void Refusal_IsSellerHostile_BeforeLordHostile()
    {
        _rig.World.SetAtWar(Buyer, ManorScene.Lord);
        _rig.World.SetAtWar(Buyer, ManorScene.Holder);

        Assert.Equal(PurchaseResult.SellerHostile, _rig.PurchaseManor.Refusal(Buyer, _rig.Manors.Find("m1")!));
    }

    [Fact]
    public void Refusal_IsLordHostile_BeforeCannotAfford()
    {
        _rig.World.Gold[BuyerHero] = 0;
        _rig.World.SetAtWar(Buyer, ManorScene.Lord);

        Assert.Equal(PurchaseResult.LordHostile, _rig.PurchaseManor.Refusal(Buyer, _rig.Manors.Find("m1")!));
    }

    [Fact]
    public void Execute_Buys_WhenTheVillageHasNoLordToBeAtWarWith()
    {
        _rig.World.LordBySettlement.Remove(ManorScene.Village);

        Assert.Equal(PurchaseResult.Bought, _rig.PurchaseManor.Execute(Buyer, "m1"));
    }

    [Fact]
    public void Execute_BuysNothingInAVillage_WhoseLordTheBuyingLordIsAtWarWith()
    {
        _rig.World.SetAtWar(Buyer, ManorScene.Lord);

        IReadOnlyList<Manor> bought = _rig.LordsBuyManors.Execute(new[] { Buyer }, null);

        Assert.Empty(bought);
        Assert.Equal(ManorScene.Holder, _rig.Manors.Find("m1")!.HolderClanId);
    }

    [Fact]
    public void Execute_BuysTheManorOfAnotherVillageInstead_WhenTheLordOfTheDearerOneIsAnEnemy()
    {
        _rig.World.AddHouse("other-lord", "other-lordH");
        _rig.World.LordBySettlement["v2"] = "other-lord";
        _rig.Manors.Save(ManorScene.Lesser("m2", ManorScene.Holder, 1200, "v2"));
        _rig.World.SetAtWar(Buyer, ManorScene.Lord);

        IReadOnlyList<Manor> bought = _rig.LordsBuyManors.Execute(new[] { Buyer }, null);

        Assert.Equal("m2", Assert.Single(bought).Id);
    }

    [Fact]
    public void Execute_ReturnsAtWarWithLord_WhenTheSellerIsAtWarWithTheLordOfTheVillage()
    {
        _rig.World.SetAtWar(ManorScene.Holder, ManorScene.Lord);

        SaleResult result = _rig.SellManor.Execute(ManorScene.Holder, "m1");

        Assert.Equal(SaleResult.AtWarWithLord, result);
        Assert.Equal(ManorScene.Holder, _rig.Manors.Find("m1")!.HolderClanId);
        Assert.Equal(100, _rig.World.GoldOf(ManorScene.HolderHero));
        Assert.Equal(Gold, _rig.World.GoldOf(ManorScene.LordHero));
    }

    [Fact]
    public void Refusal_IsAtWarWithLord_BeforeLordCannotPay()
    {
        _rig.World.Gold[ManorScene.LordHero] = 0;
        _rig.World.SetAtWar(ManorScene.Holder, ManorScene.Lord);

        Assert.Equal(SaleResult.AtWarWithLord, _rig.SellManor.Refusal(ManorScene.Holder, _rig.Manors.Find("m1")!));
    }

    [Fact]
    public void Refusal_IsNull_WhenTheSaleWouldGoThrough()
    {
        Assert.Null(_rig.SellManor.Refusal(ManorScene.Holder, _rig.Manors.Find("m1")!));
    }

    [Fact]
    public void Refusal_IsLordCannotPay_WhenTheLordIsShortOfTheProceeds()
    {
        _rig.World.Gold[ManorScene.LordHero] = 7199;

        Assert.Equal(SaleResult.LordCannotPay, _rig.SellManor.Refusal(ManorScene.Holder, _rig.Manors.Find("m1")!));
    }

    [Fact]
    public void Execute_ReturnsNotYours_ForChurchLandALaymanHolds()
    {
        _rig.Manors.Save(ManorScene.Lesser("c1", ManorScene.Holder) with { IsChurchLand = true });

        SaleResult result = _rig.SellManor.Execute(ManorScene.Holder, "c1");

        Assert.Equal(SaleResult.NotYours, result);
        Assert.Equal(ManorScene.Holder, _rig.Manors.Find("c1")!.HolderClanId);
    }
}

using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Estates;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.EstatesTests;

public sealed class PurchaseManorUseCaseTests
{
    private const string Buyer = "buyer";
    private const string BuyerHero = "buyerH";

    private static Rig SceneWithBuyer(int buyerGold)
    {
        var rig = ManorScene.Create(holderGold: 100);
        rig.World.AddHouse(Buyer, BuyerHero, buyerGold);
        rig.Manors.Save(ManorScene.Lesser("m1", ManorScene.Holder, 3600));

        return rig;
    }

    [Fact]
    public void PriceOf_IsThreeYearsRent_ForAnyManor()
    {
        var rig = SceneWithBuyer(0);

        int price = rig.PurchaseManor.PriceOf(ManorScene.Lesser("m1", ManorScene.Holder, 3600));

        Assert.Equal(10800, price);
    }

    [Fact]
    public void Execute_ReturnsBought_WhenTheBuyerCanPay()
    {
        var rig = SceneWithBuyer(10800);

        PurchaseResult result = rig.PurchaseManor.Execute(Buyer, "m1");

        Assert.Equal(PurchaseResult.Bought, result);
    }

    [Fact]
    public void Execute_MakesTheBuyerTheHolder_WhenTheManorIsBought()
    {
        var rig = SceneWithBuyer(10800);

        rig.PurchaseManor.Execute(Buyer, "m1");

        Assert.Equal(Buyer, rig.Manors.Find("m1")!.HolderClanId);
    }

    [Fact]
    public void Execute_TakesThePriceFromTheBuyersHead_WhenTheManorIsBought()
    {
        var rig = SceneWithBuyer(15000);

        rig.PurchaseManor.Execute(Buyer, "m1");

        Assert.Equal(4200, rig.World.GoldOf(BuyerHero));
    }

    [Fact]
    public void Execute_GivesThePriceToTheSellersHead_WhenTheManorIsBought()
    {
        var rig = SceneWithBuyer(15000);

        rig.PurchaseManor.Execute(Buyer, "m1");

        Assert.Equal(100 + 10800, rig.World.GoldOf(ManorScene.HolderHero));
    }

    [Fact]
    public void Execute_BuysTheManorFromTheLord_WhenTheLordIsTheHolder()
    {
        var rig = SceneWithBuyer(15000);
        rig.Manors.Save(ManorScene.Lesser("m1", ManorScene.Lord, 3600));

        PurchaseResult result = rig.PurchaseManor.Execute(Buyer, "m1");

        Assert.Equal(PurchaseResult.Bought, result);
        Assert.Equal(10800, rig.World.GoldOf(ManorScene.LordHero));
    }

    [Fact]
    public void Execute_TakesGoldAndLeavesNobodyPaid_WhenNobodyHoldsTheManor()
    {
        var rig = SceneWithBuyer(15000);
        rig.Manors.Save(ManorScene.Lesser("m1", null, 3600));

        PurchaseResult result = rig.PurchaseManor.Execute(Buyer, "m1");

        Assert.Equal(PurchaseResult.Bought, result);
        Assert.Equal(4200, rig.World.GoldOf(BuyerHero));
        Assert.Equal(100, rig.World.GoldOf(ManorScene.HolderHero));
        Assert.Equal(0, rig.World.GoldOf(ManorScene.LordHero));
    }

    [Fact]
    public void Execute_ClearsTheHostileClock_WhenTheManorIsBought()
    {
        var rig = SceneWithBuyer(10800);
        rig.Manors.Save(ManorScene.Lesser("m1", ManorScene.Holder, 3600) with { HostileSinceDay = 5f });

        rig.PurchaseManor.Execute(Buyer, "m1");

        Assert.Null(rig.Manors.Find("m1")!.HostileSinceDay);
    }

    [Fact]
    public void Execute_ReturnsBought_WhenTheBuyerHasExactlyThePrice()
    {
        var rig = SceneWithBuyer(10800);

        PurchaseResult result = rig.PurchaseManor.Execute(Buyer, "m1");

        Assert.Equal(PurchaseResult.Bought, result);
        Assert.Equal(0, rig.World.GoldOf(BuyerHero));
    }

    [Fact]
    public void Execute_ReturnsCannotAfford_WhenTheBuyerIsOneGoldShort()
    {
        var rig = SceneWithBuyer(10799);

        PurchaseResult result = rig.PurchaseManor.Execute(Buyer, "m1");

        Assert.Equal(PurchaseResult.CannotAfford, result);
    }

    [Fact]
    public void Execute_ChangesNothing_WhenTheBuyerCannotAfford()
    {
        var rig = SceneWithBuyer(10799);

        rig.PurchaseManor.Execute(Buyer, "m1");

        Assert.Equal(ManorScene.Holder, rig.Manors.Find("m1")!.HolderClanId);
        Assert.Equal(10799, rig.World.GoldOf(BuyerHero));
        Assert.Equal(100, rig.World.GoldOf(ManorScene.HolderHero));
    }

    [Fact]
    public void Execute_ReturnsCannotAfford_WhenTheBuyerHouseHasNoHead()
    {
        var rig = SceneWithBuyer(0);
        rig.World.HeadByClan.Remove(Buyer);

        PurchaseResult result = rig.PurchaseManor.Execute(Buyer, "m1");

        Assert.Equal(PurchaseResult.CannotAfford, result);
    }

    [Fact]
    public void Execute_ReturnsNoSuchManor_WhenTheManorDoesNotExist()
    {
        var rig = SceneWithBuyer(99999);

        PurchaseResult result = rig.PurchaseManor.Execute(Buyer, "missing");

        Assert.Equal(PurchaseResult.NoSuchManor, result);
    }

    [Fact]
    public void Execute_ReturnsNotForSale_ForTheDemesne()
    {
        var rig = SceneWithBuyer(99999);
        rig.Manors.Save(ManorScene.Demesne("d1", ManorScene.Lord));

        PurchaseResult result = rig.PurchaseManor.Execute(Buyer, "d1");

        Assert.Equal(PurchaseResult.NotForSale, result);
    }

    [Fact]
    public void Execute_ReturnsNotForSale_ForChurchLand()
    {
        var rig = SceneWithBuyer(99999);
        rig.Manors.Save(ManorScene.Lesser("c1", null) with { IsChurchLand = true });

        PurchaseResult result = rig.PurchaseManor.Execute(Buyer, "c1");

        Assert.Equal(PurchaseResult.NotForSale, result);
    }

    [Theory]
    [InlineData(ManorStatus.InLivery)]
    [InlineData(ManorStatus.InWardship)]
    public void Execute_ReturnsNotForSale_ForAManorInLiveryOrWardship(ManorStatus status)
    {
        var rig = SceneWithBuyer(99999);
        rig.Manors.Save(ManorScene.Lesser("m1", ManorScene.Holder) with { Status = status, GuardianClanId = ManorScene.Lord });

        PurchaseResult result = rig.PurchaseManor.Execute(Buyer, "m1");

        Assert.Equal(PurchaseResult.NotForSale, result);
    }

    [Fact]
    public void Execute_ReturnsAlreadyYours_WhenTheBuyerHoldsTheManor()
    {
        var rig = SceneWithBuyer(99999);

        PurchaseResult result = rig.PurchaseManor.Execute(ManorScene.Holder, "m1");

        Assert.Equal(PurchaseResult.AlreadyYours, result);
    }

    [Fact]
    public void Execute_ReturnsRankTooLow_WhenTheBuyerIsAGentleman()
    {
        var rig = SceneWithBuyer(99999);
        rig.StandingLadder.Place(BuyerHero, Dignity.Gentleman, 1f);

        PurchaseResult result = rig.PurchaseManor.Execute(Buyer, "m1");

        Assert.Equal(PurchaseResult.RankTooLow, result);
    }

    [Fact]
    public void Execute_ReturnsRankTooLow_WhenTheBuyerIsACommoner()
    {
        var rig = SceneWithBuyer(99999);
        rig.StandingLadder.Place(BuyerHero, Dignity.Commoner, 1f);

        PurchaseResult result = rig.PurchaseManor.Execute(Buyer, "m1");

        Assert.Equal(PurchaseResult.RankTooLow, result);
    }

    [Fact]
    public void Execute_ReturnsBought_WhenTheBuyerIsAnEsquire()
    {
        var rig = SceneWithBuyer(99999);
        rig.StandingLadder.Place(BuyerHero, Dignity.Esquire, 1f);

        PurchaseResult result = rig.PurchaseManor.Execute(Buyer, "m1");

        Assert.Equal(PurchaseResult.Bought, result);
    }

    [Fact]
    public void Execute_ReturnsBought_WhenTheBuyerIsAKnight()
    {
        var rig = SceneWithBuyer(99999);
        rig.StandingLadder.Place(BuyerHero, Dignity.Knight, 1f);

        PurchaseResult result = rig.PurchaseManor.Execute(Buyer, "m1");

        Assert.Equal(PurchaseResult.Bought, result);
    }

    [Fact]
    public void Execute_ReturnsBought_WhenTheBuyerHasNoLadderRecord()
    {
        var rig = SceneWithBuyer(99999);

        PurchaseResult result = rig.PurchaseManor.Execute(Buyer, "m1");

        Assert.Equal(PurchaseResult.Bought, result);
    }

    [Fact]
    public void Execute_ReturnsBought_WhenAPeerageLiftsACommonerBuyer()
    {
        var rig = SceneWithBuyer(99999);
        rig.StandingLadder.Place(BuyerHero, Dignity.Commoner, 1f);
        rig.World.PeerageByClan[Buyer] = Dignity.Baron;

        PurchaseResult result = rig.PurchaseManor.Execute(Buyer, "m1");

        Assert.Equal(PurchaseResult.Bought, result);
    }

    [Fact]
    public void Execute_ReturnsSellerHostile_WhenTheBuyerIsAtWarWithTheHolder()
    {
        var rig = SceneWithBuyer(99999);
        rig.World.SetAtWar(Buyer, ManorScene.Holder);

        PurchaseResult result = rig.PurchaseManor.Execute(Buyer, "m1");

        Assert.Equal(PurchaseResult.SellerHostile, result);
    }

    [Fact]
    public void Execute_ReturnsRankTooLow_WhenTheBuyerIsBothLowAndAtWar()
    {
        var rig = SceneWithBuyer(99999);
        rig.StandingLadder.Place(BuyerHero, Dignity.Gentleman, 1f);
        rig.World.SetAtWar(Buyer, ManorScene.Holder);

        PurchaseResult result = rig.PurchaseManor.Execute(Buyer, "m1");

        Assert.Equal(PurchaseResult.RankTooLow, result);
    }

    [Fact]
    public void Refusal_ReturnsNull_WhenTheHouseCanBuy()
    {
        var rig = SceneWithBuyer(99999);

        PurchaseResult? refusal = rig.PurchaseManor.Refusal(Buyer, rig.Manors.Find("m1")!);

        Assert.Null(refusal);
    }

    [Fact]
    public void Refusal_ReturnsTheReason_WhenTheHouseCannotBuy()
    {
        var rig = SceneWithBuyer(0);

        PurchaseResult? refusal = rig.PurchaseManor.Refusal(Buyer, rig.Manors.Find("m1")!);

        Assert.Equal(PurchaseResult.CannotAfford, refusal);
    }

    [Fact]
    public void Refusal_MovesNoGold_WhenTheHouseCanBuy()
    {
        var rig = SceneWithBuyer(99999);

        rig.PurchaseManor.Refusal(Buyer, rig.Manors.Find("m1")!);

        Assert.Equal(99999, rig.World.GoldOf(BuyerHero));
        Assert.Equal(ManorScene.Holder, rig.Manors.Find("m1")!.HolderClanId);
    }

    [Fact]
    public void Refusal_ReturnsNotForSale_WhenTheLordWantsToBuyBackHisOwnDemesne()
    {
        var rig = SceneWithBuyer(99999);
        Manor demesne = ManorScene.Demesne("d1", ManorScene.Lord);

        PurchaseResult? refusal = rig.PurchaseManor.Refusal(ManorScene.Lord, demesne);

        Assert.Equal(PurchaseResult.NotForSale, refusal);
    }
}

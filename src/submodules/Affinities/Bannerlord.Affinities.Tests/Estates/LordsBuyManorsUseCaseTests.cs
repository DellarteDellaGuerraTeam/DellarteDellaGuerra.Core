using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Estates;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.EstatesTests;

public sealed class LordsBuyManorsUseCaseTests
{
    private const string Buyer = "buyer";
    private const string BuyerHero = "buyerH";
    private const int Reserve = 60000;

    private static Rig SceneWithBuyer(int buyerGold)
    {
        var rig = ManorScene.Create();
        rig.World.AddHouse(Buyer, BuyerHero, buyerGold);

        return rig;
    }

    private static string[] Buyers(params string[] clanIds) => clanIds;

    [Fact]
    public void Execute_BuysTheManor_WhenTheLordHasGoldAboveTheReserve()
    {
        var rig = SceneWithBuyer(Reserve + 10800);
        rig.Manors.Save(ManorScene.Lesser("m1", ManorScene.Holder, 3600));

        IReadOnlyList<Manor> bought = rig.LordsBuyManors.Execute(Buyers(Buyer), null);

        Assert.Equal("m1", Assert.Single(bought).Id);
        Assert.Equal(Buyer, rig.Manors.Find("m1")!.HolderClanId);
    }

    [Fact]
    public void Execute_BuysOnlyManorsInVillagesOfTheBuyersOwnRealm()
    {
        var rig = SceneWithBuyer(Reserve + 20000);
        rig.World.AddHouse("foreign_lord", "foreignH");
        rig.World.LordBySettlement["v2"] = "foreign_lord";
        rig.World.RealmByClan[Buyer] = "england";
        rig.World.RealmByClan[ManorScene.Lord] = "england";
        rig.World.RealmByClan["foreign_lord"] = "scotland";
        rig.Manors.Save(ManorScene.Lesser("abroad", ManorScene.Holder, 6000, village: "v2"));
        rig.Manors.Save(ManorScene.Lesser("at_home", ManorScene.Holder, 3600));

        IReadOnlyList<Manor> bought = rig.LordsBuyManors.Execute(Buyers(Buyer), null);

        Assert.Equal("at_home", Assert.Single(bought).Id);
        Assert.Equal(ManorScene.Holder, rig.Manors.Find("abroad")!.HolderClanId);
    }

    [Fact]
    public void Execute_ReturnsTheManorAsBought_WhenAPurchaseIsMade()
    {
        var rig = SceneWithBuyer(Reserve + 10800);
        rig.Manors.Save(ManorScene.Lesser("m1", ManorScene.Holder, 3600));

        IReadOnlyList<Manor> bought = rig.LordsBuyManors.Execute(Buyers(Buyer), null);

        Assert.Equal(Buyer, Assert.Single(bought).HolderClanId);
    }

    [Fact]
    public void Execute_MovesTheGoldFromBuyerToSeller_WhenAPurchaseIsMade()
    {
        var rig = SceneWithBuyer(Reserve + 12000);
        rig.World.Gold[ManorScene.HolderHero] = 500;
        rig.Manors.Save(ManorScene.Lesser("m1", ManorScene.Holder, 3600));

        rig.LordsBuyManors.Execute(Buyers(Buyer), null);

        Assert.Equal(Reserve + 1200, rig.World.GoldOf(BuyerHero));
        Assert.Equal(500 + 10800, rig.World.GoldOf(ManorScene.HolderHero));
    }

    [Fact]
    public void Execute_BuysTheManor_WhenTheLordHasExactlyTheReservePlusThePrice()
    {
        var rig = SceneWithBuyer(Reserve + 10800);
        rig.Manors.Save(ManorScene.Lesser("m1", ManorScene.Holder, 3600));

        IReadOnlyList<Manor> bought = rig.LordsBuyManors.Execute(Buyers(Buyer), null);

        Assert.Single(bought);
        Assert.Equal(Reserve, rig.World.GoldOf(BuyerHero));
    }

    [Fact]
    public void Execute_BuysNothing_WhenThePriceWouldDipIntoTheReserve()
    {
        var rig = SceneWithBuyer(Reserve + 10799);
        rig.Manors.Save(ManorScene.Lesser("m1", ManorScene.Holder, 3600));

        IReadOnlyList<Manor> bought = rig.LordsBuyManors.Execute(Buyers(Buyer), null);

        Assert.Empty(bought);
        Assert.Equal(ManorScene.Holder, rig.Manors.Find("m1")!.HolderClanId);
        Assert.Equal(Reserve + 10799, rig.World.GoldOf(BuyerHero));
    }

    [Fact]
    public void Execute_BuysNothing_WhenTheLordHasLessThanTheReserve()
    {
        var rig = SceneWithBuyer(Reserve - 1);
        rig.Manors.Save(ManorScene.Lesser("m1", ManorScene.Holder, 20));

        IReadOnlyList<Manor> bought = rig.LordsBuyManors.Execute(Buyers(Buyer), null);

        Assert.Empty(bought);
    }

    [Fact]
    public void Execute_NeverBuysFromTheProtectedSeller_WhenItsManorIsTheOnlyOneOnSale()
    {
        var rig = SceneWithBuyer(1000000);
        rig.Manors.Save(ManorScene.Lesser("m1", ManorScene.Holder, 3600));

        IReadOnlyList<Manor> bought = rig.LordsBuyManors.Execute(Buyers(Buyer), ManorScene.Holder);

        Assert.Empty(bought);
        Assert.Equal(ManorScene.Holder, rig.Manors.Find("m1")!.HolderClanId);
    }

    [Fact]
    public void Execute_BuysFromAnotherSeller_WhenTheDearestManorBelongsToTheProtectedOne()
    {
        var rig = SceneWithBuyer(1000000);
        rig.World.AddHouse("other", "otherH");
        rig.Manors.Save(ManorScene.Lesser("m1", ManorScene.Holder, 7200));
        rig.Manors.Save(ManorScene.Lesser("m2", "other", 1200));

        IReadOnlyList<Manor> bought = rig.LordsBuyManors.Execute(Buyers(Buyer), ManorScene.Holder);

        Assert.Equal("m2", Assert.Single(bought).Id);
        Assert.Equal(ManorScene.Holder, rig.Manors.Find("m1")!.HolderClanId);
    }

    [Fact]
    public void Execute_BuysFromAnyone_WhenNoSellerIsProtected()
    {
        var rig = SceneWithBuyer(1000000);
        rig.Manors.Save(ManorScene.Lesser("m1", ManorScene.Holder, 3600));

        IReadOnlyList<Manor> bought = rig.LordsBuyManors.Execute(Buyers(Buyer), null);

        Assert.Single(bought);
    }

    [Fact]
    public void Execute_BuysFromTheLordOfTheVillage_WhenHeHoldsALesserManor()
    {
        var rig = SceneWithBuyer(1000000);
        rig.Manors.Save(ManorScene.Lesser("m1", ManorScene.Lord, 3600));

        IReadOnlyList<Manor> bought = rig.LordsBuyManors.Execute(Buyers(Buyer), null);

        Assert.Single(bought);
        Assert.Equal(10800, rig.World.GoldOf(ManorScene.LordHero));
    }

    [Fact]
    public void Execute_MakesAtMostOnePurchase_WhenSeveralManorsAreAffordable()
    {
        var rig = SceneWithBuyer(1000000);
        rig.Manors.Save(ManorScene.Lesser("m1", ManorScene.Holder, 6000));
        rig.Manors.Save(ManorScene.Lesser("m2", ManorScene.Holder, 3600));
        rig.Manors.Save(ManorScene.Lesser("m3", ManorScene.Holder, 1200));

        IReadOnlyList<Manor> bought = rig.LordsBuyManors.Execute(Buyers(Buyer), null);

        Assert.Single(bought);
        Assert.Single(rig.Manors.HeldBy(Buyer));
    }

    [Fact]
    public void Execute_ChoosesTheDearestAffordableManor_WhenTheDearestIsBeyondHisMeans()
    {
        var rig = SceneWithBuyer(Reserve + 11000);
        rig.Manors.Save(ManorScene.Lesser("m1", ManorScene.Holder, 6000));
        rig.Manors.Save(ManorScene.Lesser("m2", ManorScene.Holder, 3600));
        rig.Manors.Save(ManorScene.Lesser("m3", ManorScene.Holder, 1200));

        IReadOnlyList<Manor> bought = rig.LordsBuyManors.Execute(Buyers(Buyer), null);

        Assert.Equal("m2", Assert.Single(bought).Id);
    }

    [Fact]
    public void Execute_ChoosesTheDearestManor_WhenAllAreAffordable()
    {
        var rig = SceneWithBuyer(1000000);
        rig.Manors.Save(ManorScene.Lesser("m1", ManorScene.Holder, 1200));
        rig.Manors.Save(ManorScene.Lesser("m2", ManorScene.Holder, 6000));
        rig.Manors.Save(ManorScene.Lesser("m3", ManorScene.Holder, 3600));

        IReadOnlyList<Manor> bought = rig.LordsBuyManors.Execute(Buyers(Buyer), null);

        Assert.Equal("m2", Assert.Single(bought).Id);
    }

    [Fact]
    public void Execute_ChoosesTheFirstByIdAmongEquallyDearManors_WhenRentsTie()
    {
        var rig = SceneWithBuyer(1000000);
        rig.Manors.Save(ManorScene.Lesser("b", ManorScene.Holder, 3600));
        rig.Manors.Save(ManorScene.Lesser("a", ManorScene.Holder, 3600));

        IReadOnlyList<Manor> bought = rig.LordsBuyManors.Execute(Buyers(Buyer), null);

        Assert.Equal("a", Assert.Single(bought).Id);
    }

    [Fact]
    public void Execute_BreaksARentTieByOrdinalId_WhenCultureOrderWouldDisagree()
    {
        var rig = SceneWithBuyer(1000000);
        rig.Manors.Save(ManorScene.Lesser("a", ManorScene.Holder, 3600));
        rig.Manors.Save(ManorScene.Lesser("B", ManorScene.Holder, 3600));

        IReadOnlyList<Manor> bought = rig.LordsBuyManors.Execute(Buyers(Buyer), null);

        Assert.Equal("B", Assert.Single(bought).Id);
    }

    [Fact]
    public void Execute_LetsEachBuyerBuyOnce_WhenSeveralBuyersCompete()
    {
        var rig = SceneWithBuyer(1000000);
        rig.World.AddHouse("buyer2", "buyer2H", Reserve + 11000);
        rig.Manors.Save(ManorScene.Lesser("m1", ManorScene.Holder, 6000));
        rig.Manors.Save(ManorScene.Lesser("m2", ManorScene.Holder, 3600));
        rig.Manors.Save(ManorScene.Lesser("m3", ManorScene.Holder, 1200));

        IReadOnlyList<Manor> bought = rig.LordsBuyManors.Execute(Buyers(Buyer, "buyer2"), null);

        Assert.Equal(2, bought.Count);
        Assert.Equal(Buyer, rig.Manors.Find("m1")!.HolderClanId);
        Assert.Equal("buyer2", rig.Manors.Find("m2")!.HolderClanId);
        Assert.Equal(ManorScene.Holder, rig.Manors.Find("m3")!.HolderClanId);
    }

    [Fact]
    public void Execute_DoesNotLetALaterBuyerBuyTheManorAnEarlierBuyerJustBought_WhenItIsTheOnlyManorOnSale()
    {
        var rig = SceneWithBuyer(1000000);
        rig.World.AddHouse("buyer2", "buyer2H", 1000000);
        rig.Manors.Save(ManorScene.Lesser("m1", ManorScene.Holder, 6000));

        IReadOnlyList<Manor> bought = rig.LordsBuyManors.Execute(Buyers(Buyer, "buyer2"), null);

        Assert.Equal("m1", Assert.Single(bought).Id);
        Assert.Equal(Buyer, rig.Manors.Find("m1")!.HolderClanId);
        Assert.Equal(1000000, rig.World.GoldOf("buyer2H"));
    }

    [Fact]
    public void Execute_GivesALaterBuyerHisNextBestManor_WhenTheDearestWasJustBought()
    {
        var rig = SceneWithBuyer(1000000);
        rig.World.AddHouse("buyer2", "buyer2H", 1000000);
        rig.Manors.Save(ManorScene.Lesser("m1", ManorScene.Holder, 6000));
        rig.Manors.Save(ManorScene.Lesser("m2", ManorScene.Holder, 3600));
        rig.Manors.Save(ManorScene.Lesser("m3", ManorScene.Holder, 1200));

        IReadOnlyList<Manor> bought = rig.LordsBuyManors.Execute(Buyers(Buyer, "buyer2"), null);

        Assert.Equal(new[] { "m1", "m2" }, bought.Select(manor => manor.Id));
        Assert.Equal(Buyer, rig.Manors.Find("m1")!.HolderClanId);
        Assert.Equal("buyer2", rig.Manors.Find("m2")!.HolderClanId);
        Assert.Equal(ManorScene.Holder, rig.Manors.Find("m3")!.HolderClanId);
    }

    [Fact]
    public void Execute_ConcentratesLandAndNeverSwapsBetweenBuyers_OverManyRounds()
    {
        var rig = SceneWithBuyer(10000000);
        rig.World.AddHouse("buyer2", "buyer2H", 10000000);
        rig.Manors.Save(ManorScene.Lesser("m1", ManorScene.Holder, 6000));
        rig.Manors.Save(ManorScene.Lesser("m2", ManorScene.Holder, 4800));
        rig.Manors.Save(ManorScene.Lesser("m3", ManorScene.Holder, 3600));
        rig.Manors.Save(ManorScene.Lesser("m4", ManorScene.Holder, 2400));

        rig.LordsBuyManors.Execute(Buyers(Buyer, "buyer2"), null);
        Assert.Equal(Buyer, rig.Manors.Find("m1")!.HolderClanId);
        Assert.Equal("buyer2", rig.Manors.Find("m2")!.HolderClanId);

        rig.LordsBuyManors.Execute(Buyers(Buyer, "buyer2"), null);
        Assert.Equal(Buyer, rig.Manors.Find("m1")!.HolderClanId);
        Assert.Equal("buyer2", rig.Manors.Find("m2")!.HolderClanId);
        Assert.Equal(Buyer, rig.Manors.Find("m3")!.HolderClanId);
        Assert.Equal("buyer2", rig.Manors.Find("m4")!.HolderClanId);

        IReadOnlyList<Manor> third = rig.LordsBuyManors.Execute(Buyers(Buyer, "buyer2"), null);

        Assert.Empty(third);
        Assert.Equal(Buyer, rig.Manors.Find("m1")!.HolderClanId);
        Assert.Equal("buyer2", rig.Manors.Find("m2")!.HolderClanId);
    }

    [Fact]
    public void Execute_NeverBuysFromAnotherBuyerOfTheRound_WhenItsManorIsTheDearest()
    {
        var rig = SceneWithBuyer(1000000);
        rig.World.AddHouse("buyer2", "buyer2H", 1000000);
        rig.Manors.Save(ManorScene.Lesser("m1", "buyer2", 7200));
        rig.Manors.Save(ManorScene.Lesser("m2", ManorScene.Holder, 1200));

        IReadOnlyList<Manor> bought = rig.LordsBuyManors.Execute(Buyers(Buyer, "buyer2"), null);

        Assert.Equal("m2", Assert.Single(bought).Id);
        Assert.Equal("buyer2", rig.Manors.Find("m1")!.HolderClanId);
    }

    [Fact]
    public void Execute_BuysNothing_ForABuyerWithoutAHead()
    {
        var rig = SceneWithBuyer(1000000);
        rig.World.HeadByClan.Remove(Buyer);
        rig.Manors.Save(ManorScene.Lesser("m1", ManorScene.Holder, 3600));

        IReadOnlyList<Manor> bought = rig.LordsBuyManors.Execute(Buyers(Buyer), null);

        Assert.Empty(bought);
    }

    [Fact]
    public void Execute_SkipsTheDemesneAndChurchLand_WhenChoosing()
    {
        var rig = SceneWithBuyer(1000000);
        rig.Manors.Save(ManorScene.Demesne("d1", ManorScene.Lord, 60000));
        rig.Manors.Save(ManorScene.Lesser("c1", null, 50000) with { IsChurchLand = true });
        rig.Manors.Save(ManorScene.Lesser("m1", ManorScene.Holder, 1200));

        IReadOnlyList<Manor> bought = rig.LordsBuyManors.Execute(Buyers(Buyer), null);

        Assert.Equal("m1", Assert.Single(bought).Id);
    }

    [Fact]
    public void Execute_SkipsManorsInLiveryAndWardship_WhenChoosing()
    {
        var rig = SceneWithBuyer(1000000);
        rig.Manors.Save(ManorScene.Lesser("m1", ManorScene.Holder, 6000) with { Status = ManorStatus.InLivery, GuardianClanId = ManorScene.Lord });
        rig.Manors.Save(ManorScene.Lesser("m2", ManorScene.Holder, 4800) with { Status = ManorStatus.InWardship, GuardianClanId = ManorScene.Lord });

        IReadOnlyList<Manor> bought = rig.LordsBuyManors.Execute(Buyers(Buyer), null);

        Assert.Empty(bought);
    }

    [Fact]
    public void Execute_SkipsManorsTheBuyerAlreadyHolds_WhenChoosing()
    {
        var rig = SceneWithBuyer(1000000);
        rig.Manors.Save(ManorScene.Lesser("m1", Buyer, 6000));
        rig.Manors.Save(ManorScene.Lesser("m2", ManorScene.Holder, 1200));

        IReadOnlyList<Manor> bought = rig.LordsBuyManors.Execute(Buyers(Buyer), null);

        Assert.Equal("m2", Assert.Single(bought).Id);
    }

    [Fact]
    public void Execute_SkipsManorsOfAnEnemy_WhenChoosing()
    {
        var rig = SceneWithBuyer(1000000);
        rig.World.AddHouse("other", "otherH");
        rig.World.SetAtWar(Buyer, ManorScene.Holder);
        rig.Manors.Save(ManorScene.Lesser("m1", ManorScene.Holder, 6000));
        rig.Manors.Save(ManorScene.Lesser("m2", "other", 1200));

        IReadOnlyList<Manor> bought = rig.LordsBuyManors.Execute(Buyers(Buyer), null);

        Assert.Equal("m2", Assert.Single(bought).Id);
    }

    [Fact]
    public void Execute_BuysNothing_WhenTheBuyerIsBelowTheRankToBuy()
    {
        var rig = SceneWithBuyer(1000000);
        rig.StandingLadder.Place(BuyerHero, Dignity.Gentleman, 1f);
        rig.Manors.Save(ManorScene.Lesser("m1", ManorScene.Holder, 3600));

        IReadOnlyList<Manor> bought = rig.LordsBuyManors.Execute(Buyers(Buyer), null);

        Assert.Empty(bought);
    }

    [Fact]
    public void Execute_ReturnsNothing_WhenThereAreNoBuyers()
    {
        var rig = SceneWithBuyer(1000000);
        rig.Manors.Save(ManorScene.Lesser("m1", ManorScene.Holder, 3600));

        IReadOnlyList<Manor> bought = rig.LordsBuyManors.Execute(Buyers(), null);

        Assert.Empty(bought);
    }

    [Fact]
    public void Execute_ReturnsNothing_WhenThereAreNoManors()
    {
        var rig = SceneWithBuyer(1000000);

        IReadOnlyList<Manor> bought = rig.LordsBuyManors.Execute(Buyers(Buyer), null);

        Assert.Empty(bought);
    }
}

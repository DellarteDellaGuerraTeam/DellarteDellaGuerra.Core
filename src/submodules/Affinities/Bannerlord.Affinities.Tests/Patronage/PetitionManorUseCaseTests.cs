using Bannerlord.Affinities.Domain.Estates;
using Bannerlord.Affinities.Domain.Patronage;
using Bannerlord.Affinities.Domain.Service;
using Bannerlord.Affinities.Tests.Fakes;
using Bannerlord.Affinities.Tests.RetainingTests;
using Xunit;

namespace Bannerlord.Affinities.Tests.PatronageTests;

public class PetitionManorUseCaseTests
{
    [Fact]
    public void Execute_GrantsTheManorToTheRetainersHouse_WhenFavourIsEnough()
    {
        var rig = new Rig();
        ArrangeRetainerAndLord(rig, favour: 75);
        rig.Manors.Save(SpareManor("m1", 100) with { HostileSinceDay = 10f });

        var result = rig.PetitionManor.Execute("hero", "clan", "lord", 0f);

        Assert.Equal(ManorPetitionResult.Granted, result);
        Assert.Equal("clan", rig.Manors.Find("m1")!.HolderClanId);
        Assert.Null(rig.Manors.Find("m1")!.HostileSinceDay);
    }

    [Fact]
    public void Execute_SpendsFortyFavour_WhenTheManorIsGranted()
    {
        var rig = new Rig();
        ArrangeRetainerAndLord(rig, favour: 75);
        rig.Manors.Save(SpareManor("m1", 100));

        rig.PetitionManor.Execute("hero", "clan", "lord", 0f);

        Assert.Equal(35, rig.Favour.FavourWith("hero", "lord"));
    }

    [Fact]
    public void Execute_RaisesTheLordsGoodLordshipByThree_WhenTheManorIsGranted()
    {
        var rig = new Rig();
        ArrangeRetainerAndLord(rig, favour: 75);
        rig.Manors.Save(SpareManor("m1", 100));

        rig.PetitionManor.Execute("hero", "clan", "lord", 0f);

        Assert.Equal(53, rig.GoodLordship.ScoreOf("lord"));
    }

    [Fact]
    public void Execute_Grants_WhenFavourIsExactlySixty()
    {
        var rig = new Rig();
        ArrangeRetainerAndLord(rig, favour: 60);
        rig.Manors.Save(SpareManor("m1", 100));

        var result = rig.PetitionManor.Execute("hero", "clan", "lord", 0f);

        Assert.Equal(ManorPetitionResult.Granted, result);
        Assert.Equal(20, rig.Favour.FavourWith("hero", "lord"));
    }

    [Fact]
    public void Execute_ReturnsFavourTooLow_WhenFavourIsFiftyNine()
    {
        var rig = new Rig();
        ArrangeRetainerAndLord(rig, favour: 59);
        rig.Manors.Save(SpareManor("m1", 100));

        var result = rig.PetitionManor.Execute("hero", "clan", "lord", 0f);

        Assert.Equal(ManorPetitionResult.FavourTooLow, result);
        Assert.Equal("lord", rig.Manors.Find("m1")!.HolderClanId);
        Assert.Equal(59, rig.Favour.FavourWith("hero", "lord"));
        Assert.Equal(50, rig.GoodLordship.ScoreOf("lord"));
    }

    [Fact]
    public void Execute_ReturnsNotRetained_WhenTheHouseServesNobody()
    {
        var rig = new Rig();
        rig.Favour.Set("hero", "lord", 100);
        rig.Manors.Save(SpareManor("m1", 100));

        var result = rig.PetitionManor.Execute("hero", "clan", "lord", 0f);

        Assert.Equal(ManorPetitionResult.NotRetained, result);
        Assert.Equal("lord", rig.Manors.Find("m1")!.HolderClanId);
    }

    [Fact]
    public void Execute_ReturnsNotRetained_WhenTheHouseServesAnotherLord()
    {
        var rig = new Rig();
        ArrangeRetainerAndLord(rig, favour: 100);
        new HouseBuilder(rig).Retain("clan", "other-lord");
        rig.Manors.Save(SpareManor("m1", 100));

        var result = rig.PetitionManor.Execute("hero", "clan", "lord", 0f);

        Assert.Equal(ManorPetitionResult.NotRetained, result);
    }

    [Fact]
    public void Execute_ReturnsNotRetained_BeforeCheckingFavour()
    {
        var rig = new Rig();

        var result = rig.PetitionManor.Execute("hero", "clan", "lord", 0f);

        Assert.Equal(ManorPetitionResult.NotRetained, result);
    }

    [Fact]
    public void Execute_ReturnsFavourTooLow_BeforeLookingForAManor()
    {
        var rig = new Rig();
        ArrangeRetainerAndLord(rig, favour: 10);

        var result = rig.PetitionManor.Execute("hero", "clan", "lord", 0f);

        Assert.Equal(ManorPetitionResult.FavourTooLow, result);
    }

    [Fact]
    public void Execute_ReturnsNothingToGive_WhenTheLordHoldsNoManor()
    {
        var rig = new Rig();
        ArrangeRetainerAndLord(rig, favour: 100);

        var result = rig.PetitionManor.Execute("hero", "clan", "lord", 0f);

        Assert.Equal(ManorPetitionResult.NothingToGive, result);
        Assert.Equal(100, rig.Favour.FavourWith("hero", "lord"));
        Assert.Equal(50, rig.GoodLordship.ScoreOf("lord"));
    }

    [Fact]
    public void Execute_ReturnsNothingToGive_WhenTheLordHoldsOnlyDemesneChurchLandAndManorsInLiveryOrWardship()
    {
        var rig = new Rig();
        ArrangeRetainerAndLord(rig, favour: 100);
        rig.Manors.Save(SpareManor("demesne", 10) with { IsDemesne = true });
        rig.Manors.Save(SpareManor("church", 20) with { IsChurchLand = true });
        rig.Manors.Save(SpareManor("livery", 30) with { Status = ManorStatus.InLivery });
        rig.Manors.Save(SpareManor("ward", 40) with { Status = ManorStatus.InWardship });

        var result = rig.PetitionManor.Execute("hero", "clan", "lord", 0f);

        Assert.Equal(ManorPetitionResult.NothingToGive, result);
    }

    [Fact]
    public void Execute_GivesTheCheapestSpareManor_WhenTheLordHasSeveral()
    {
        var rig = new Rig();
        ArrangeRetainerAndLord(rig, favour: 100);
        rig.Manors.Save(SpareManor("dear", 300));
        rig.Manors.Save(SpareManor("cheap", 80));
        rig.Manors.Save(SpareManor("middling", 150));

        rig.PetitionManor.Execute("hero", "clan", "lord", 0f);

        Assert.Equal("clan", rig.Manors.Find("cheap")!.HolderClanId);
        Assert.Equal("lord", rig.Manors.Find("dear")!.HolderClanId);
        Assert.Equal("lord", rig.Manors.Find("middling")!.HolderClanId);
    }

    [Fact]
    public void Execute_GivesTheLowestIdManor_WhenTwoManorsPayTheSameRent()
    {
        var rig = new Rig();
        ArrangeRetainerAndLord(rig, favour: 100);
        rig.Manors.Save(SpareManor("b", 100));
        rig.Manors.Save(SpareManor("a", 100));

        rig.PetitionManor.Execute("hero", "clan", "lord", 0f);

        Assert.Equal("clan", rig.Manors.Find("a")!.HolderClanId);
    }

    [Fact]
    public void Execute_NeverGivesTheDemesne_EvenWhenItIsTheCheapest()
    {
        var rig = new Rig();
        ArrangeRetainerAndLord(rig, favour: 100);
        rig.Manors.Save(SpareManor("demesne", 10) with { IsDemesne = true });
        rig.Manors.Save(SpareManor("spare", 500));

        rig.PetitionManor.Execute("hero", "clan", "lord", 0f);

        Assert.Equal("lord", rig.Manors.Find("demesne")!.HolderClanId);
        Assert.Equal("clan", rig.Manors.Find("spare")!.HolderClanId);
    }

    [Fact]
    public void Execute_NeverGivesAnotherLordsManor()
    {
        var rig = new Rig();
        ArrangeRetainerAndLord(rig, favour: 100);
        rig.Manors.Save(SpareManor("elsewhere", 10) with { HolderClanId = "other-lord" });

        var result = rig.PetitionManor.Execute("hero", "clan", "lord", 0f);

        Assert.Equal(ManorPetitionResult.NothingToGive, result);
        Assert.Equal("other-lord", rig.Manors.Find("elsewhere")!.HolderClanId);
    }

    [Fact]
    public void Spare_ReturnsTheCheapestManorTheLordCanGive()
    {
        var rig = new Rig();
        rig.Manors.Save(SpareManor("dear", 300));
        rig.Manors.Save(SpareManor("cheap", 80));
        rig.Manors.Save(SpareManor("demesne", 10) with { IsDemesne = true });

        var spare = rig.PetitionManor.Spare("lord");

        Assert.Equal("cheap", spare!.Id);
    }

    [Fact]
    public void Spare_ReturnsNull_WhenTheLordHasNothingToSpare()
    {
        var rig = new Rig();
        rig.Manors.Save(SpareManor("demesne", 10) with { IsDemesne = true });

        var spare = rig.PetitionManor.Spare("lord");

        Assert.Null(spare);
    }

    [Fact]
    public void Spare_ChangesNothing()
    {
        var rig = new Rig();
        rig.Manors.Save(SpareManor("m1", 100));

        rig.PetitionManor.Spare("lord");

        Assert.Equal("lord", rig.Manors.Find("m1")!.HolderClanId);
    }

    [Fact]
    public void Execute_RemembersTheFavourSpentOnTheManor()
    {
        var rig = new Rig();
        ArrangeRetainerAndLord(rig, favour: 75);
        rig.Manors.Save(SpareManor("m1", 100));

        rig.PetitionManor.Execute("hero", "clan", "lord", 9f);

        Assert.Equal(
            new FavourChange("hero", "lord", 75, 35, FavourCause.Manor, null, 9f),
            Assert.Single(rig.FavourHistory.Changes));
    }

    private static Manor SpareManor(string id, int rent) =>
        new(id, "Manor " + id, "village-" + id, "lord", rent, IsDemesne: false);

    private static void ArrangeRetainerAndLord(Rig rig, int favour)
    {
        new HouseBuilder(rig).Retain("clan", "lord");
        rig.Favour.Set("hero", "lord", favour);
    }
}

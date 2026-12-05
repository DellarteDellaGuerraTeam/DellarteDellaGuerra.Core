using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Estates;
using Bannerlord.Affinities.Domain.Inheritance;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Patronage;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Domain.Service;
using Bannerlord.Affinities.Tests.EstatesTests;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.InheritanceTests;

public sealed class SuccessionUseCaseTests
{
    private const string House = "house";
    private const string Dad = "dad";
    private const string Son = "son";
    private const string Lord = "lord";
    private const string Village = "v1";

    private static Rig SceneWithDeadKnight(Dignity rank = Dignity.Knight)
    {
        var rig = new Rig();
        rig.World.AddHouse(House, Dad);
        rig.World.AddHouse(Lord, "lordH");
        rig.World.LordBySettlement[Village] = Lord;
        rig.StandingLadder.Place(Dad, rank, 1f);

        return rig;
    }

    [Theory]
    [InlineData(Dignity.Commoner, Dignity.Commoner)]
    [InlineData(Dignity.Gentleman, Dignity.Gentleman)]
    [InlineData(Dignity.Esquire, Dignity.Esquire)]
    [InlineData(Dignity.Knight, Dignity.Esquire)]
    [InlineData(Dignity.Baron, Dignity.Esquire)]
    [InlineData(Dignity.Earl, Dignity.Esquire)]
    [InlineData(Dignity.Duke, Dignity.Esquire)]
    [InlineData(Dignity.King, Dignity.Esquire)]
    public void Execute_ReportsAndPlacesTheHeirRank_ForEveryDegreeOfTheDeadMan_WhenTheHouseHoldsNoPeerage(Dignity deceased, Dignity expected)
    {
        var rig = SceneWithDeadKnight(deceased);

        SuccessionOutcome outcome = rig.Succession.Execute(Dad, House, Son, 25f, 100f);

        Assert.Equal(expected, outcome.HeirRank);
        Assert.Equal(expected, rig.StandingLadder.RankOf(Son));
    }

    [Theory]
    [InlineData(Dignity.Baron)]
    [InlineData(Dignity.Earl)]
    [InlineData(Dignity.Duke)]
    public void Execute_PlacesTheHeirAsBaron_WhenTheHouseHoldsAPeerage(Dignity peerage)
    {
        var rig = SceneWithDeadKnight(peerage);
        rig.World.PeerageByClan[House] = peerage;

        SuccessionOutcome outcome = rig.Succession.Execute(Dad, House, Son, 25f, 100f);

        Assert.Equal(Dignity.Baron, outcome.HeirRank);
        Assert.Equal(Dignity.Baron, rig.StandingLadder.RankOf(Son));
    }

    [Theory]
    [InlineData(Dignity.Commoner)]
    [InlineData(Dignity.Esquire)]
    [InlineData(Dignity.Knight)]
    public void Execute_PlacesTheHeirAsBaron_WhateverTheDeadMansRank_WhenTheHouseHoldsAPeerage(Dignity deceased)
    {
        var rig = SceneWithDeadKnight(deceased);
        rig.World.PeerageByClan[House] = Dignity.Earl;

        SuccessionOutcome outcome = rig.Succession.Execute(Dad, House, Son, 25f, 100f);

        Assert.Equal(Dignity.Baron, outcome.HeirRank);
        Assert.Equal(Dignity.Baron, rig.StandingLadder.RankOf(Son));
    }

    [Fact]
    public void Execute_PlacesTheHeirAsBaron_WhenTheTitledHouseHeadHadNoRecord()
    {
        var rig = new Rig();
        rig.World.AddHouse(House, Dad);
        rig.World.PeerageByClan[House] = Dignity.Baron;

        SuccessionOutcome outcome = rig.Succession.Execute(Dad, House, Son, 25f, 100f);

        Assert.Equal(Dignity.Baron, outcome.HeirRank);
        Assert.Equal(Dignity.Baron, rig.StandingLadder.RankOf(Son));
    }

    [Fact]
    public void Execute_PlacesTheHeirAsEsquire_WhenAnUntitledKnightDies()
    {
        var rig = SceneWithDeadKnight(Dignity.Knight);

        SuccessionOutcome outcome = rig.Succession.Execute(Dad, House, Son, 25f, 100f);

        Assert.Equal(Dignity.Esquire, outcome.HeirRank);
        Assert.Equal(Dignity.Esquire, rig.StandingLadder.RankOf(Son));
    }

    [Fact]
    public void Execute_ReportsTheRankItWouldGive_WhenATitledHouseHasNoHeir()
    {
        var rig = SceneWithDeadKnight(Dignity.Knight);
        rig.World.PeerageByClan[House] = Dignity.Baron;

        SuccessionOutcome outcome = rig.Succession.Execute(Dad, House, null, 0f, 100f);

        Assert.Equal(Dignity.Baron, outcome.HeirRank);
        Assert.Empty(rig.Standings.GetAll());
    }

    [Fact]
    public void Execute_LeavesAnotherHousesPeerageOutOfIt_WhenTheDeadMansHouseIsUntitled()
    {
        var rig = SceneWithDeadKnight(Dignity.Knight);
        rig.World.PeerageByClan[Lord] = Dignity.Earl;

        SuccessionOutcome outcome = rig.Succession.Execute(Dad, House, Son, 25f, 100f);

        Assert.Equal(Dignity.Esquire, outcome.HeirRank);
    }

    [Fact]
    public void Execute_DatesTheHeirsStandingFromTheDeath_WhenTheHeirIsPlaced()
    {
        var rig = SceneWithDeadKnight();

        rig.Succession.Execute(Dad, House, Son, 25f, 100f);

        Assert.Equal(100f, rig.Standings.Find(Son)!.SinceDay);
    }

    [Fact]
    public void Execute_RemovesTheDeadMansStanding_WhenAnHeirInherits()
    {
        var rig = SceneWithDeadKnight();

        rig.Succession.Execute(Dad, House, Son, 25f, 100f);

        Assert.Null(rig.Standings.Find(Dad));
    }

    [Fact]
    public void Execute_RemovesTheDeadMansStandingAndPlacesNobody_WhenThereIsNoHeir()
    {
        var rig = SceneWithDeadKnight();

        rig.Succession.Execute(Dad, House, null, 0f, 100f);

        Assert.Null(rig.Standings.Find(Dad));
        Assert.Empty(rig.Standings.GetAll());
    }

    [Fact]
    public void Execute_HalvesTheFavourWithEachPatron_WhenAnHeirInherits()
    {
        var rig = SceneWithDeadKnight();
        rig.Favour.Set(Dad, "patronA", 10);
        rig.Favour.Set(Dad, "patronB", 40);

        rig.Succession.Execute(Dad, House, Son, 25f, 100f);

        Assert.Equal(5, rig.Favour.FavourWith(Son, "patronA"));
        Assert.Equal(20, rig.Favour.FavourWith(Son, "patronB"));
    }

    [Fact]
    public void Execute_RoundsTheInheritedFavourDown_WhenTheFavourIsOdd()
    {
        var rig = SceneWithDeadKnight();
        rig.Favour.Set(Dad, "patronA", 7);

        rig.Succession.Execute(Dad, House, Son, 25f, 100f);

        Assert.Equal(3, rig.Favour.FavourWith(Son, "patronA"));
    }

    [Fact]
    public void Execute_GivesNoFavour_WhenTheDeadManHadNone()
    {
        var rig = SceneWithDeadKnight();

        rig.Succession.Execute(Dad, House, Son, 25f, 100f);

        Assert.Empty(rig.Favour.PatronsOf(Son));
    }

    [Fact]
    public void Execute_PassesNoFavour_WhenThereIsNoHeir()
    {
        var rig = SceneWithDeadKnight();
        rig.Favour.Set(Dad, "patronA", 10);

        rig.Succession.Execute(Dad, House, null, 0f, 100f);

        Assert.Empty(rig.Favour.PatronsOf(Son));
    }

    [Fact]
    public void Execute_EndsTheIndenture_WhenTheHeadOfTheHouseDies()
    {
        var rig = SceneWithDeadKnight();
        rig.Indentures.Save(new Indenture(House, Lord, 500, 1f));

        rig.Succession.Execute(Dad, House, Son, 25f, 100f);

        Assert.Null(rig.Indentures.FindByRetainer(House));
    }

    [Fact]
    public void Execute_LeavesOtherHousesIndenturesAlone_WhenTheHeadOfTheHouseDies()
    {
        var rig = SceneWithDeadKnight();
        rig.Indentures.Save(new Indenture("other", Lord, 500, 1f));

        rig.Succession.Execute(Dad, House, Son, 25f, 100f);

        Assert.NotNull(rig.Indentures.FindByRetainer("other"));
    }

    [Fact]
    public void Execute_EndsTheEnlistment_WhenTheDeadManWasServing()
    {
        var rig = SceneWithDeadKnight();
        rig.Enlistments.Save(new Enlistment(Dad, "lordH", Lord, 1f, 5f, 4));

        rig.Succession.Execute(Dad, House, Son, 25f, 100f);

        Assert.Null(rig.Enlistments.Find(Dad));
    }

    [Fact]
    public void Execute_VacatesAndCountsTheOfficesOfTheHouse_WhenTheHeadDies()
    {
        var rig = SceneWithDeadKnight();
        rig.Offices.Save(new Office("o1", OfficeKind.Bailiff, Village, "s1", House, Lord, 1f, 50f));
        rig.Offices.Save(new Office("o2", OfficeKind.Steward, "t1", "s1", House, Lord, 1f, 50f));
        rig.Offices.Save(new Office("o3", OfficeKind.Bailiff, "v9", "s1", "other", Lord, 1f, 50f));

        SuccessionOutcome outcome = rig.Succession.Execute(Dad, House, Son, 25f, 100f);

        Assert.Equal(2, outcome.OfficesLost);
        Assert.Null(rig.Offices.Find("o1")!.HolderClanId);
        Assert.Null(rig.Offices.Find("o2")!.HolderClanId);
        Assert.Equal("other", rig.Offices.Find("o3")!.HolderClanId);
    }

    [Fact]
    public void Execute_ReportsNoOfficesLost_WhenTheHouseHeldNone()
    {
        var rig = SceneWithDeadKnight();

        SuccessionOutcome outcome = rig.Succession.Execute(Dad, House, Son, 25f, 100f);

        Assert.Equal(0, outcome.OfficesLost);
    }

    [Fact]
    public void Execute_VacatesTheOffices_WhenThereIsNoHeir()
    {
        var rig = SceneWithDeadKnight();
        rig.Offices.Save(new Office("o1", OfficeKind.Bailiff, Village, "s1", House, Lord, 1f, 50f));

        SuccessionOutcome outcome = rig.Succession.Execute(Dad, House, null, 0f, 100f);

        Assert.Equal(1, outcome.OfficesLost);
        Assert.Null(rig.Offices.Find("o1")!.HolderClanId);
    }

    [Fact]
    public void Execute_PutsManorsInLivery_WhenTheHeirIsEighteenOrOlder()
    {
        var rig = SceneWithDeadKnight();
        rig.Manors.Save(ManorScene.Lesser("m1", House));

        SuccessionOutcome outcome = rig.Succession.Execute(Dad, House, Son, 18f, 100f);

        Manor manor = rig.Manors.Find("m1")!;
        Assert.Equal(ManorStatus.InLivery, manor.Status);
        Assert.Equal(Lord, manor.GuardianClanId);
        Assert.Equal(House, manor.HolderClanId);
        Assert.Equal(1, outcome.InLivery);
        Assert.Equal(0, outcome.InWardship);
    }

    [Fact]
    public void Execute_PutsManorsInWardship_WhenTheHeirIsUnderEighteen()
    {
        var rig = SceneWithDeadKnight();
        rig.Manors.Save(ManorScene.Lesser("m1", House));

        SuccessionOutcome outcome = rig.Succession.Execute(Dad, House, Son, 17.9f, 100f);

        Manor manor = rig.Manors.Find("m1")!;
        Assert.Equal(ManorStatus.InWardship, manor.Status);
        Assert.Equal(Lord, manor.GuardianClanId);
        Assert.Equal(0, outcome.InLivery);
        Assert.Equal(1, outcome.InWardship);
    }

    [Fact]
    public void Execute_EscheatsManorsToTheLord_WhenThereIsNoHeir()
    {
        var rig = SceneWithDeadKnight();
        rig.Manors.Save(ManorScene.Lesser("m1", House) with { HostileSinceDay = 3f });

        SuccessionOutcome outcome = rig.Succession.Execute(Dad, House, null, 0f, 100f);

        Manor manor = rig.Manors.Find("m1")!;
        Assert.Equal(Lord, manor.HolderClanId);
        Assert.Equal(ManorStatus.Held, manor.Status);
        Assert.Null(manor.HostileSinceDay);
        Assert.Equal(1, outcome.Escheated);
        Assert.Equal(0, outcome.InLivery);
        Assert.Equal(0, outcome.InWardship);
    }

    [Fact]
    public void Execute_RecordsTheDaysAlreadyServedToTheGuardian_AsTheLiveryBaseline()
    {
        var rig = SceneWithDeadKnight();
        rig.Manors.Save(ManorScene.Lesser("m1", House));
        rig.ServiceRoll.Set(Son, Lord, 7);

        rig.Succession.Execute(Dad, House, Son, 25f, 100f);

        Assert.Equal(7, rig.Manors.Find("m1")!.LiveryServiceBaseline);
    }

    [Fact]
    public void Execute_RecordsEachGuardiansOwnBaseline_ForManorsUnderDifferentLords()
    {
        var rig = SceneWithDeadKnight();
        rig.World.AddHouse("lord2", "lord2H");
        rig.World.LordBySettlement["v2"] = "lord2";
        rig.Manors.Save(ManorScene.Lesser("m1", House));
        rig.Manors.Save(ManorScene.Lesser("m2", House, village: "v2"));
        rig.ServiceRoll.Set(Son, Lord, 7);
        rig.ServiceRoll.Set(Son, "lord2", 3);

        rig.Succession.Execute(Dad, House, Son, 25f, 100f);

        Assert.Equal(7, rig.Manors.Find("m1")!.LiveryServiceBaseline);
        Assert.Equal(3, rig.Manors.Find("m2")!.LiveryServiceBaseline);
    }

    [Fact]
    public void Execute_LeavesManorsInTheHousesOwnVillageUntouched_WhenTheHouseLordsOverIt()
    {
        var rig = SceneWithDeadKnight();
        rig.World.LordBySettlement["home"] = House;
        rig.Manors.Save(ManorScene.Lesser("m1", House, village: "home"));

        SuccessionOutcome outcome = rig.Succession.Execute(Dad, House, Son, 25f, 100f);

        Manor manor = rig.Manors.Find("m1")!;
        Assert.Equal(ManorStatus.Held, manor.Status);
        Assert.Equal(House, manor.HolderClanId);
        Assert.Null(manor.GuardianClanId);
        Assert.Equal(0, outcome.InLivery + outcome.InWardship + outcome.Escheated);
    }

    [Fact]
    public void Execute_LeavesTheDemesneUntouched_WhenTheHouseIsTheLordOfTheVillage()
    {
        var rig = SceneWithDeadKnight();
        rig.World.LordBySettlement["home"] = House;
        rig.Manors.Save(ManorScene.Demesne("d1", House, village: "home"));

        rig.Succession.Execute(Dad, House, Son, 25f, 100f);

        Assert.Equal(ManorStatus.Held, rig.Manors.Find("d1")!.Status);
        Assert.Equal(House, rig.Manors.Find("d1")!.HolderClanId);
    }

    [Fact]
    public void Execute_LeavesAnyDemesneUntouched_EvenWhenAnotherHouseLordsOverIt()
    {
        var rig = SceneWithDeadKnight();
        rig.Manors.Save(ManorScene.Demesne("d1", House));

        SuccessionOutcome outcome = rig.Succession.Execute(Dad, House, Son, 25f, 100f);

        Assert.Equal(ManorStatus.Held, rig.Manors.Find("d1")!.Status);
        Assert.Equal(0, outcome.InLivery);
    }

    [Fact]
    public void Execute_LeavesManorsAlone_WhenTheVillageHasNoLord()
    {
        var rig = SceneWithDeadKnight();
        rig.Manors.Save(ManorScene.Lesser("m1", House, village: "unlorded"));

        SuccessionOutcome outcome = rig.Succession.Execute(Dad, House, Son, 25f, 100f);

        Assert.Equal(ManorStatus.Held, rig.Manors.Find("m1")!.Status);
        Assert.Equal(0, outcome.InLivery);
    }

    [Fact]
    public void Execute_LeavesManorsAlreadyInWardshipAlone_WhenTheHouseHeadDies()
    {
        var rig = SceneWithDeadKnight();
        rig.Manors.Save(ManorScene.Lesser("m1", House) with
        {
            Status = ManorStatus.InWardship,
            GuardianClanId = Lord,
            LiveryServiceBaseline = 4
        });

        SuccessionOutcome outcome = rig.Succession.Execute(Dad, House, Son, 25f, 100f);

        Assert.Equal(ManorStatus.InWardship, rig.Manors.Find("m1")!.Status);
        Assert.Equal(4, rig.Manors.Find("m1")!.LiveryServiceBaseline);
        Assert.Equal(0, outcome.InLivery + outcome.InWardship + outcome.Escheated);
    }

    [Fact]
    public void Execute_LeavesOtherHousesManorsAlone_WhenTheHeadOfTheHouseDies()
    {
        var rig = SceneWithDeadKnight();
        rig.Manors.Save(ManorScene.Lesser("m1", "other"));

        rig.Succession.Execute(Dad, House, Son, 25f, 100f);

        Assert.Equal(ManorStatus.Held, rig.Manors.Find("m1")!.Status);
        Assert.Equal("other", rig.Manors.Find("m1")!.HolderClanId);
    }

    [Fact]
    public void Execute_CountsEachKindOfManor_ForSeveralManorsUnderDifferentLords()
    {
        var rig = SceneWithDeadKnight();
        rig.World.AddHouse("lord2", "lord2H");
        rig.World.LordBySettlement["v2"] = "lord2";
        rig.Manors.Save(ManorScene.Lesser("m1", House));
        rig.Manors.Save(ManorScene.Lesser("m2", House, village: "v2"));
        rig.Manors.Save(ManorScene.Lesser("m3", House, village: "v2"));

        SuccessionOutcome outcome = rig.Succession.Execute(Dad, House, Son, 10f, 100f);

        Assert.Equal(3, outcome.InWardship);
        Assert.Equal(Lord, rig.Manors.Find("m1")!.GuardianClanId);
        Assert.Equal("lord2", rig.Manors.Find("m2")!.GuardianClanId);
        Assert.Equal("lord2", rig.Manors.Find("m3")!.GuardianClanId);
    }

    [Fact]
    public void Execute_PassesTheOpenPromiseOfABaronyToTheHeir()
    {
        var rig = SceneWithDeadKnight();
        rig.Promises.Save(new Promise("war-1:dad", Lord, Dad, House, "barony-1", "war-1", 5f));

        rig.Succession.Execute(Dad, House, Son, 25f, 100f);

        Promise promise = Assert.Single(rig.Promises.GetAll());
        Assert.Equal(Son, promise.HeroId);
        Assert.Equal(PromiseStatus.Open, promise.Status);
    }

    [Fact]
    public void Execute_LeavesThePromiseWithTheDeadMan_WhenThereIsNoHeir()
    {
        var rig = SceneWithDeadKnight();
        rig.Promises.Save(new Promise("war-1:dad", Lord, Dad, House, "barony-1", "war-1", 5f));

        rig.Succession.Execute(Dad, House, null, 0f, 100f);

        Assert.Equal(Dad, Assert.Single(rig.Promises.GetAll()).HeroId);
    }

    [Fact]
    public void Execute_ReportsTheHeirRankEvenWithoutAnHeir_WhenTheHouseDiesOut()
    {
        var rig = SceneWithDeadKnight(Dignity.Knight);

        SuccessionOutcome outcome = rig.Succession.Execute(Dad, House, null, 0f, 100f);

        Assert.Equal(Dignity.Esquire, outcome.HeirRank);
    }

    [Fact]
    public void Execute_RemembersTheFavourTheHeirInherits_WithEachPatron()
    {
        var rig = SceneWithDeadKnight();
        rig.Favour.Set(Dad, "patronA", 10);
        rig.Favour.Set(Dad, "patronB", 1);

        rig.Succession.Execute(Dad, House, Son, 25f, 100f);

        Assert.Equal(
            new FavourChange(Son, "patronA", 0, 5, FavourCause.Inheritance, null, 100f),
            Assert.Single(rig.FavourHistory.Changes));
    }
}

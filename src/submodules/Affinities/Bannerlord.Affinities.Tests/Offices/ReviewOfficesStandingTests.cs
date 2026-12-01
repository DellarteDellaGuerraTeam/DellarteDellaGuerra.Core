using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Tests.Fakes;
using Bannerlord.Affinities.Tests.JurisdictionTests;
using Xunit;

namespace Bannerlord.Affinities.Tests.OfficesTests;

/// <summary>The steward of the town "t1" holds of its lord, and the sheriff of Essex of the Crown.</summary>
public class ReviewOfficesStandingTests
{
    private readonly Rig _rig = new();

    public ReviewOfficesStandingTests()
    {
        ShireFixtures.Govern(_rig, ShireFixtures.Royal("essex", "york", ShireFixtures.Town("t1")));
        _rig.World.LordBySettlement["t1"] = "lord";
        ShireFixtures.AddHouseOfRank(_rig, "holder", Dignity.Esquire);
        _rig.Offices.Save(new Office("t1:Steward", OfficeKind.Steward, "t1", "essex", "holder", "lord", 1f));
    }

    [Fact]
    public void Execute_VacatesTheOffice_WhenTheHoldersHouseIsNoMore()
    {
        _rig.World.FallenHouses.Add("holder");

        Vacancy vacancy = Assert.Single(_rig.ReviewOffices.Execute(10f));

        Assert.Equal(VacancyReason.HouseGone, vacancy.Reason);
        Assert.Null(_rig.Offices.Find("t1:Steward")!.HolderClanId);
    }

    [Fact]
    public void Execute_GivesTheHouseGoneAsTheReason_BeforeATermThatHasRunOut()
    {
        _rig.Offices.Save(_rig.Offices.Find("t1:Steward")! with { TermEndsDay = 5f });
        _rig.World.FallenHouses.Add("holder");

        Vacancy vacancy = Assert.Single(_rig.ReviewOffices.Execute(10f));

        Assert.Equal(VacancyReason.HouseGone, vacancy.Reason);
    }

    [Fact]
    public void Execute_KeepsTheOffice_WhileTheHolderIsOfTheDegreeItAsks()
    {
        Assert.Empty(_rig.ReviewOffices.Execute(10f));
        Assert.Equal("holder", _rig.Offices.Find("t1:Steward")!.HolderClanId);
    }

    [Fact]
    public void Execute_VacatesTheOffice_WhenTheHolderIsNoLongerOfTheDegreeItAsks()
    {
        _rig.StandingLadder.Place("hero_holder", Dignity.Gentleman, 5f);

        Vacancy vacancy = Assert.Single(_rig.ReviewOffices.Execute(10f));

        Assert.Equal(VacancyReason.DegreeLost, vacancy.Reason);
        Assert.Null(_rig.Offices.Find("t1:Steward")!.HolderClanId);
    }

    [Fact]
    public void Execute_VacatesAKnightsOffice_WhenTheNewHeadOfTheHouseIsAnEsquire()
    {
        _rig.World.AddHouse("knightly", "father");
        _rig.StandingLadder.Place("father", Dignity.Knight, 0f);
        _rig.Offices.Save(new Office("essex:Sheriff", OfficeKind.Sheriff, "essex", "essex", "knightly", "york", 1f, 85f));
        _rig.PassOnStanding.Execute("father", "son", 40f);
        _rig.World.HeadByClan["knightly"] = "son";

        Vacancy vacancy = Assert.Single(_rig.ReviewOffices.Execute(41f));

        Assert.Equal("essex:Sheriff", vacancy.Office.Id);
        Assert.Equal(VacancyReason.DegreeLost, vacancy.Reason);
    }

    [Fact]
    public void Execute_GivesWarWithThePatronAsTheReason_BeforeTheDegree()
    {
        _rig.StandingLadder.Place("hero_holder", Dignity.Gentleman, 5f);
        _rig.World.SetAtWar("holder", "lord");

        Vacancy vacancy = Assert.Single(_rig.ReviewOffices.Execute(10f));

        Assert.Equal(VacancyReason.AtWarWithPatron, vacancy.Reason);
    }
}

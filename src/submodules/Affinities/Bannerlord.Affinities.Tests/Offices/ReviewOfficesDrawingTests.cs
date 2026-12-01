using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Tests.Fakes;
using Bannerlord.Affinities.Tests.JurisdictionTests;
using Xunit;

namespace Bannerlord.Affinities.Tests.OfficesTests;

/// <summary>
/// The steward of the town "t1" was given his office by a see. The shires as drawn make the lord
/// of the town its patron, as they do when the host could not read its configuration.
/// </summary>
public class ReviewOfficesDrawingTests
{
    private readonly Rig _rig = new();

    public ReviewOfficesDrawingTests()
    {
        ShireFixtures.Govern(_rig, ShireFixtures.Royal("essex", "york", ShireFixtures.Town("t1")));
        _rig.World.LordBySettlement["t1"] = "lord";
        ShireFixtures.AddHouseOfRank(_rig, "holder", Dignity.Esquire);
        _rig.Offices.Save(new Office("t1:Steward", OfficeKind.Steward, "t1", "essex", "holder", "see_ely", 1f));
    }

    [Fact]
    public void Execute_VacatesTheOfficeForItsNewPatron_WhenTheDrawingIsAllTheMapYields()
    {
        Vacancy vacancy = Assert.Single(_rig.ReviewOffices.Execute(10f));

        Assert.Equal(VacancyReason.NewPatron, vacancy.Reason);
    }

    [Fact]
    public void Execute_KeepsTheOfficeOfAChangedPatron_WhileTheDrawingIsNotAllTheMapYields()
    {
        _rig.World.ShiresAreAuthoritative = false;

        Assert.Empty(_rig.ReviewOffices.Execute(10f));
        Assert.Equal(("holder", "see_ely"), HolderAndPatron());
    }

    [Fact]
    public void Execute_VacatesTheOfficeForItsNewPatron_OnceTheDrawingIsAllTheMapYieldsAgain()
    {
        _rig.World.ShiresAreAuthoritative = false;
        _rig.ReviewOffices.Execute(10f);
        _rig.World.ShiresAreAuthoritative = true;

        Vacancy vacancy = Assert.Single(_rig.ReviewOffices.Execute(11f));

        Assert.Equal(VacancyReason.NewPatron, vacancy.Reason);
    }

    [Fact]
    public void Execute_StillEndsATermThatHasRunOut_WhileTheDrawingIsNotAllTheMapYields()
    {
        _rig.World.ShiresAreAuthoritative = false;
        _rig.Offices.Save(_rig.Offices.Find("t1:Steward")! with { TermEndsDay = 5f });

        Vacancy vacancy = Assert.Single(_rig.ReviewOffices.Execute(10f));

        Assert.Equal(VacancyReason.TermEnded, vacancy.Reason);
    }

    [Fact]
    public void Execute_StillVacatesTheOfficeOfAHouseThatIsNoMore_WhileTheDrawingIsNotAllTheMapYields()
    {
        _rig.World.ShiresAreAuthoritative = false;
        _rig.World.FallenHouses.Add("holder");

        Vacancy vacancy = Assert.Single(_rig.ReviewOffices.Execute(10f));

        Assert.Equal(VacancyReason.HouseGone, vacancy.Reason);
    }

    [Fact]
    public void Execute_StillVacatesForADegreeLost_WhileTheDrawingIsNotAllTheMapYields()
    {
        _rig.World.ShiresAreAuthoritative = false;
        _rig.StandingLadder.Place("hero_holder", Dignity.Gentleman, 5f);

        Vacancy vacancy = Assert.Single(_rig.ReviewOffices.Execute(10f));

        Assert.Equal(VacancyReason.DegreeLost, vacancy.Reason);
    }

    [Fact]
    public void Execute_StillVacatesForWarWithThePatronWhoGaveTheOffice_WhileTheDrawingIsNotAllTheMapYields()
    {
        _rig.World.ShiresAreAuthoritative = false;
        _rig.Offices.Save(_rig.Offices.Find("t1:Steward")! with { GrantedByPatronId = "giver" });
        _rig.World.SetAtWar("holder", "giver");

        Vacancy vacancy = Assert.Single(_rig.ReviewOffices.Execute(10f));

        Assert.Equal(VacancyReason.AtWarWithPatron, vacancy.Reason);
    }

    [Fact]
    public void Execute_KeepsTheOffice_WhenTheHolderIsAtWarOnlyWithThePatronOfTheDrawing()
    {
        _rig.World.ShiresAreAuthoritative = false;
        _rig.World.SetAtWar("holder", "lord");

        Assert.Empty(_rig.ReviewOffices.Execute(10f));
    }

    private (string?, string?) HolderAndPatron()
    {
        Office office = _rig.Offices.Find("t1:Steward")!;

        return (office.HolderClanId, office.GrantedByPatronId);
    }
}

using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Tests.Fakes;
using Bannerlord.Affinities.Tests.JurisdictionTests;
using Xunit;

namespace Bannerlord.Affinities.Tests.OfficesTests;

public class OfficeSurveyTests
{
    private readonly Rig _rig = new();

    [Fact]
    public void Execute_CreatesABailiff_ForEachVillage()
    {
        Shire shire = ShireFixtures.Royal("essex", "york", ShireFixtures.Village("v1"), ShireFixtures.Village("v2"));

        _rig.OfficeSurvey.Execute(new[] { shire });

        Assert.Equal(OfficeKind.Bailiff, _rig.Offices.Find("v1:Bailiff")!.Kind);
        Assert.Equal(OfficeKind.Bailiff, _rig.Offices.Find("v2:Bailiff")!.Kind);
    }

    [Fact]
    public void Execute_CreatesAStewardForEachTown_AndAConstableForEachCastle()
    {
        Shire shire = ShireFixtures.Royal("essex", "york", ShireFixtures.Town("t1"), ShireFixtures.Castle("c1"));

        _rig.OfficeSurvey.Execute(new[] { shire });

        Assert.Equal(OfficeKind.Steward, _rig.Offices.Find("t1:Steward")!.Kind);
        Assert.Equal(OfficeKind.Constable, _rig.Offices.Find("c1:Constable")!.Kind);
    }

    [Fact]
    public void Execute_ServesTheSettlementAndShire_ForASeatOffice()
    {
        Shire shire = ShireFixtures.Royal("essex", "york", ShireFixtures.Town("t1"));

        _rig.OfficeSurvey.Execute(new[] { shire });

        Office steward = _rig.Offices.Find("t1:Steward")!;
        Assert.Equal("t1", steward.SeatId);
        Assert.Equal("essex", steward.ShireId);
    }

    [Fact]
    public void Execute_CreatesASheriffAndAJustice_ForEveryShire()
    {
        Shire shire = ShireFixtures.Royal("essex", "york");

        _rig.OfficeSurvey.Execute(new[] { shire });

        Office sheriff = _rig.Offices.Find("essex:Sheriff")!;
        Office justice = _rig.Offices.Find("essex:JusticeOfThePeace")!;
        Assert.Equal(OfficeKind.Sheriff, sheriff.Kind);
        Assert.Equal(OfficeKind.JusticeOfThePeace, justice.Kind);
        Assert.Equal("essex", sheriff.SeatId);
        Assert.Equal("essex", justice.ShireId);
    }

    [Fact]
    public void Execute_CreatesNoWarden_ForAShireThatIsNotAMarch()
    {
        Shire shire = ShireFixtures.Royal("essex", "york");

        _rig.OfficeSurvey.Execute(new[] { shire });

        Assert.Null(_rig.Offices.Find("essex:WardenOfTheMarches"));
    }

    [Fact]
    public void Execute_CreatesAWarden_ForAMarch()
    {
        Shire shire = ShireFixtures.March("northumberland", "york");

        _rig.OfficeSurvey.Execute(new[] { shire });

        Office warden = _rig.Offices.Find("northumberland:WardenOfTheMarches")!;
        Assert.Equal(OfficeKind.WardenOfTheMarches, warden.Kind);
        Assert.Equal("northumberland", warden.SeatId);
    }

    [Fact]
    public void Execute_CreatesVacantOffices_Always()
    {
        Shire shire = ShireFixtures.March("northumberland", "york", ShireFixtures.Town("t1"));

        _rig.OfficeSurvey.Execute(new[] { shire });

        Assert.All(_rig.Offices.GetAll(), office =>
        {
            Assert.Null(office.HolderClanId);
            Assert.Null(office.GrantedByPatronId);
        });
    }

    [Fact]
    public void Execute_ReturnsTheNumberOfOfficesCreated_ForAMarchWithEveryKindOfSeat()
    {
        Shire shire = ShireFixtures.March(
            "northumberland", "york", ShireFixtures.Town("t1"), ShireFixtures.Castle("c1"), ShireFixtures.Village("v1"));

        int created = _rig.OfficeSurvey.Execute(new[] { shire });

        Assert.Equal(6, created);
        Assert.Equal(6, _rig.Offices.GetAll().Count);
    }

    [Fact]
    public void Execute_CreatesTheOfficesOfEveryShire_WhenThereAreSeveral()
    {
        Shire essex = ShireFixtures.Royal("essex", "york", ShireFixtures.Village("v1"));
        Shire kent = ShireFixtures.Royal("kent", "york", ShireFixtures.Village("v2"));

        int created = _rig.OfficeSurvey.Execute(new[] { essex, kent });

        Assert.Equal(6, created);
        Assert.Equal(3, _rig.Offices.InShire("essex").Count);
        Assert.Equal(3, _rig.Offices.InShire("kent").Count);
    }

    [Fact]
    public void Execute_CreatesNothing_WhenThereAreNoShires()
    {
        int created = _rig.OfficeSurvey.Execute(new List<Shire>());

        Assert.Equal(0, created);
    }

    [Fact]
    public void Execute_CreatesNothing_WhenRunAgain()
    {
        Shire shire = ShireFixtures.March("northumberland", "york", ShireFixtures.Town("t1"));
        _rig.OfficeSurvey.Execute(new[] { shire });

        int createdAgain = _rig.OfficeSurvey.Execute(new[] { shire });

        Assert.Equal(0, createdAgain);
        Assert.Equal(4, _rig.Offices.GetAll().Count);
    }

    [Fact]
    public void Execute_LeavesAnExistingOfficeAlone_WhenItIsAlreadyHeld()
    {
        Shire shire = ShireFixtures.Royal("essex", "york");
        _rig.OfficeSurvey.Execute(new[] { shire });
        _rig.OfficeRegister.Appoint(_rig.Offices.Find("essex:Sheriff")!, "clan_a", "york", 10f);

        int created = _rig.OfficeSurvey.Execute(new[] { shire });

        Assert.Equal(0, created);
        Assert.Equal("clan_a", _rig.Offices.Find("essex:Sheriff")!.HolderClanId);
    }

    [Fact]
    public void Execute_MovesASeatOfficeWithItsHolder_WhenItsSeatIsNowDrawnInAnotherShire()
    {
        _rig.OfficeSurvey.Execute(new[] { ShireFixtures.Royal("suffolk", "york", ShireFixtures.Town("bury")) });
        _rig.OfficeRegister.Appoint(_rig.Offices.Find("bury:Steward")!, "clan_a", "york", 10f);

        int created = _rig.OfficeSurvey.Execute(new[]
        {
            ShireFixtures.Royal("suffolk", "york"),
            ShireFixtures.Royal("liberty", "york", ShireFixtures.Town("bury"))
        });

        Office steward = _rig.Offices.Find("bury:Steward")!;
        Assert.Equal("liberty", steward.ShireId);
        Assert.Equal("clan_a", steward.HolderClanId);
        Assert.Equal(2, created);
    }

    [Fact]
    public void Execute_CreatesOnlyTheMissingOffices_WhenSomeAlreadyExist()
    {
        Shire shire = ShireFixtures.Royal("essex", "york", ShireFixtures.Village("v1"));
        _rig.Offices.Save(new Office("essex:Sheriff", OfficeKind.Sheriff, "essex", "essex"));

        int created = _rig.OfficeSurvey.Execute(new[] { shire });

        Assert.Equal(2, created);
    }
}

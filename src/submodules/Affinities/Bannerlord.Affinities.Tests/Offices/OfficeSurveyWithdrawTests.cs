using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Tests.Fakes;
using Bannerlord.Affinities.Tests.JurisdictionTests;
using Xunit;

namespace Bannerlord.Affinities.Tests.OfficesTests;

public class OfficeSurveyWithdrawTests
{
    private readonly Rig _rig = new();

    [Fact]
    public void Withdraw_RemovesTheWarden_WhenTheShireIsNoLongerAMarch()
    {
        _rig.OfficeSurvey.Execute(new[] { ShireFixtures.March("border", "york", ShireFixtures.Town("t1")) });

        IReadOnlyList<Office> withdrawn = _rig.OfficeSurvey.Withdraw(
            new[] { ShireFixtures.Royal("border", "york", ShireFixtures.Town("t1")) });

        Assert.Equal("border:WardenOfTheMarches", Assert.Single(withdrawn).Id);
        Assert.Null(_rig.Offices.Find("border:WardenOfTheMarches"));
    }

    [Fact]
    public void Withdraw_RemovesTheConstable_WhenTheSeatIsNowATown()
    {
        _rig.OfficeSurvey.Execute(new[] { ShireFixtures.Royal("essex", "york", ShireFixtures.Castle("c1")) });
        Shire[] redrawn = { ShireFixtures.Royal("essex", "york", ShireFixtures.Town("c1")) };
        _rig.OfficeSurvey.Execute(redrawn);

        IReadOnlyList<Office> withdrawn = _rig.OfficeSurvey.Withdraw(redrawn);

        Assert.Equal("c1:Constable", Assert.Single(withdrawn).Id);
        Assert.NotNull(_rig.Offices.Find("c1:Steward"));
    }

    [Fact]
    public void Withdraw_RemovesEveryOfficeOfAShireThatIsGone()
    {
        _rig.OfficeSurvey.Execute(new[]
        {
            ShireFixtures.Royal("essex", "york", ShireFixtures.Town("t1")),
            ShireFixtures.Royal("kent", "york", ShireFixtures.Village("v1"))
        });

        IReadOnlyList<Office> withdrawn = _rig.OfficeSurvey.Withdraw(
            new[] { ShireFixtures.Royal("essex", "york", ShireFixtures.Town("t1")) });

        Assert.Equal(
            new[] { "kent:JusticeOfThePeace", "kent:Sheriff", "v1:Bailiff" },
            withdrawn.Select(office => office.Id).OrderBy(id => id, StringComparer.Ordinal));
        Assert.Empty(_rig.Offices.InShire("kent"));
    }

    [Fact]
    public void Withdraw_LeavesTheOfficesTheShiresStillYield()
    {
        Shire[] shires = { ShireFixtures.March("border", "york", ShireFixtures.Town("t1"), ShireFixtures.Castle("c1")) };
        _rig.OfficeSurvey.Execute(shires);

        IReadOnlyList<Office> withdrawn = _rig.OfficeSurvey.Withdraw(shires);

        Assert.Empty(withdrawn);
        Assert.Equal(5, _rig.Offices.GetAll().Count);
    }

    [Fact]
    public void Withdraw_ReturnsTheOfficeAsItStood_WithTheHouseThatHeldIt()
    {
        _rig.OfficeSurvey.Execute(new[] { ShireFixtures.March("border", "york", ShireFixtures.Town("t1")) });
        _rig.OfficeRegister.Appoint(_rig.Offices.Find("border:WardenOfTheMarches")!, "percy", "york", 3f);

        IReadOnlyList<Office> withdrawn = _rig.OfficeSurvey.Withdraw(
            new[] { ShireFixtures.Royal("border", "york", ShireFixtures.Town("t1")) });

        Office warden = Assert.Single(withdrawn);
        Assert.Equal(("percy", "york"), (warden.HolderClanId, warden.GrantedByPatronId));
        Assert.Empty(_rig.Offices.HeldBy("percy"));
    }

    [Fact]
    public void Withdraw_RemovesNothing_WhenTheDrawingIsNotAllTheMapYields()
    {
        _rig.OfficeSurvey.Execute(new[]
        {
            ShireFixtures.Royal("essex", "york", ShireFixtures.Town("t1")),
            ShireFixtures.March("border", "york", ShireFixtures.Village("v1"))
        });
        _rig.World.ShiresAreAuthoritative = false;

        IReadOnlyList<Office> withdrawn = _rig.OfficeSurvey.Withdraw(
            new[] { ShireFixtures.Royal("essex", "york", ShireFixtures.Town("t1")) });

        Assert.Empty(withdrawn);
        Assert.Equal(7, _rig.Offices.GetAll().Count);
    }

    [Fact]
    public void Withdraw_RemovesWhatIsMissing_OnceTheDrawingIsAllTheMapYieldsAgain()
    {
        _rig.OfficeSurvey.Execute(new[] { ShireFixtures.March("border", "york", ShireFixtures.Town("t1")) });
        Shire[] plain = { ShireFixtures.Royal("border", "york", ShireFixtures.Town("t1")) };
        _rig.World.ShiresAreAuthoritative = false;
        _rig.OfficeSurvey.Withdraw(plain);
        _rig.World.ShiresAreAuthoritative = true;

        IReadOnlyList<Office> withdrawn = _rig.OfficeSurvey.Withdraw(plain);

        Assert.Equal("border:WardenOfTheMarches", Assert.Single(withdrawn).Id);
    }

    [Fact]
    public void Withdraw_RemovesNothing_WhenNoShireIsDrawn()
    {
        _rig.OfficeSurvey.Execute(new[] { ShireFixtures.Royal("essex", "york", ShireFixtures.Town("t1")) });

        IReadOnlyList<Office> withdrawn = _rig.OfficeSurvey.Withdraw(Array.Empty<Shire>());

        Assert.Empty(withdrawn);
        Assert.Equal(3, _rig.Offices.GetAll().Count);
    }
}

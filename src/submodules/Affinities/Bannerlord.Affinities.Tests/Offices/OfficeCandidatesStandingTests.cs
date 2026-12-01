using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Tests.Fakes;
using Bannerlord.Affinities.Tests.JurisdictionTests;
using Xunit;

namespace Bannerlord.Affinities.Tests.OfficesTests;

public class OfficeCandidatesStandingTests
{
    private readonly Rig _rig = new();
    private readonly Office _office = new("essex:JusticeOfThePeace", OfficeKind.JusticeOfThePeace, "essex", "essex");

    public OfficeCandidatesStandingTests()
    {
        ShireFixtures.Govern(_rig, ShireFixtures.Royal("essex", "york", ShireFixtures.Town("t1")));
        ShireFixtures.AddHouseOfRank(_rig, "york", Dignity.Baron);
        ShireFixtures.AddHouseOfRank(_rig, "gentry", Dignity.Esquire);
        ShireFixtures.AddHouseOfRank(_rig, "retainer", Dignity.Esquire);
        _rig.World.LordBySettlement["t1"] = "gentry";
        _rig.Indentures.Save(new Indenture("retainer", "york", 0, 0f));
    }

    [Fact]
    public void For_NamesTheRetainerAndTheGentryOfTheShire_WhileTheirHousesStand()
    {
        Assert.Equal(new[] { "retainer", "gentry" }, _rig.OfficeCandidates.For(_office, "york"));
    }

    [Fact]
    public void For_LeavesOutAGentryHouseThatIsNoMore()
    {
        _rig.World.FallenHouses.Add("gentry");

        Assert.Equal(new[] { "retainer" }, _rig.OfficeCandidates.For(_office, "york"));
    }

    [Fact]
    public void For_LeavesOutARetainerWhoseHouseIsNoMore()
    {
        _rig.World.FallenHouses.Add("retainer");

        Assert.Equal(new[] { "gentry" }, _rig.OfficeCandidates.For(_office, "york"));
    }

    [Fact]
    public void Execute_GivesNoOfficeToAHouseThatIsNoMore_WhenThePatronsFillTheirVacancies()
    {
        _rig.Offices.Save(_office);
        _rig.World.FallenHouses.Add("retainer");

        _rig.FillVacancies.Execute(5f, null);

        Assert.Equal("gentry", _rig.Offices.Find(_office.Id)!.HolderClanId);
    }
}

using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Tests.Fakes;
using Bannerlord.Affinities.Tests.JurisdictionTests;
using Xunit;

namespace Bannerlord.Affinities.Tests.OfficesTests;

/// <summary>The bailiff of "v1" is in the gift of its lord, an esquire's house; the justice of Ely in the see's.</summary>
public class PetitionAbovePatronTests
{
    private readonly Rig _rig = new();

    public PetitionAbovePatronTests()
    {
        ShireFixtures.Govern(
            _rig,
            ShireFixtures.Royal("essex", "york", ShireFixtures.Village("v1")),
            ShireFixtures.Ecclesiastical("ely", "york", "see_ely", "Ely", ShireFixtures.Village("v2")));
        ShireFixtures.AddHouseOfRank(_rig, "squire", Dignity.Esquire);
        _rig.World.LordBySettlement["v1"] = "squire";
        _rig.Offices.Save(new Office("v1:Bailiff", OfficeKind.Bailiff, "v1", "essex"));
        _rig.Offices.Save(new Office("ely:JusticeOfThePeace", OfficeKind.JusticeOfThePeace, "ely", "ely"));
    }

    [Fact]
    public void Execute_ReturnsAbovePatron_WhenThePetitionersHouseStandsAboveThePatrons()
    {
        Petitioner(Dignity.Knight, "squire");

        PetitionResult result = _rig.PetitionOffice.Execute("hero_clan", "clan", "v1:Bailiff", 5f);

        Assert.Equal(PetitionResult.AbovePatron, result);
        Assert.Null(_rig.Offices.Find("v1:Bailiff")!.HolderClanId);
        Assert.Equal(100, _rig.Favour.FavourWith("hero_clan", "squire"));
    }

    [Fact]
    public void Execute_Appoints_WhenThePetitionerIsOfThePatronsOwnDegree()
    {
        Petitioner(Dignity.Esquire, "squire");

        PetitionResult result = _rig.PetitionOffice.Execute("hero_clan", "clan", "v1:Bailiff", 5f);

        Assert.Equal(PetitionResult.Appointed, result);
    }

    [Fact]
    public void Execute_AppointsABaronToASeesOffice_BecauseASeeHasNoDegree()
    {
        Petitioner(Dignity.Baron, "see_ely");

        PetitionResult result = _rig.PetitionOffice.Execute("hero_clan", "clan", "ely:JusticeOfThePeace", 5f);

        Assert.Equal(PetitionResult.Appointed, result);
        Assert.Equal("clan", _rig.Offices.Find("ely:JusticeOfThePeace")!.HolderClanId);
    }

    [Fact]
    public void Refusal_IsRankTooLow_BeforeAbovePatron()
    {
        ShireFixtures.AddHouseOfRank(_rig, "churl", Dignity.Commoner);
        _rig.World.LordBySettlement["t1"] = "churl";
        var steward = new Office("t1:Steward", OfficeKind.Steward, "t1", "essex");
        Petitioner(Dignity.Gentleman, "churl");

        Assert.Equal(PetitionResult.RankTooLow, _rig.PetitionOffice.Refusal("hero_clan", "clan", steward, "churl"));
    }

    [Fact]
    public void Refusal_IsAbovePatron_BeforeFavourTooLow()
    {
        Petitioner(Dignity.Knight, "squire");
        _rig.Favour.Set("hero_clan", "squire", 0);

        Assert.Equal(
            PetitionResult.AbovePatron,
            _rig.PetitionOffice.Refusal("hero_clan", "clan", _rig.Offices.Find("v1:Bailiff")!, "squire"));
    }

    private void Petitioner(Dignity rank, string patronId)
    {
        ShireFixtures.AddHouseOfRank(_rig, "clan", rank);
        _rig.Favour.Set("hero_clan", patronId, 100);
    }
}

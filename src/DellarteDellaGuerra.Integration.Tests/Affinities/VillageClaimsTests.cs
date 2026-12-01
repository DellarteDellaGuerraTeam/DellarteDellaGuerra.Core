using Bannerlord.Affinities.Domain.Jurisdiction;
using DellarteDellaGuerra.Domain.Titles.Model;
using DellarteDellaGuerra.Integration.Affinities;

namespace DellarteDellaGuerra.Integration.Tests.Affinities;

public sealed class VillageClaimsTests
{
    [Fact]
    public void Unclaimed_LeavesOutTheVillageALibertyNames_WhenItIsBoundToASeat()
    {
        var villageClaims = new VillageClaims(new[] { Shire("shire_suffolk"), Liberty("liberty_ely", "village_ely") });

        var left = villageClaims.Unclaimed(new[] { "village_lavenham", "village_ely", "village_sudbury" });

        Assert.Equal(new[] { "village_lavenham", "village_sudbury" }, left);
    }

    [Fact]
    public void Unclaimed_LeavesOutEveryVillageOfEveryLiberty_WhenSeveralAreDrawn()
    {
        var villageClaims = new VillageClaims(new[]
        {
            Liberty("liberty_ely", "village_ely", "village_littleport"),
            Liberty("liberty_hexham", "village_hexham")
        });

        var left = villageClaims.Unclaimed(new[] { "village_littleport", "village_hexham", "village_free", "village_ely" });

        Assert.Equal(new[] { "village_free" }, left);
    }

    [Fact]
    public void Unclaimed_KeepsEveryVillageInTheOrderGiven_WhenNoLibertyIsDrawn()
    {
        var villageClaims = new VillageClaims(new[] { Shire("shire_suffolk"), Shire("shire_norfolk") });

        var left = villageClaims.Unclaimed(new[] { "village_b", "village_a" });

        Assert.Equal(new[] { "village_b", "village_a" }, left);
    }

    [Fact]
    public void Unclaimed_IsEmpty_WhenEveryBoundVillageIsClaimed()
    {
        var villageClaims = new VillageClaims(new[] { Liberty("liberty_ely", "village_ely") });

        Assert.Empty(villageClaims.Unclaimed(new[] { "village_ely" }));
    }

    [Fact]
    public void Unclaimed_KeepsTheVillageInItsOldShire_WhenItsLibertyIsRefusedForSharingATitleId()
    {
        var fakeTitleRepository = new FakeTitleRepository()
            .Add(new Title("shire_suffolk", "shire_suffolk", TitleRank.Duke, string.Empty, null))
            .Add(new Title("county_suffolk", "county_suffolk", TitleRank.Baron, "settlement_bury", null));
        var fakeFeudalStructure = new FakeFeudalStructure().WithParent("county_suffolk", "shire_suffolk");
        var refused = new VillageLiberty("county_suffolk", "Isle of Ely", "see_ely", null, new[] { "village_ely" });
        var shireLayout = new ShireLayout(
            fakeFeudalStructure,
            fakeTitleRepository,
            new JurisdictionConfig(Array.Empty<Jurisdiction>(), new[] { refused }));

        var left = new VillageClaims(shireLayout.Execute()).Unclaimed(new[] { "village_ely" });

        Assert.Equal(new[] { "village_ely" }, left);
    }

    [Fact]
    public void Unclaimed_LeavesOutTheVillageACarvedLibertyGivesBack_WhenItIsBoundToTheLibertySeat()
    {
        var fakeTitleRepository = new FakeTitleRepository()
            .Add(new Title("shire_fife", "shire_fife", TitleRank.Duke, string.Empty, null))
            .Add(new Title("county_fife", "county_fife", TitleRank.Baron, "settlement_st_andrews", null))
            .Add(new Title("barony_lochleven", "barony_lochleven", TitleRank.Baron, "settlement_lochleven", null));
        var fakeFeudalStructure = new FakeFeudalStructure()
            .WithParent("county_fife", "shire_fife")
            .WithParent("barony_lochleven", "shire_fife");
        var stAndrews = new Jurisdiction("county_fife", JurisdictionKind.Ecclesiastical, "see_st_andrews", null, false)
        {
            LayVillageIds = new[] { "village_cupar" }
        };
        var shireLayout = new ShireLayout(
            fakeFeudalStructure,
            fakeTitleRepository,
            new JurisdictionConfig(new[] { stAndrews }, Array.Empty<VillageLiberty>()));

        var left = new VillageClaims(shireLayout.Execute()).Unclaimed(new[] { "village_cupar", "village_church" });

        Assert.Equal(new[] { "village_church" }, left);
    }

    private ShireSketch Shire(string id) =>
        new(id, id, Array.Empty<Title>(), JurisdictionKind.Royal, null, null, false);

    private ShireSketch Liberty(string id, params string[] villageIds) =>
        new(id, id, Array.Empty<Title>(), JurisdictionKind.Ecclesiastical, "see", null, false) { VillageIds = villageIds };
}

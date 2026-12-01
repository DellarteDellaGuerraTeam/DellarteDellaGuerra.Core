using Bannerlord.Affinities.Domain.Jurisdiction;
using DellarteDellaGuerra.Domain.Titles.Model;
using DellarteDellaGuerra.Integration.Affinities;

namespace DellarteDellaGuerra.Integration.Tests.Affinities;

public sealed class VillageLibertyLayoutTests
{
    private readonly FakeFeudalStructure _fakeFeudalStructure = new();
    private readonly FakeTitleRepository _fakeTitleRepository = new();
    private readonly List<Jurisdiction> _jurisdictions = new();
    private readonly List<VillageLiberty> _villageLiberties = new();

    public VillageLibertyLayoutTests()
    {
        AddGroup("shire_suffolk");
        AddSeated("county_suffolk", "shire_suffolk");
        AddSeated("barony_clare", "shire_suffolk");
    }

    [Fact]
    public void Execute_DrawsAVillageLibertyAsAChurchShireOfItsOwn_WhenOneIsConfigured()
    {
        _villageLiberties.Add(Ely());

        ShireSketch liberty = NewLayout().Execute().Single(shire => shire.Id == "liberty_ely");

        Assert.Equal("Isle of Ely", liberty.Name);
        Assert.Equal(JurisdictionKind.Ecclesiastical, liberty.Kind);
        Assert.Equal("see_ely", liberty.SeeId);
        Assert.Equal("the Bishop of Ely", liberty.SeeName);
        Assert.Equal(new[] { "village_ely", "village_littleport" }, liberty.VillageIds);
    }

    [Fact]
    public void Execute_GivesAVillageLibertyNoTitle_WhenItIsDrawn()
    {
        _villageLiberties.Add(Ely());

        ShireSketch liberty = NewLayout().Execute().Single(shire => shire.Id == "liberty_ely");

        Assert.Empty(liberty.SeatedTitles);
    }

    [Fact]
    public void Execute_MakesAVillageLibertyNeitherAMarchNorAPalatinate_WhenItIsDrawn()
    {
        _jurisdictions.Add(new Jurisdiction("shire_suffolk", JurisdictionKind.Royal, null, null, true));
        _villageLiberties.Add(Ely());

        ShireSketch liberty = NewLayout().Execute().Single(shire => shire.Id == "liberty_ely");

        Assert.False(liberty.IsMarch);
        Assert.False(liberty.IsPalatinate);
    }

    [Fact]
    public void Execute_LeavesTheShiresDrawnFromTitlesAsTheyWere_WhenAVillageLibertyIsConfigured()
    {
        _jurisdictions.Add(new Jurisdiction(
            "county_suffolk", JurisdictionKind.Ecclesiastical, "see_bury", "the Abbot of Bury St Edmunds", false));
        _villageLiberties.Add(Ely());

        var shires = NewLayout().Execute();

        ShireSketch carved = shires.Single(shire => shire.Id == "county_suffolk");
        ShireSketch rest = shires.Single(shire => shire.Id == "shire_suffolk");
        Assert.Equal("county_suffolk", Assert.Single(carved.SeatedTitles).Id);
        Assert.Equal("see_bury", carved.SeeId);
        Assert.Empty(carved.VillageIds);
        Assert.Equal("barony_clare", Assert.Single(rest.SeatedTitles).Id);
        Assert.Equal(JurisdictionKind.Royal, rest.Kind);
        Assert.Empty(rest.VillageIds);
    }

    [Fact]
    public void Execute_ListsAVillageLibertyAmongTheShiresInOrderOfTheirIds_WhenItIsDrawn()
    {
        _villageLiberties.Add(Ely());
        _villageLiberties.Add(new VillageLiberty("abbey_lands", "Abbey Lands", "see_abbey", null, new[] { "village_abbey" }));

        var shires = NewLayout().Execute();

        Assert.Equal(new[] { "abbey_lands", "liberty_ely", "shire_suffolk" }, shires.Select(shire => shire.Id));
    }

    [Fact]
    public void Execute_DrawsNoVillageLiberty_WhenNoTitleIsDrawnYet()
    {
        var layout = new ShireLayout(
            new FakeFeudalStructure(),
            new FakeTitleRepository(),
            new JurisdictionConfig(_jurisdictions, new[] { Ely() }));

        Assert.Empty(layout.Execute());
    }

    [Fact]
    public void Execute_LeavesOutAVillageLiberty_WhenATitleAlreadyHasItsId()
    {
        _villageLiberties.Add(Ely() with { Id = "county_suffolk" });

        var shires = NewLayout().Execute();

        Assert.Equal(new[] { "shire_suffolk" }, shires.Select(shire => shire.Id));
        Assert.All(shires, shire => Assert.Empty(shire.VillageIds));
    }

    [Fact]
    public void Execute_LeavesOutAVillageLiberty_WhenAGroupOfTitlesAlreadyHasItsId()
    {
        _villageLiberties.Add(Ely() with { Id = "shire_suffolk" });

        ShireSketch shire = Assert.Single(NewLayout().Execute());

        Assert.Equal(2, shire.SeatedTitles.Count);
        Assert.Empty(shire.VillageIds);
    }

    [Fact]
    public void RefusedLibertyIds_NamesTheVillageLiberty_WhenATitleAlreadyHasItsId()
    {
        _villageLiberties.Add(Ely());
        _villageLiberties.Add(Ely() with { Id = "county_suffolk", VillageIds = new[] { "village_other" } });

        Assert.Equal(new[] { "county_suffolk" }, NewLayout().RefusedLibertyIds());
    }

    [Fact]
    public void RefusedLibertyIds_IsEmpty_WhenNoVillageLibertySharesATitleId()
    {
        _villageLiberties.Add(Ely());

        Assert.Empty(NewLayout().RefusedLibertyIds());
    }

    private ShireLayout NewLayout() =>
        new(_fakeFeudalStructure, _fakeTitleRepository, new JurisdictionConfig(_jurisdictions, _villageLiberties));

    private VillageLiberty Ely() =>
        new("liberty_ely", "Isle of Ely", "see_ely", "the Bishop of Ely", new[] { "village_ely", "village_littleport" });

    private void AddGroup(string id)
    {
        _fakeTitleRepository.Add(new Title(id, id, TitleRank.Duke, string.Empty, null));
    }

    private void AddSeated(string id, string parentId)
    {
        _fakeTitleRepository.Add(new Title(id, id, TitleRank.Baron, "settlement_" + id, null));
        _fakeFeudalStructure.WithParent(id, parentId);
    }
}

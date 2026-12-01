using System.Xml.Linq;
using Bannerlord.Affinities.Domain.Jurisdiction;
using DellarteDellaGuerra.Domain.Titles.Model;
using DellarteDellaGuerra.Infrastructure.Titles;
using DellarteDellaGuerra.Integration.Affinities;

namespace DellarteDellaGuerra.Integration.Tests.Affinities;

/// <summary>
/// The jurisdictions file that ships with the mod, laid over the titles file that ships with it
/// and over the map module's settlements.
/// </summary>
public sealed class ShippedLibertiesTests
{
    private readonly ShippedConfigFiles _shippedConfigFiles = new();
    private readonly JurisdictionConfig _jurisdictionConfig;
    private readonly IReadOnlyList<Title> _titles;
    private readonly ShireLayout _shireLayout;

    public ShippedLibertiesTests()
    {
        using FileStream jurisdictionsStream = File.OpenRead(_shippedConfigFiles.Jurisdictions());
        using FileStream titlesStream = File.OpenRead(_shippedConfigFiles.Titles());
        var structure = new XmlFeudalStructure(FeudalStructureParser.Parse(titlesStream));
        var fakeTitleRepository = new FakeTitleRepository();

        _jurisdictionConfig = new JurisdictionParser().Parse(jurisdictionsStream);
        _titles = structure.BuildInitialTitles(new FakeGenealogy());

        foreach (Title title in _titles)
        {
            fakeTitleRepository.Add(title);
        }

        _shireLayout = new ShireLayout(structure, fakeTitleRepository, _jurisdictionConfig);
    }

    [Theory]
    [InlineData("liberty_isle_of_ely", "Isle of Ely", "see_ely", "village_Ely_Cathedral")]
    [InlineData("liberty_hexhamshire", "Hexhamshire", "see_york", "village_Hexham_Abbey")]
    [InlineData("liberty_soke_of_peterborough", "Soke of Peterborough", "see_peterborough", "village_Peterborough")]
    [InlineData("liberty_st_albans", "Liberty of St Albans", "see_st_albans", "village_St_Albans")]
    [InlineData("liberty_islandshire", "Islandshire", "see_durham", "village_Lindisfarne_Priory")]
    [InlineData("liberty_regality_of_arbroath", "Regality of Arbroath", "see_arbroath", "dadg_sco_arbroath_abbey")]
    public void Execute_DrawsEachShippedVillageLibertyAsAChurchShire_OverTheShippedTitles(
        string id, string name, string seeId, string villageId)
    {
        ShireSketch liberty = _shireLayout.Execute().Single(shire => shire.Id == id);

        Assert.Equal(name, liberty.Name);
        Assert.Equal(JurisdictionKind.Ecclesiastical, liberty.Kind);
        Assert.Equal(seeId, liberty.SeeId);
        Assert.Equal(new[] { villageId }, liberty.VillageIds);
        Assert.Empty(liberty.SeatedTitles);
        Assert.False(liberty.IsPalatinate);
    }

    [Fact]
    public void RefusedLibertyIds_IsEmpty_OverTheShippedTitles()
    {
        Assert.Empty(_shireLayout.RefusedLibertyIds());
    }

    [Fact]
    public void Execute_DrawsEveryShireIdOnce_OverTheShippedTitles()
    {
        List<string> shireIds = _shireLayout.Execute().Select(shire => shire.Id).ToList();

        Assert.Equal(shireIds.Distinct().Count(), shireIds.Count);
    }

    [Theory]
    [InlineData("county_suffolk", "see_bury_st_edmunds")]
    [InlineData("county_fife", "see_st_andrews")]
    [InlineData("county_hamilton", "see_glasgow")]
    [InlineData("region_durham", "see_durham")]
    public void Execute_KeepsTheChurchLandDrawnFromTitles_BesideTheVillageLiberties(string shireId, string seeId)
    {
        ShireSketch shire = _shireLayout.Execute().Single(candidate => candidate.Id == shireId);

        Assert.Equal(JurisdictionKind.Ecclesiastical, shire.Kind);
        Assert.Equal(seeId, shire.SeeId);
        Assert.NotEmpty(shire.SeatedTitles);
        Assert.Empty(shire.VillageIds);
    }

    [Fact]
    public void EveryShippedJurisdiction_NamesATitleOfTheShippedTitles()
    {
        HashSet<string> titleIds = _titles.Select(title => title.Id).ToHashSet(StringComparer.Ordinal);

        Assert.All(_jurisdictionConfig.Jurisdictions, jurisdiction => Assert.Contains(jurisdiction.TitleId, titleIds));
    }

    [Fact]
    public void NoShippedVillageLiberty_NamesTheSeatOfATitle()
    {
        HashSet<string> seatIds = _titles.Select(title => title.SeatSettlementId).ToHashSet(StringComparer.Ordinal);

        Assert.All(
            _jurisdictionConfig.VillageLiberties.SelectMany(liberty => liberty.VillageIds),
            villageId => Assert.DoesNotContain(villageId, seatIds));
    }

    [Fact]
    public void Execute_GivesCuparAndDirletonBackToTheSheriffdomOfFife_OverTheShippedTitles()
    {
        var shires = _shireLayout.Execute();

        ShireSketch fife = shires.Single(shire => shire.Id == "shire_fife");
        ShireSketch stAndrews = shires.Single(shire => shire.Id == "county_fife");
        Assert.Equal(new[] { "dadg_sco_cupar_village", "dadg_sco_dirleton_castle" }, fife.VillageIds);
        Assert.Equal(JurisdictionKind.Royal, fife.Kind);
        Assert.Null(fife.SeeId);
        Assert.Empty(stAndrews.VillageIds);
    }

    [Fact]
    public void UnableToGiveBackTitleIds_IsEmpty_OverTheShippedTitles()
    {
        Assert.Empty(_shireLayout.UnableToGiveBackTitleIds());
    }

    [Fact]
    public void OnlyTheSheriffdomOfFife_TakesVillagesBack_OverTheShippedTitles()
    {
        IEnumerable<ShireSketch> takingVillagesBack = _shireLayout.Execute()
            .Where(shire => shire.SeatedTitles.Count > 0 && shire.VillageIds.Count > 0);

        Assert.Equal("shire_fife", Assert.Single(takingVillagesBack).Id);
    }

    [Fact]
    [Trait("Category", "DADG content integration")]
    public void EveryShippedLayVillage_IsAVillageOfTheMap_BoundToTheSeatOfItsLiberty()
    {
        Dictionary<string, XElement> settlements = XDocument.Load(_shippedConfigFiles.MapSettlements())
            .Descendants("Settlement")
            .ToDictionary(settlement => (string)settlement.Attribute("id")!, StringComparer.Ordinal);
        List<string> layVillageIds = _jurisdictionConfig.Jurisdictions
            .SelectMany(jurisdiction => jurisdiction.LayVillageIds)
            .ToList();

        Assert.Equal(2, layVillageIds.Count);
        Assert.All(
            layVillageIds,
            villageId =>
            {
                Assert.True(settlements.ContainsKey(villageId), villageId + " is not a settlement of the map");
                XElement village = Assert.Single(settlements[villageId].Descendants("Village"));
                Assert.Equal("Settlement." + _shireLayout.SeatGivingBack(villageId), (string?)village.Attribute("bound"));
                Assert.Equal("Settlement.dadg_sco_st_andrews_town", (string?)village.Attribute("bound"));
            });
    }

    [Theory]
    [Trait("Category", "DADG content integration")]
    [InlineData("liberty_islandshire", "dadg_Bamburgh_castle", "shire_northumberland")]
    [InlineData("liberty_regality_of_arbroath", "dadg_sco_dundee_town", "region_fife_gowrie_angus")]
    public void IslandshireAndArbroath_TakeTheirVillageFromALaySeatOfALayShire(
        string libertyId, string seatId, string layShireId)
    {
        string villageId = _jurisdictionConfig.VillageLiberties.Single(liberty => liberty.Id == libertyId).VillageIds.Single();
        XElement village = XDocument.Load(_shippedConfigFiles.MapSettlements())
            .Descendants("Settlement")
            .Single(settlement => (string?)settlement.Attribute("id") == villageId)
            .Descendants("Village")
            .Single();

        ShireSketch layShire = _shireLayout.Execute()
            .Single(shire => shire.SeatedTitles.Any(title => title.SeatSettlementId == seatId));

        Assert.Equal("Settlement." + seatId, (string?)village.Attribute("bound"));
        Assert.Equal((layShireId, JurisdictionKind.Royal), (layShire.Id, layShire.Kind));
    }

    [Fact]
    [Trait("Category", "DADG content integration")]
    public void EveryShippedVillageLiberty_NamesVillagesOfTheMap()
    {
        Dictionary<string, XElement> settlements = XDocument.Load(_shippedConfigFiles.MapSettlements())
            .Descendants("Settlement")
            .ToDictionary(settlement => (string)settlement.Attribute("id")!, StringComparer.Ordinal);

        Assert.All(
            _jurisdictionConfig.VillageLiberties.SelectMany(liberty => liberty.VillageIds),
            villageId =>
            {
                Assert.True(settlements.ContainsKey(villageId), villageId + " is not a settlement of the map");
                Assert.Single(settlements[villageId].Descendants("Village"));
            });
    }
}

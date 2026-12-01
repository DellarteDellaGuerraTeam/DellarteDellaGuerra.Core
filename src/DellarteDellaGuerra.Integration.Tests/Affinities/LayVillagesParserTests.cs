using System.Text;
using DellarteDellaGuerra.Integration.Affinities;

namespace DellarteDellaGuerra.Integration.Tests.Affinities;

public sealed class LayVillagesParserTests
{
    private const string Fife =
        "<Jurisdiction titleId=\"county_fife\" kind=\"Ecclesiastical\" seeId=\"see_st_andrews\" ";

    private readonly JurisdictionParser _jurisdictionParser = new();
    private readonly ShippedConfigFiles _shippedConfigFiles = new();

    [Fact]
    public void Parse_ReadsTheLayVillageOfAnEntry_WhenItNamesOne()
    {
        JurisdictionConfig config = ParseText("<Jurisdictions>" + Fife + "layVillages=\"village_cupar\" /></Jurisdictions>");

        Assert.Equal(new[] { "village_cupar" }, Assert.Single(config.Jurisdictions).LayVillageIds);
    }

    [Fact]
    public void Parse_ReadsSeveralLayVillages_WhenTheyAreWrittenWithCommasBetweenThem()
    {
        JurisdictionConfig config = ParseText(
            "<Jurisdictions>" + Fife + "layVillages=\"village_cupar , village_dirleton,village_leuchars\" /></Jurisdictions>");

        Assert.Equal(
            new[] { "village_cupar", "village_dirleton", "village_leuchars" },
            Assert.Single(config.Jurisdictions).LayVillageIds);
    }

    [Theory]
    [InlineData("")]
    [InlineData("layVillages=\"\"")]
    [InlineData("layVillages=\" , \"")]
    public void Parse_ReadsNoLayVillage_WhenTheEntryNamesNone(string attribute)
    {
        JurisdictionConfig config = ParseText("<Jurisdictions>" + Fife + attribute + " /></Jurisdictions>");

        Assert.Empty(Assert.Single(config.Jurisdictions).LayVillageIds);
    }

    [Fact]
    public void Parse_KeepsTheRestOfTheEntry_WhenItNamesLayVillages()
    {
        JurisdictionConfig config = ParseText(
            "<Jurisdictions>" + Fife + "seeName=\"the Bishop of St Andrews\" layVillages=\"village_cupar\" /></Jurisdictions>");

        Jurisdiction jurisdiction = Assert.Single(config.Jurisdictions);
        Assert.Equal("county_fife", jurisdiction.TitleId);
        Assert.Equal("see_st_andrews", jurisdiction.SeeId);
        Assert.Equal("the Bishop of St Andrews", jurisdiction.SeeName);
    }

    [Fact]
    public void Parse_Throws_WhenALayVillageIsAlsoTheVillageOfAVillageLiberty()
    {
        Assert.Throws<InvalidOperationException>(
            () => ParseText(
                "<Jurisdictions>" + Fife + "layVillages=\"village_cupar\" /><VillageLiberty id=\"liberty_a\" seeId=\"see_a\" villages=\"village_cupar\" /></Jurisdictions>"));
    }

    [Fact]
    public void Parse_Throws_WhenTwoEntriesNameTheSameLayVillage()
    {
        Assert.Throws<InvalidOperationException>(
            () => ParseText(
                "<Jurisdictions>" + Fife + "layVillages=\"village_cupar\" /><Jurisdiction titleId=\"county_other\" layVillages=\"village_cupar\" /></Jurisdictions>"));
    }

    [Fact]
    public void Parse_Throws_WhenOneEntryNamesALayVillageTwice()
    {
        Assert.Throws<InvalidOperationException>(
            () => ParseText("<Jurisdictions>" + Fife + "layVillages=\"village_cupar, village_cupar\" /></Jurisdictions>"));
    }

    [Fact]
    public void Parse_ReadsCuparAndDirletonAsTheLayVillagesOfStAndrews_InTheShippedConfiguration()
    {
        using FileStream stream = File.OpenRead(_shippedConfigFiles.Jurisdictions());

        Jurisdiction fife = _jurisdictionParser.Parse(stream).Jurisdictions.Single(entry => entry.TitleId == "county_fife");

        Assert.Equal(new[] { "dadg_sco_cupar_village", "dadg_sco_dirleton_castle" }, fife.LayVillageIds);
    }

    [Fact]
    public void Parse_GivesNoOtherEntryLayVillages_InTheShippedConfiguration()
    {
        using FileStream stream = File.OpenRead(_shippedConfigFiles.Jurisdictions());

        IEnumerable<Jurisdiction> others =
            _jurisdictionParser.Parse(stream).Jurisdictions.Where(entry => entry.TitleId != "county_fife");

        Assert.All(others, entry => Assert.Empty(entry.LayVillageIds));
    }

    private JurisdictionConfig ParseText(string xml)
    {
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(xml));

        return _jurisdictionParser.Parse(stream);
    }
}

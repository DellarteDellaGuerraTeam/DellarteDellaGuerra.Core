using System.Text;
using DellarteDellaGuerra.Integration.Affinities;

namespace DellarteDellaGuerra.Integration.Tests.Affinities;

public sealed class VillageLibertyParserTests
{
    private readonly JurisdictionParser _jurisdictionParser = new();
    private readonly ShippedConfigFiles _shippedConfigFiles = new();

    [Fact]
    public void Parse_ReadsEveryFieldOfAVillageLiberty_WhenTheEntryIsComplete()
    {
        JurisdictionConfig config = ParseText(
            "<Jurisdictions><VillageLiberty id=\"liberty_ely\" name=\"Isle of Ely\" seeId=\"see_ely\" seeName=\"the Bishop of Ely\" villages=\"village_ely\" /></Jurisdictions>");

        VillageLiberty liberty = Assert.Single(config.VillageLiberties);
        Assert.Equal("liberty_ely", liberty.Id);
        Assert.Equal("Isle of Ely", liberty.Name);
        Assert.Equal("see_ely", liberty.SeeId);
        Assert.Equal("the Bishop of Ely", liberty.SeeName);
        Assert.Equal(new[] { "village_ely" }, liberty.VillageIds);
    }

    [Fact]
    public void Parse_ReadsSeveralVillages_WhenTheyAreWrittenWithCommasBetweenThem()
    {
        JurisdictionConfig config = ParseText(
            "<Jurisdictions><VillageLiberty id=\"liberty_ely\" seeId=\"see_ely\" villages=\"village_a, village_b ,village_c\" /></Jurisdictions>");

        Assert.Equal(new[] { "village_a", "village_b", "village_c" }, Assert.Single(config.VillageLiberties).VillageIds);
    }

    [Fact]
    public void Parse_NamesAVillageLibertyByItsId_WhenNoNameIsWritten()
    {
        JurisdictionConfig config = ParseText(
            "<Jurisdictions><VillageLiberty id=\"liberty_ely\" seeId=\"see_ely\" villages=\"village_ely\" /></Jurisdictions>");

        VillageLiberty liberty = Assert.Single(config.VillageLiberties);
        Assert.Equal("liberty_ely", liberty.Name);
        Assert.Null(liberty.SeeName);
    }

    [Fact]
    public void Parse_ReadsNoVillageLiberty_WhenTheFileHasOnlyOrdinaryEntries()
    {
        JurisdictionConfig config = ParseText(
            "<Jurisdictions><Jurisdiction titleId=\"region_chester\" kind=\"Palatine\" /></Jurisdictions>");

        Assert.Empty(config.VillageLiberties);
        Assert.Equal("region_chester", Assert.Single(config.Jurisdictions).TitleId);
    }

    [Fact]
    public void Parse_KeepsTheOrdinaryEntries_WhenAVillageLibertyIsWrittenBesideThem()
    {
        JurisdictionConfig config = ParseText(
            "<Jurisdictions><Jurisdiction titleId=\"a\" /><VillageLiberty id=\"liberty_ely\" seeId=\"see_ely\" villages=\"village_ely\" /><Jurisdiction titleId=\"b\" /></Jurisdictions>");

        Assert.Equal(new[] { "a", "b" }, config.Jurisdictions.Select(jurisdiction => jurisdiction.TitleId));
        Assert.Equal("liberty_ely", Assert.Single(config.VillageLiberties).Id);
    }

    [Theory]
    [InlineData("seeId=\"see_ely\" villages=\"village_ely\"")]
    [InlineData("id=\"\" seeId=\"see_ely\" villages=\"village_ely\"")]
    public void Parse_Throws_WhenAVillageLibertyHasNoId(string attributes)
    {
        Assert.Throws<InvalidOperationException>(
            () => ParseText("<Jurisdictions><VillageLiberty " + attributes + " /></Jurisdictions>"));
    }

    [Theory]
    [InlineData("id=\"liberty_ely\" villages=\"village_ely\"")]
    [InlineData("id=\"liberty_ely\" seeId=\" \" villages=\"village_ely\"")]
    public void Parse_Throws_WhenAVillageLibertyHasNoSee(string attributes)
    {
        Assert.Throws<InvalidOperationException>(
            () => ParseText("<Jurisdictions><VillageLiberty " + attributes + " /></Jurisdictions>"));
    }

    [Theory]
    [InlineData("id=\"liberty_ely\" seeId=\"see_ely\"")]
    [InlineData("id=\"liberty_ely\" seeId=\"see_ely\" villages=\"\"")]
    [InlineData("id=\"liberty_ely\" seeId=\"see_ely\" villages=\" , ,\"")]
    public void Parse_Throws_WhenAVillageLibertyNamesNoVillage(string attributes)
    {
        Assert.Throws<InvalidOperationException>(
            () => ParseText("<Jurisdictions><VillageLiberty " + attributes + " /></Jurisdictions>"));
    }

    [Fact]
    public void Parse_Throws_WhenTwoVillageLibertiesNameTheSameVillage()
    {
        Assert.Throws<InvalidOperationException>(
            () => ParseText(
                "<Jurisdictions><VillageLiberty id=\"liberty_a\" seeId=\"see_a\" villages=\"village_x, village_y\" /><VillageLiberty id=\"liberty_b\" seeId=\"see_b\" villages=\"village_y\" /></Jurisdictions>"));
    }

    [Fact]
    public void Parse_Throws_WhenOneVillageLibertyNamesAVillageTwice()
    {
        Assert.Throws<InvalidOperationException>(
            () => ParseText(
                "<Jurisdictions><VillageLiberty id=\"liberty_a\" seeId=\"see_a\" villages=\"village_x, village_x\" /></Jurisdictions>"));
    }

    [Fact]
    public void Parse_Throws_WhenTwoVillageLibertiesHaveTheSameId()
    {
        Assert.Throws<InvalidOperationException>(
            () => ParseText(
                "<Jurisdictions><VillageLiberty id=\"liberty_a\" seeId=\"see_a\" villages=\"village_x\" /><VillageLiberty id=\"liberty_a\" seeId=\"see_b\" villages=\"village_y\" /></Jurisdictions>"));
    }

    [Theory]
    [InlineData("liberty_isle_of_ely", "Isle of Ely", "see_ely", "the Bishop of Ely", "village_Ely_Cathedral")]
    [InlineData("liberty_hexhamshire", "Hexhamshire", "see_york", "the Archbishop of York", "village_Hexham_Abbey")]
    [InlineData("liberty_soke_of_peterborough", "Soke of Peterborough", "see_peterborough", "the Abbot of Peterborough", "village_Peterborough")]
    [InlineData("liberty_st_albans", "Liberty of St Albans", "see_st_albans", "the Abbot of St Albans", "village_St_Albans")]
    [InlineData("liberty_islandshire", "Islandshire", "see_durham", "the Bishop of Durham", "village_Lindisfarne_Priory")]
    [InlineData("liberty_regality_of_arbroath", "Regality of Arbroath", "see_arbroath", "the Abbot of Arbroath", "dadg_sco_arbroath_abbey")]
    public void Parse_ReadsTheVillageLibertiesOfTheShippedConfiguration(
        string id, string name, string seeId, string seeName, string villageId)
    {
        using FileStream stream = File.OpenRead(_shippedConfigFiles.Jurisdictions());

        VillageLiberty liberty = _jurisdictionParser.Parse(stream).VillageLiberties.Single(candidate => candidate.Id == id);

        Assert.Equal(name, liberty.Name);
        Assert.Equal(seeId, liberty.SeeId);
        Assert.Equal(seeName, liberty.SeeName);
        Assert.Equal(new[] { villageId }, liberty.VillageIds);
    }

    [Fact]
    public void Parse_ReadsSixVillageLiberties_InTheShippedConfiguration()
    {
        using FileStream stream = File.OpenRead(_shippedConfigFiles.Jurisdictions());

        Assert.Equal(6, _jurisdictionParser.Parse(stream).VillageLiberties.Count);
    }

    [Fact]
    public void Parse_GivesIslandshireTheSeeOfDurham_UnderTheNameThePalatinateGivesIt()
    {
        using FileStream stream = File.OpenRead(_shippedConfigFiles.Jurisdictions());

        JurisdictionConfig config = _jurisdictionParser.Parse(stream);

        Jurisdiction durham = config.Jurisdictions.Single(jurisdiction => jurisdiction.TitleId == "region_durham");
        VillageLiberty islandshire = config.VillageLiberties.Single(liberty => liberty.Id == "liberty_islandshire");
        Assert.Equal((durham.SeeId, durham.SeeName), (islandshire.SeeId, islandshire.SeeName));
    }

    [Fact]
    public void TheDeployedCopy_HasTheSameText_AsTheShippedConfiguration()
    {
        string edited = File.ReadAllText(_shippedConfigFiles.Jurisdictions()).Replace("\r\n", "\n");
        string deployed = File.ReadAllText(_shippedConfigFiles.DeployedJurisdictions()).Replace("\r\n", "\n");

        Assert.Equal(edited, deployed);
    }

    private JurisdictionConfig ParseText(string xml)
    {
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(xml));

        return _jurisdictionParser.Parse(stream);
    }
}

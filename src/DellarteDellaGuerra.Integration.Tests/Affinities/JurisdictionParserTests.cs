using System.Text;
using System.Xml;
using Bannerlord.Affinities.Domain.Jurisdiction;
using DellarteDellaGuerra.Integration.Affinities;

namespace DellarteDellaGuerra.Integration.Tests.Affinities;

public sealed class JurisdictionParserTests
{
    private readonly JurisdictionParser _jurisdictionParser = new();
    private readonly ShippedConfigFiles _shippedConfigFiles = new();

    [Fact]
    public void Parse_ReadsEveryField_WhenEntryIsComplete()
    {
        var jurisdictions = ParseText(
            "<Jurisdictions><Jurisdiction titleId=\"region_durham\" kind=\"Ecclesiastical\" seeId=\"see_durham\" seeName=\"the Bishop of Durham\" march=\"true\" /></Jurisdictions>");

        Jurisdiction jurisdiction = Assert.Single(jurisdictions);
        Assert.Equal("region_durham", jurisdiction.TitleId);
        Assert.Equal(JurisdictionKind.Ecclesiastical, jurisdiction.Kind);
        Assert.Equal("see_durham", jurisdiction.SeeId);
        Assert.Equal("the Bishop of Durham", jurisdiction.SeeName);
        Assert.True(jurisdiction.IsMarch);
    }

    [Fact]
    public void Parse_DefaultsToRoyalAndNoMarch_WhenKindAndMarchAreOmitted()
    {
        var jurisdictions = ParseText("<Jurisdictions><Jurisdiction titleId=\"shire_kent\" /></Jurisdictions>");

        Jurisdiction jurisdiction = Assert.Single(jurisdictions);
        Assert.Equal(JurisdictionKind.Royal, jurisdiction.Kind);
        Assert.False(jurisdiction.IsMarch);
        Assert.Null(jurisdiction.SeeId);
        Assert.Null(jurisdiction.SeeName);
    }

    [Fact]
    public void Parse_ReadsAPalatinate_WhenTheEntrySaysSo()
    {
        var jurisdictions = ParseText(
            "<Jurisdictions><Jurisdiction titleId=\"region_durham\" kind=\"Ecclesiastical\" seeId=\"see_durham\" palatinate=\"true\" /></Jurisdictions>");

        Assert.True(Assert.Single(jurisdictions).IsPalatinate);
    }

    [Fact]
    public void Parse_ReadsNoPalatinate_WhenTheEntryIsSilent()
    {
        var jurisdictions = ParseText(
            "<Jurisdictions><Jurisdiction titleId=\"county_suffolk\" kind=\"Ecclesiastical\" seeId=\"see_bury\" /></Jurisdictions>");

        Assert.False(Assert.Single(jurisdictions).IsPalatinate);
    }

    [Fact]
    public void Parse_KeepsEntriesInOrder_WhenSeveralAreListed()
    {
        var jurisdictions = ParseText(
            "<Jurisdictions><Jurisdiction titleId=\"b\" kind=\"Palatine\" /><Jurisdiction titleId=\"a\" /><Jurisdiction titleId=\"c\" march=\"true\" /></Jurisdictions>");

        Assert.Equal(new[] { "b", "a", "c" }, jurisdictions.Select(jurisdiction => jurisdiction.TitleId));
        Assert.Equal(JurisdictionKind.Palatine, jurisdictions[0].Kind);
    }

    [Fact]
    public void Parse_Throws_WhenTitleIdIsMissing()
    {
        Assert.Throws<InvalidOperationException>(
            () => ParseText("<Jurisdictions><Jurisdiction kind=\"Palatine\" /></Jurisdictions>"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void Parse_Throws_WhenTitleIdIsBlank(string titleId)
    {
        Assert.Throws<InvalidOperationException>(
            () => ParseText("<Jurisdictions><Jurisdiction titleId=\"" + titleId + "\" kind=\"Palatine\" /></Jurisdictions>"));
    }

    [Fact]
    public void Parse_Throws_WhenTwoJurisdictionsHaveTheSameTitleId()
    {
        Assert.Throws<InvalidOperationException>(
            () => ParseText(
                "<Jurisdictions><Jurisdiction titleId=\"a\" kind=\"Palatine\" /><Jurisdiction titleId=\"b\" /><Jurisdiction titleId=\"a\" march=\"true\" /></Jurisdictions>"));
    }

    [Fact]
    public void Parse_GivesAConfigurationTheShiresAreDrawnFrom_WhenEveryTitleIdIsWrittenOnce()
    {
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(
            "<Jurisdictions><Jurisdiction titleId=\"a\" kind=\"Palatine\" /><Jurisdiction titleId=\"b\" march=\"true\" /></Jurisdictions>"));
        JurisdictionConfig config = _jurisdictionParser.Parse(stream);

        var shireLayout = new ShireLayout(new FakeFeudalStructure(), new FakeTitleRepository(), config);

        Assert.Empty(shireLayout.Execute());
    }

    [Fact]
    public void Parse_Throws_WhenKindIsUnknown()
    {
        Assert.Throws<InvalidOperationException>(
            () => ParseText("<Jurisdictions><Jurisdiction titleId=\"a\" kind=\"Imperial\" /></Jurisdictions>"));
    }

    [Fact]
    public void Parse_Throws_WhenKindIsANumber()
    {
        Assert.Throws<InvalidOperationException>(
            () => ParseText("<Jurisdictions><Jurisdiction titleId=\"a\" kind=\"7\" /></Jurisdictions>"));
    }

    [Fact]
    public void Parse_Throws_WhenEcclesiasticalHasNoSeeId()
    {
        Assert.Throws<InvalidOperationException>(
            () => ParseText("<Jurisdictions><Jurisdiction titleId=\"a\" kind=\"Ecclesiastical\" /></Jurisdictions>"));
    }

    [Fact]
    public void Parse_Throws_WhenThereIsNoRootElement()
    {
        Assert.Throws<XmlException>(() => ParseText(string.Empty));
    }

    [Fact]
    public void Parse_Throws_WhenXmlIsMalformed()
    {
        Assert.Throws<XmlException>(() => ParseText("<Jurisdictions><Jurisdiction titleId=\"a\" </Jurisdictions>"));
    }

    [Fact]
    public void Parse_ReadsShippedConfiguration_WhenGivenTheRealFile()
    {
        using FileStream stream = File.OpenRead(_shippedConfigFiles.Jurisdictions());

        var jurisdictions = _jurisdictionParser.Parse(stream).Jurisdictions.ToDictionary(jurisdiction => jurisdiction.TitleId);

        Assert.Equal(JurisdictionKind.Ecclesiastical, jurisdictions["region_durham"].Kind);
        Assert.Equal("see_durham", jurisdictions["region_durham"].SeeId);
        Assert.Equal(JurisdictionKind.Palatine, jurisdictions["region_lancaster"].Kind);
        Assert.Equal(JurisdictionKind.Palatine, jurisdictions["region_chester"].Kind);
        Assert.True(jurisdictions["region_east_march"].IsMarch);
        Assert.True(jurisdictions["region_west_march"].IsMarch);
    }

    [Theory]
    [InlineData("county_suffolk", "see_bury_st_edmunds", "the Abbot of Bury St Edmunds")]
    [InlineData("county_fife", "see_st_andrews", "the Bishop of St Andrews")]
    [InlineData("county_hamilton", "see_glasgow", "the Bishop of Glasgow")]
    public void Parse_ReadsTheChurchLibertiesOfTheShippedConfiguration(string titleId, string seeId, string seeName)
    {
        using FileStream stream = File.OpenRead(_shippedConfigFiles.Jurisdictions());

        Jurisdiction liberty = _jurisdictionParser.Parse(stream).Jurisdictions.Single(jurisdiction => jurisdiction.TitleId == titleId);

        Assert.Equal(JurisdictionKind.Ecclesiastical, liberty.Kind);
        Assert.Equal(seeId, liberty.SeeId);
        Assert.Equal(seeName, liberty.SeeName);
        Assert.False(liberty.IsPalatinate);
    }

    [Fact]
    public void Parse_ReadsDurhamAsTheOnePalatinateOfTheShippedConfiguration()
    {
        using FileStream stream = File.OpenRead(_shippedConfigFiles.Jurisdictions());

        Jurisdiction palatinate = _jurisdictionParser.Parse(stream).Jurisdictions.Single(jurisdiction => jurisdiction.IsPalatinate);

        Assert.Equal("region_durham", palatinate.TitleId);
    }

    private IReadOnlyList<Jurisdiction> ParseText(string xml)
    {
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(xml));

        return _jurisdictionParser.Parse(stream).Jurisdictions;
    }
}

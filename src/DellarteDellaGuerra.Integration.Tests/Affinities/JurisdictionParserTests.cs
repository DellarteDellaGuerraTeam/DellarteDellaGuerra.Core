using System.Runtime.CompilerServices;
using System.Text;
using System.Xml;
using Bannerlord.Affinities.Domain.Jurisdiction;
using DellarteDellaGuerra.Integration.Affinities;

namespace DellarteDellaGuerra.Integration.Tests.Affinities;

public sealed class JurisdictionParserTests
{
    private readonly JurisdictionParser _jurisdictionParser = new();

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
        using FileStream stream = File.OpenRead(FindShippedFile());

        var jurisdictions = _jurisdictionParser.Parse(stream).ToDictionary(jurisdiction => jurisdiction.TitleId);

        Assert.Equal(JurisdictionKind.Ecclesiastical, jurisdictions["region_durham"].Kind);
        Assert.Equal("see_durham", jurisdictions["region_durham"].SeeId);
        Assert.Equal(JurisdictionKind.Palatine, jurisdictions["region_lancaster"].Kind);
        Assert.Equal(JurisdictionKind.Palatine, jurisdictions["region_chester"].Kind);
        Assert.True(jurisdictions["region_east_march"].IsMarch);
        Assert.True(jurisdictions["region_west_march"].IsMarch);
    }

    private IReadOnlyList<Jurisdiction> ParseText(string xml)
    {
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(xml));

        return _jurisdictionParser.Parse(stream);
    }

    private static string FindShippedFile([CallerFilePath] string sourcePath = "")
    {
        string? fromBinaries = WalkUpToConfig(AppContext.BaseDirectory);

        // The build may write its binaries outside the repository; the source file's own folder is a sure anchor.
        string? found = fromBinaries ?? WalkUpToConfig(Path.GetDirectoryName(sourcePath));

        return found ?? throw new FileNotFoundException("technical-config/jurisdictions.config.xml was not found");
    }

    private static string? WalkUpToConfig(string? start)
    {
        for (DirectoryInfo? directory = start is null ? null : new DirectoryInfo(start);
             directory is not null;
             directory = directory.Parent)
        {
            string candidate = Path.Combine(directory.FullName, "technical-config", "jurisdictions.config.xml");

            if (File.Exists(candidate))
            {
                return candidate;
            }
        }

        return null;
    }
}

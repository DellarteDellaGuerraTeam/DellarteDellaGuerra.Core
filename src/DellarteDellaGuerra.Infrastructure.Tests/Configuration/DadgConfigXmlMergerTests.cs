using System.Xml.Linq;
using DellarteDellaGuerra.Infrastructure.Configuration.Models;
using DellarteDellaGuerra.Infrastructure.Configuration.Providers;

namespace DellarteDellaGuerra.Infrastructure.Tests.Configuration;

public class DadgConfigXmlMergerTests
{
    private const string File =
        "<DadgConfiguration>\n" +
        "  <!-- kept -->\n" +
        "  <EnableShaderCompilationNotifications>true</EnableShaderCompilationNotifications>\n" +
        "  <ClearShaderCache>false</ClearShaderCache>\n" +
        "  <EnableFemaleFighters>false</EnableFemaleFighters>\n" +
        "  <JoustingConfig>\n" +
        "    <EnableJousting>true</EnableJousting>\n" +
        "    <MinimumRidingSkill>100</MinimumRidingSkill>\n" +
        "    <MinimumPolearmSkill>100</MinimumPolearmSkill>\n" +
        "  </JoustingConfig>\n" +
        "  <CombatConfig>\n" +
        "    <EnableCombatOverhaul>true</EnableCombatOverhaul>\n" +
        "  </CombatConfig>\n" +
        "  <PrivateWarConfig>\n" +
        "    <EnablePrivateWars>true</EnablePrivateWars>\n" +
        "    <EnableClaimWarDeclarations>false</EnableClaimWarDeclarations>\n" +
        "  </PrivateWarConfig>\n" +
        "  <SiegeConfig>\n" +
        "    <EnableSiegeAi>true</EnableSiegeAi>\n" +
        "    <EnableWallCaps>false</EnableWallCaps>\n" +
        "    <EnableSiegeDiagnostics>false</EnableSiegeDiagnostics>\n" +
        "    <WallCapConfig>\n" +
        "      <SquareMetresPerMan>2</SquareMetresPerMan>\n" +
        "      <DefenderSquareMetresPerMan>1.1</DefenderSquareMetresPerMan>\n" +
        "      <LadderTopRadius>6</LadderTopRadius>\n" +
        "    </WallCapConfig>\n" +
        "  </SiegeConfig>\n" +
        "  <FutureSetting>1</FutureSetting>\n" +
        "</DadgConfiguration>";

    private readonly DadgConfigXmlMerger _dadgConfigXmlMerger = new();

    [Fact]
    public void Merge_ChangesOnlyTheEditedValueAndKeepsTheRestOfTheFile()
    {
        var config = new DadgConfig();
        config.SiegeConfig.EnableSiegeAi = false;

        string? merged = _dadgConfigXmlMerger.Merge(File, config);

        Assert.Equal(File.Replace("<EnableSiegeAi>true<", "<EnableSiegeAi>false<"), merged);
    }

    [Fact]
    public void Merge_KeepsWindowsLineEndingsAndTheFinalLineBreak()
    {
        string windowsFile = File.Replace("\n", "\r\n") + "\r\n";
        var config = new DadgConfig { EnableFemaleFighters = true };

        string? merged = _dadgConfigXmlMerger.Merge(windowsFile, config);

        Assert.Equal(windowsFile.Replace("<EnableFemaleFighters>false<", "<EnableFemaleFighters>true<"), merged);
    }

    [Fact]
    public void Merge_WritesFloatsWithAnInvariantDecimalPoint()
    {
        var config = new DadgConfig();
        config.SiegeConfig.WallCapConfig.SquareMetresPerMan = 4.25f;

        string? merged = _dadgConfigXmlMerger.Merge(File, config);

        Assert.Contains("<SquareMetresPerMan>4.25</SquareMetresPerMan>", merged);
    }

    [Fact]
    public void Merge_ReturnsNullWhenTheFileAlreadyHoldsTheValues()
    {
        string? merged = _dadgConfigXmlMerger.Merge(File, new DadgConfig());

        Assert.Null(merged);
    }

    [Fact]
    public void Merge_AddsAnElementTheFileDoesNotHave()
    {
        var config = new DadgConfig();
        config.PrivateWarConfig.PrivateWarEnemyNameplateColorArgb = "FFFF0000";

        string? merged = _dadgConfigXmlMerger.Merge(
            "<DadgConfiguration>\n  <SiegeConfig>\n  </SiegeConfig>\n</DadgConfiguration>", config);

        XElement root = XElement.Parse(merged!);
        Assert.Equal("FFFF0000", root.Element("PrivateWarConfig")!.Element("PrivateWarEnemyNameplateColorArgb")!.Value);
        Assert.Equal("2", root.Element("SiegeConfig")!.Element("WallCapConfig")!.Element("SquareMetresPerMan")!.Value);
    }

    [Fact]
    public void Merge_WritesAClearedColourAsEmptySoTheDefaultApplies()
    {
        var config = new DadgConfig();
        config.PrivateWarConfig.PrivateWarAllyNameplateColorArgb = string.Empty;

        string? merged = _dadgConfigXmlMerger.Merge(
            "<DadgConfiguration><PrivateWarConfig>" +
            "<PrivateWarAllyNameplateColorArgb>FF00FF00</PrivateWarAllyNameplateColorArgb>" +
            "</PrivateWarConfig></DadgConfiguration>", config);

        XElement root = XElement.Parse(merged!);
        Assert.Equal(string.Empty, root.Element("PrivateWarConfig")!.Element("PrivateWarAllyNameplateColorArgb")!.Value);
    }

    [Fact]
    public void Merge_LeavesAFileWithAnotherRootAlone()
    {
        var config = new DadgConfig { EnableFemaleFighters = true };

        string? merged = _dadgConfigXmlMerger.Merge(
            "<Other><EnableFemaleFighters>false</EnableFemaleFighters></Other>", config);

        Assert.Null(merged);
    }
}

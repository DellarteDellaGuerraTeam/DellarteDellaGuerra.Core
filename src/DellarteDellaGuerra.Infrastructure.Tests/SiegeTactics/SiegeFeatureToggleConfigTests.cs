using DellarteDellaGuerra.Infrastructure.Configuration.Models;
using DellarteDellaGuerra.Infrastructure.SiegeTactics;
using DellarteDellaGuerra.Infrastructure.Tests.Configuration;

namespace DellarteDellaGuerra.Infrastructure.Tests.SiegeTactics;

public class SiegeFeatureToggleConfigTests
{
    [Fact]
    public void SiegeAiIsOnAndWallCapsAreOffWhenTheConfigurationIsMissing()
    {
        var toggle = new SiegeFeatureToggleConfig(new FixedConfiguration(null));

        Assert.True(toggle.IsSiegeAiEnabled);
        Assert.False(toggle.AreWallCapsEnabled);
        Assert.False(toggle.IsSiegeDiagnosticsEnabled);
    }

    [Fact]
    public void SiegeDiagnosticsAreOnWhenTheConfigurationTurnsThemOn()
    {
        var config = new DadgConfig { SiegeConfig = new SiegeConfig { EnableSiegeDiagnostics = true } };

        var toggle = new SiegeFeatureToggleConfig(new FixedConfiguration(config));

        Assert.True(toggle.IsSiegeDiagnosticsEnabled);
    }

    [Fact]
    public void WallCapNumbersDefaultWhenTheConfigurationDoesNotMentionThem()
    {
        var limits = new SiegeFeatureToggleConfig(new FixedConfiguration(new DadgConfig())).WallCapLimits;

        Assert.Equal(2f, limits.SquareMetresPerMan);
        Assert.Equal(1.1f, limits.DefenderSquareMetresPerMan);
        Assert.Equal(6f, limits.LadderTopRadius);
    }

    [Fact]
    public void SiegeAiAndWallCapsAreOffWhenTheConfigurationTurnsThemOff()
    {
        var config = new DadgConfig { SiegeConfig = new SiegeConfig { EnableSiegeAi = false, EnableWallCaps = false } };

        var toggle = new SiegeFeatureToggleConfig(new FixedConfiguration(config));

        Assert.False(toggle.IsSiegeAiEnabled);
        Assert.False(toggle.AreWallCapsEnabled);
    }

    [Fact]
    public void WallCapNumbersComeFromTheConfiguration()
    {
        var wallCaps = new WallCapConfig { LadderTopRadius = 3f, SquareMetresPerMan = 4f, DefenderSquareMetresPerMan = 1.5f };
        var config = new DadgConfig { SiegeConfig = new SiegeConfig { WallCapConfig = wallCaps } };

        var limits = new SiegeFeatureToggleConfig(new FixedConfiguration(config)).WallCapLimits;

        Assert.Equal(3f, limits.LadderTopRadius);
        Assert.Equal(4f, limits.SquareMetresPerMan);
        Assert.Equal(1.5f, limits.DefenderSquareMetresPerMan);
    }
}

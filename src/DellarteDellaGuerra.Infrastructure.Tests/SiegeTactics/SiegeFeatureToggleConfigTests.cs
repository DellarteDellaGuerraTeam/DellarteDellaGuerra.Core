using DellarteDellaGuerra.Infrastructure.Configuration.Models;
using DellarteDellaGuerra.Infrastructure.SiegeTactics;
using DellarteDellaGuerra.Infrastructure.Tests.Configuration;

namespace DellarteDellaGuerra.Infrastructure.Tests.SiegeTactics;

public class SiegeFeatureToggleConfigTests
{
    [Fact]
    public void SiegeAiAndAntiBlobAreOnWhenTheConfigurationIsMissing()
    {
        var toggle = new SiegeFeatureToggleConfig(new FixedConfiguration(null));

        Assert.True(toggle.IsSiegeAiEnabled);
        Assert.True(toggle.IsAntiBlobEnabled);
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
    public void AntiBlobNumbersDefaultWhenTheConfigurationDoesNotMentionThem()
    {
        var settings = new SiegeFeatureToggleConfig(new FixedConfiguration(new DadgConfig())).AntiBlobSettings;

        Assert.Equal(3.5f, settings.SquareMetresPerMan);
        Assert.Equal(6f, settings.LadderTopRadius);
    }

    [Fact]
    public void SiegeAiAndAntiBlobAreOffWhenTheConfigurationTurnsThemOff()
    {
        var config = new DadgConfig { SiegeConfig = new SiegeConfig { EnableSiegeAi = false, EnableAntiBlob = false } };

        var toggle = new SiegeFeatureToggleConfig(new FixedConfiguration(config));

        Assert.False(toggle.IsSiegeAiEnabled);
        Assert.False(toggle.IsAntiBlobEnabled);
    }

    [Fact]
    public void AntiBlobNumbersComeFromTheConfiguration()
    {
        var antiBlob = new AntiBlobConfig { LadderTopRadius = 3f, SquareMetresPerMan = 4f };
        var config = new DadgConfig { SiegeConfig = new SiegeConfig { AntiBlobConfig = antiBlob } };

        var settings = new SiegeFeatureToggleConfig(new FixedConfiguration(config)).AntiBlobSettings;

        Assert.Equal(3f, settings.LadderTopRadius);
        Assert.Equal(4f, settings.SquareMetresPerMan);
    }
}

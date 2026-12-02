using DellarteDellaGuerra.Infrastructure.Configuration.Models;
using DellarteDellaGuerra.Infrastructure.Configuration.Providers;
using DellarteDellaGuerra.Infrastructure.PrivateWars;

namespace DellarteDellaGuerra.Infrastructure.Tests.PrivateWars;

public class PrivateWarsFeatureToggleConfigTests
{
    [Fact]
    public void PrivateWarsAreOffWhenTheConfigurationIsMissing()
    {
        var toggle = new PrivateWarsFeatureToggleConfig(new FixedConfiguration(null));

        Assert.False(toggle.IsPrivateWarsEnabled);
    }

    [Fact]
    public void PrivateWarsAreOffWhenTheConfigurationDoesNotMentionThem()
    {
        var toggle = new PrivateWarsFeatureToggleConfig(new FixedConfiguration(new DadgConfig()));

        Assert.False(toggle.IsPrivateWarsEnabled);
    }

    [Fact]
    public void PrivateWarsAreOnWhenTheConfigurationTurnsThemOn()
    {
        var config = new DadgConfig { PrivateWarConfig = new PrivateWarConfig { EnablePrivateWars = true } };

        var toggle = new PrivateWarsFeatureToggleConfig(new FixedConfiguration(config));

        Assert.True(toggle.IsPrivateWarsEnabled);
    }

    private sealed class FixedConfiguration : IConfigurationProvider<DadgConfig>
    {
        public FixedConfiguration(DadgConfig? config)
        {
            Config = config;
        }

        public DadgConfig? Config { get; }
    }
}

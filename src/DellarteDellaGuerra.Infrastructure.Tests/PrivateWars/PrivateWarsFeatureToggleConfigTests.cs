using DellarteDellaGuerra.Infrastructure.Configuration.Models;
using DellarteDellaGuerra.Infrastructure.PrivateWars;
using DellarteDellaGuerra.Infrastructure.Tests.Configuration;

namespace DellarteDellaGuerra.Infrastructure.Tests.PrivateWars;

public class PrivateWarsFeatureToggleConfigTests
{
    [Fact]
    public void PrivateWarsAreOnWhenTheConfigurationIsMissing()
    {
        var toggle = new PrivateWarsFeatureToggleConfig(new FixedConfiguration(null));

        Assert.True(toggle.IsPrivateWarsEnabled);
    }

    [Fact]
    public void PrivateWarsAreOnWhenTheConfigurationDoesNotMentionThem()
    {
        var toggle = new PrivateWarsFeatureToggleConfig(new FixedConfiguration(new DadgConfig()));

        Assert.True(toggle.IsPrivateWarsEnabled);
    }

    [Fact]
    public void PrivateWarsAreOffWhenTheConfigurationTurnsThemOff()
    {
        var config = new DadgConfig { PrivateWarConfig = new PrivateWarConfig { EnablePrivateWars = false } };

        var toggle = new PrivateWarsFeatureToggleConfig(new FixedConfiguration(config));

        Assert.False(toggle.IsPrivateWarsEnabled);
    }
}

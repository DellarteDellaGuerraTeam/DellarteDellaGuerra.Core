using DellarteDellaGuerra.Infrastructure.Configuration.Models;
using DellarteDellaGuerra.Infrastructure.Tests.Configuration;
using DellarteDellaGuerra.Infrastructure.Titles;

namespace DellarteDellaGuerra.Infrastructure.Tests.Titles;

public class ClaimWarDeclarationToggleConfigTests
{
    [Fact]
    public void DeclarationsAreOffWhenTheConfigurationIsMissing()
    {
        var toggle = new ClaimWarDeclarationToggleConfig(new FixedConfiguration(null));

        Assert.False(toggle.IsClaimWarDeclarationEnabled);
    }

    [Fact]
    public void DeclarationsAreOffWhenTheConfigurationDoesNotMentionThem()
    {
        var toggle = new ClaimWarDeclarationToggleConfig(new FixedConfiguration(new DadgConfig()));

        Assert.False(toggle.IsClaimWarDeclarationEnabled);
    }

    [Fact]
    public void DeclarationsAreOnWhenTheConfigurationTurnsThemOn()
    {
        var config = new DadgConfig { PrivateWarConfig = new PrivateWarConfig { EnableClaimWarDeclarations = true } };

        var toggle = new ClaimWarDeclarationToggleConfig(new FixedConfiguration(config));

        Assert.True(toggle.IsClaimWarDeclarationEnabled);
    }
}

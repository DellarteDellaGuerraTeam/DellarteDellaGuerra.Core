using DellarteDellaGuerra.Domain.Titles.Port;
using DellarteDellaGuerra.Infrastructure.Configuration.Models;
using DellarteDellaGuerra.Infrastructure.Configuration.Providers;

namespace DellarteDellaGuerra.Infrastructure.Titles
{
    /// <summary>
    /// Reads whether claim pressure may declare new private wars. Read on every daily tick, so a change
    /// to the configuration takes effect the next day.
    /// </summary>
    public class ClaimWarDeclarationToggleConfig : IClaimWarDeclarationToggle
    {
        private const bool DefaultEnabled = false;
        private readonly IConfigurationProvider<DadgConfig> _configurationProvider;

        public ClaimWarDeclarationToggleConfig(IConfigurationProvider<DadgConfig> configurationProvider)
        {
            _configurationProvider = configurationProvider;
        }

        public bool IsClaimWarDeclarationEnabled =>
            _configurationProvider.Config?.PrivateWarConfig?.EnableClaimWarDeclarations ?? DefaultEnabled;
    }
}

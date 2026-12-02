using DellarteDellaGuerra.Domain.PrivateWars.Port;
using DellarteDellaGuerra.Infrastructure.Configuration.Models;
using DellarteDellaGuerra.Infrastructure.Configuration.Providers;

namespace DellarteDellaGuerra.Infrastructure.PrivateWars
{
    /// <summary>
    /// Reads whether private wars are turned on. The value is read once, on construction, because the
    /// private-war module wires itself only when the game loads its modules: a change to the
    /// configuration takes effect on the next launch, and every reader in this one agrees.
    /// </summary>
    public class PrivateWarsFeatureToggleConfig : IPrivateWarsFeatureToggle
    {
        private const bool DefaultEnabled = false;

        public PrivateWarsFeatureToggleConfig(IConfigurationProvider<DadgConfig> configProvider)
        {
            IsPrivateWarsEnabled = configProvider.Config?.PrivateWarConfig?.EnablePrivateWars ?? DefaultEnabled;
        }

        public bool IsPrivateWarsEnabled { get; }
    }
}

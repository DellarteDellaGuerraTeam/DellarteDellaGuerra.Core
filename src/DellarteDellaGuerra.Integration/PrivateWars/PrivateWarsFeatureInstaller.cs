using Bannerlord.PrivateWars.Api;
using Bannerlord.PrivateWars.Domain.Port;
using DellarteDellaGuerra.Domain.Common.Logging.Port;
using DellarteDellaGuerra.Domain.PrivateWars.Port;
using DellarteDellaGuerra.Infrastructure.Configuration.Models;
using DellarteDellaGuerra.Infrastructure.Configuration.Providers;

namespace DellarteDellaGuerra.Integration.PrivateWars
{
    /// <summary>
    /// Supplies the private-war mechanism with the allegiances it resolves its sides by and the
    /// configured nameplate tints, or leaves it out when private wars are turned off in the
    /// configuration.
    ///
    /// The Bannerlord.PrivateWars module wires its own behaviours, models and patches, and skips all of
    /// them when the same toggle is off. Its API then reports no wars, so claim pressure never
    /// declares one.
    /// </summary>
    public class PrivateWarsFeatureInstaller
    {
        private readonly IPrivateWarsApi _privateWarsApi;
        private readonly IConfigurationProvider<DadgConfig> _configurationProvider;
        private readonly ILogger _logger;

        public PrivateWarsFeatureInstaller(IPrivateWarsFeatureToggle featureToggle, IPrivateWarsApi privateWarsApi,
            IConfigurationProvider<DadgConfig> configurationProvider, ILoggerFactory loggerFactory)
        {
            _privateWarsApi = privateWarsApi;
            _configurationProvider = configurationProvider;
            _logger = loggerFactory.CreateLogger<PrivateWarsFeatureInstaller>();
            IsEnabled = featureToggle.IsPrivateWarsEnabled;
        }

        public bool IsEnabled { get; }

        /// <summary>
        /// The allegiances are DADG's feudal hierarchy with the affinities laid over it. The caller
        /// builds them, since the affinities read the hierarchy whether or not private wars are on.
        /// </summary>
        public void InstallCampaign(IVersionedSuzerainProvider allegiances)
        {
            if (!IsEnabled)
            {
                _logger.Info("Private wars are disabled in the configuration. No private war will be declared.");
                return;
            }

            _privateWarsApi.SetSuzerainProvider(allegiances);

            var privateWarConfig = _configurationProvider.Config?.PrivateWarConfig;
            _privateWarsApi.SetNameplateColors(
                privateWarConfig?.PrivateWarEnemyNameplateColorArgb,
                privateWarConfig?.PrivateWarAllyNameplateColorArgb);
        }
    }
}

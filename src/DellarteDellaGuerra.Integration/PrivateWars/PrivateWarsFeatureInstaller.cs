using Bannerlord.PrivateWars.Api;
using DellarteDellaGuerra.Domain.Common.Logging.Port;
using DellarteDellaGuerra.Domain.PrivateWars.Port;
using DellarteDellaGuerra.Domain.Titles;
using DellarteDellaGuerra.Infrastructure.Configuration.Models;
using DellarteDellaGuerra.Infrastructure.Configuration.Providers;
using DellarteDellaGuerra.Infrastructure.Titles;
using TaleWorlds.CampaignSystem;

namespace DellarteDellaGuerra.Integration.PrivateWars
{
    /// <summary>
    /// Supplies the private-war mechanism with DADG's feudal hierarchy and configured nameplate tints,
    /// or leaves it out when private wars are turned off in the configuration.
    ///
    /// The Bannerlord.PrivateWars module wires its own behaviours, models and patches, and skips all of
    /// them when the same toggle is off. Its API then reports no wars, so claim pressure never
    /// declares one.
    /// </summary>
    public class PrivateWarsFeatureInstaller
    {
        private readonly IPrivateWarsApi _privateWarsApi;
        private readonly SuzeraintyPolicy _suzeraintyPolicy;
        private readonly InMemoryTitleRegistry _inMemoryTitleRegistry;
        private readonly XmlFeudalStructure _xmlFeudalStructure;
        private readonly IConfigurationProvider<DadgConfig> _configurationProvider;
        private readonly ILogger _logger;

        public PrivateWarsFeatureInstaller(IPrivateWarsFeatureToggle featureToggle, IPrivateWarsApi privateWarsApi,
            SuzeraintyPolicy suzeraintyPolicy, InMemoryTitleRegistry inMemoryTitleRegistry,
            XmlFeudalStructure xmlFeudalStructure, IConfigurationProvider<DadgConfig> configurationProvider,
            ILoggerFactory loggerFactory)
        {
            _privateWarsApi = privateWarsApi;
            _suzeraintyPolicy = suzeraintyPolicy;
            _inMemoryTitleRegistry = inMemoryTitleRegistry;
            _xmlFeudalStructure = xmlFeudalStructure;
            _configurationProvider = configurationProvider;
            _logger = loggerFactory.CreateLogger<PrivateWarsFeatureInstaller>();
            IsEnabled = featureToggle.IsPrivateWarsEnabled;
        }

        public bool IsEnabled { get; }

        public void InstallCampaign(CampaignGameStarter starter)
        {
            if (!IsEnabled)
            {
                _logger.Info("Private wars are disabled in the configuration. No private war will be declared.");
                return;
            }

            var feudalHierarchy = new FeudalHierarchyAdapter(
                _suzeraintyPolicy, _inMemoryTitleRegistry, _xmlFeudalStructure);
            starter.AddBehavior(feudalHierarchy);
            _privateWarsApi.SetSuzerainProvider(feudalHierarchy);
            _privateWarsApi.SetTitleNameProvider(new TitleNameAdapter(_inMemoryTitleRegistry, _xmlFeudalStructure));

            var privateWarConfig = _configurationProvider.Config?.PrivateWarConfig;
            _privateWarsApi.SetNameplateColors(
                privateWarConfig?.PrivateWarEnemyNameplateColorArgb,
                privateWarConfig?.PrivateWarAllyNameplateColorArgb);
        }
    }
}

using DellarteDellaGuerra.Domain.SiegeTactics;
using DellarteDellaGuerra.Domain.SiegeTactics.Port;
using DellarteDellaGuerra.Infrastructure.Configuration.Models;
using DellarteDellaGuerra.Infrastructure.Configuration.Providers;

namespace DellarteDellaGuerra.Infrastructure.SiegeTactics
{
    /// <summary>
    /// Reads the siege AI's switches and the wall caps' numbers from the configuration. The switches
    /// are read when each battle starts, the numbers once, the first time a siege asks for them.
    /// </summary>
    public class SiegeFeatureToggleConfig : ISiegeFeatureToggle, IWallCapConfiguration
    {
        private readonly IConfigurationProvider<DadgConfig> _configProvider;

        public SiegeFeatureToggleConfig(IConfigurationProvider<DadgConfig> configProvider)
        {
            _configProvider = configProvider;
        }

        public bool IsSiegeAiEnabled => Siege.EnableSiegeAi;

        public bool AreWallCapsEnabled => Siege.EnableWallCaps;

        public bool IsSiegeDiagnosticsEnabled => Siege.EnableSiegeDiagnostics;

        public WallCapLimits WallCapLimits
        {
            get
            {
                var config = Siege.WallCapConfig ?? new WallCapConfig();

                return new WallCapLimits(config.SquareMetresPerMan, config.DefenderSquareMetresPerMan, config.LadderTopRadius);
            }
        }

        private SiegeConfig Siege => _configProvider.Config?.SiegeConfig ?? new SiegeConfig();
    }
}

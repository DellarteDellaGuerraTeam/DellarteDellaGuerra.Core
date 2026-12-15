using DellarteDellaGuerra.Domain.SiegeTactics;
using DellarteDellaGuerra.Domain.SiegeTactics.Port;
using DellarteDellaGuerra.Infrastructure.Configuration.Models;
using DellarteDellaGuerra.Infrastructure.Configuration.Providers;

namespace DellarteDellaGuerra.Infrastructure.SiegeTactics
{
    /// <summary>
    /// Reads the siege AI's switches and the anti-blob numbers from the configuration. The switches
    /// are read when each battle starts, the numbers once, the first time a siege asks for them.
    /// </summary>
    public class SiegeFeatureToggleConfig : ISiegeFeatureToggle, IAntiBlobConfiguration
    {
        private readonly IConfigurationProvider<DadgConfig> _configProvider;

        public SiegeFeatureToggleConfig(IConfigurationProvider<DadgConfig> configProvider)
        {
            _configProvider = configProvider;
        }

        public bool IsSiegeAiEnabled => Siege.EnableSiegeAi;

        public bool IsAntiBlobEnabled => Siege.EnableAntiBlob;

        public bool IsSiegeDiagnosticsEnabled => Siege.EnableSiegeDiagnostics;

        public AntiBlobSettings AntiBlobSettings
        {
            get
            {
                var config = Siege.AntiBlobConfig ?? new AntiBlobConfig();

                return new AntiBlobSettings(config.SquareMetresPerMan, config.LadderTopRadius);
            }
        }

        private SiegeConfig Siege => _configProvider.Config?.SiegeConfig ?? new SiegeConfig();
    }
}

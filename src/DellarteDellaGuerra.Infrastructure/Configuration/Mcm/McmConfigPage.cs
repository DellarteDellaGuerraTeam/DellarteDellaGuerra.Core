using System.ComponentModel;
using DellarteDellaGuerra.Domain.Common.Logging.Port;
using DellarteDellaGuerra.Infrastructure.Configuration.Models;
using DellarteDellaGuerra.Infrastructure.Configuration.Providers;
using MCM.Abstractions.Base;
using MCM.Abstractions.Base.Global;
using MCM.Abstractions.FluentBuilder;
using MCM.Common;

namespace DellarteDellaGuerra.Infrastructure.Configuration.Mcm
{
    /// <summary>
    /// Shows dadg.config.xml as a Mod Configuration Menu page. The page keeps no settings of its own:
    /// every option reads and sets the loaded configuration, and saving the page writes the changed
    /// values back to the file. Only create this when the MCM module is active: its methods use MCM's
    /// types, which do not exist without it.
    /// </summary>
    public sealed class McmConfigPage
    {
        private const string SettingsId = "DellarteDellaGuerra";
        private const string DisplayName = "Dell'Arte Della Guerra";
        private readonly IConfigurationProvider<DadgConfig> _configurationProvider;
        private readonly DadgConfigFileWriter _dadgConfigFileWriter;
        private readonly ILogger _logger;
        private FluentGlobalSettings? _settings;

        public McmConfigPage(IConfigurationProvider<DadgConfig> configurationProvider,
            DadgConfigFileWriter dadgConfigFileWriter, ILoggerFactory loggerFactory)
        {
            _configurationProvider = configurationProvider;
            _dadgConfigFileWriter = dadgConfigFileWriter;
            _logger = loggerFactory.CreateLogger<McmConfigPage>();
        }

        private DadgConfig Config => _configurationProvider.Config ?? new DadgConfig();

        public void Register()
        {
            if (_settings is not null)
            {
                return;
            }

            if (_configurationProvider.Config is null)
            {
                _logger.Warn("No dadg.config.xml was loaded, so there is no MCM page to show");
                return;
            }

            ISettingsBuilder? builder = BaseSettingsBuilder.Create(SettingsId, DisplayName);

            if (builder is null)
            {
                _logger.Warn("MCM could not create a settings builder; the DADG page is not shown");
                return;
            }

            _settings = builder
                .SetFormat("none")
                .WithoutDefaultPreset()
                .SetOnPropertyChanged(OnPropertyChanged)
                .CreateGroup("General", AddGeneral)
                .CreateGroup("Combat", AddCombat)
                .CreateGroup("Jousting", AddJousting)
                .CreateGroup("Private wars", AddPrivateWars)
                .CreateGroup("Siege", AddSiege)
                .CreateGroup("Siege/Wall caps", AddWallCaps)
                .BuildAsGlobal();
            _settings.Register();
        }

        private void OnPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == BaseSettings.SaveTriggered)
            {
                _dadgConfigFileWriter.Save(Config);
            }
        }

        private void AddGeneral(ISettingsPropertyGroupBuilder group) => group
            .SetGroupOrder(0)
            .AddBool("EnableShaderCompilationNotifications", "Shader compilation notifications",
                new ProxyRef<bool>(() => Config.EnableShaderCompilationNotifications,
                    value => Config.EnableShaderCompilationNotifications = value),
                property => property.SetHintText("Show how many shaders are left to compile.").SetRequireRestart(false))
            .AddBool("ClearShaderCache", "Clear shader caches on next start",
                new ProxyRef<bool>(() => Config.ClearShaderCache,
                    value => Config.ClearShaderCache = value),
                property => property.SetHintText("Delete the game's compiled shaders at the next start, then turn off. "
                    + "Fixes a red map or smeared models left by an older version.").SetRequireRestart(true))
            .AddBool("EnableFemaleFighters", "Female fighters",
                new ProxyRef<bool>(() => Config.EnableFemaleFighters, value => Config.EnableFemaleFighters = value),
                property => property.SetHintText("Women can lead parties and fight.").SetRequireRestart(false));

        private void AddCombat(ISettingsPropertyGroupBuilder group) => group
            .SetGroupOrder(1)
            .AddBool("EnableCombatOverhaul", "Combat overhaul",
                new ProxyRef<bool>(() => Config.CombatConfig.EnableCombatOverhaul,
                    value => Config.CombatConfig.EnableCombatOverhaul = value),
                property => property.SetHintText("DADG's damage rules and item tiers.").SetRequireRestart(true));

        private void AddJousting(ISettingsPropertyGroupBuilder group) => group
            .SetGroupOrder(2)
            .AddBool("EnableJousting", "Jousting",
                new ProxyRef<bool>(() => Config.JoustingConfig.EnableJousting,
                    value => Config.JoustingConfig.EnableJousting = value),
                property => property.SetHintText("Towns can hold jousting tournaments.").SetRequireRestart(true))
            .AddInteger("MinimumRidingSkill", "Minimum riding skill", 0, 330,
                new ProxyRef<int>(() => Config.JoustingConfig.MinimumRidingSkill,
                    value => Config.JoustingConfig.MinimumRidingSkill = value),
                property => property.SetHintText("Riding needed to enter a joust.").SetRequireRestart(false))
            .AddInteger("MinimumPolearmSkill", "Minimum polearm skill", 0, 330,
                new ProxyRef<int>(() => Config.JoustingConfig.MinimumPolearmSkill,
                    value => Config.JoustingConfig.MinimumPolearmSkill = value),
                property => property.SetHintText("Polearm needed to enter a joust.").SetRequireRestart(false));

        private void AddPrivateWars(ISettingsPropertyGroupBuilder group) => group
            .SetGroupOrder(3)
            .AddBool("EnablePrivateWars", "Private wars",
                new ProxyRef<bool>(() => Config.PrivateWarConfig.EnablePrivateWars,
                    value => Config.PrivateWarConfig.EnablePrivateWars = value),
                property => property.SetHintText("Off, a save's ongoing private wars are dropped.").SetRequireRestart(true))
            .AddBool("EnableClaimWarDeclarations", "Claims declare private wars",
                new ProxyRef<bool>(() => Config.PrivateWarConfig.EnableClaimWarDeclarations,
                    value => Config.PrivateWarConfig.EnableClaimWarDeclarations = value),
                property => property.SetHintText("Claim pressure can start new private wars. Takes effect the next day.")
                    .SetRequireRestart(false))
            .AddText("PrivateWarEnemyNameplateColorArgb", "Enemy nameplate colour",
                new ProxyRef<string>(() => Config.PrivateWarConfig.PrivateWarEnemyNameplateColorArgb ?? string.Empty,
                    value => Config.PrivateWarConfig.PrivateWarEnemyNameplateColorArgb = value.Trim()),
                property => property.SetHintText("ARGB hex, e.g. FFFF8C00. Empty uses the default orange.")
                    .SetRequireRestart(true))
            .AddText("PrivateWarAllyNameplateColorArgb", "Ally nameplate colour",
                new ProxyRef<string>(() => Config.PrivateWarConfig.PrivateWarAllyNameplateColorArgb ?? string.Empty,
                    value => Config.PrivateWarConfig.PrivateWarAllyNameplateColorArgb = value.Trim()),
                property => property.SetHintText("ARGB hex, e.g. FF8A2BE2. Empty uses the default blue-violet.")
                    .SetRequireRestart(true));

        private void AddSiege(ISettingsPropertyGroupBuilder group) => group
            .SetGroupOrder(4)
            .AddBool("EnableSiegeAi", "New siege AI",
                new ProxyRef<bool>(() => Config.SiegeConfig.EnableSiegeAi, value => Config.SiegeConfig.EnableSiegeAi = value),
                property => property.SetHintText("DADG's siege assault AI. Off keeps vanilla's.").SetRequireRestart(false))
            .AddBool("EnableWallCaps", "Wall caps",
                new ProxyRef<bool>(() => Config.SiegeConfig.EnableWallCaps, value => Config.SiegeConfig.EnableWallCaps = value),
                property => property.SetHintText("Limit how many defenders crowd each ladder's wall. Needs the new siege AI.")
                    .SetRequireRestart(false))
            .AddBool("EnableSiegeDiagnostics", "Siege diagnostics log",
                new ProxyRef<bool>(() => Config.SiegeConfig.EnableSiegeDiagnostics,
                    value => Config.SiegeConfig.EnableSiegeDiagnostics = value),
                property => property.SetHintText("Log siege AI decisions, several lines a second. For playtests.")
                    .SetRequireRestart(false));

        private void AddWallCaps(ISettingsPropertyGroupBuilder group) => group
            .AddFloatingInteger("SquareMetresPerMan", "Wall space per man (m²)", 1f, 10f,
                new ProxyRef<float>(() => Config.SiegeConfig.WallCapConfig.SquareMetresPerMan,
                    value => Config.SiegeConfig.WallCapConfig.SquareMetresPerMan = value),
                property => property.SetHintText("Each attacker on a ladder's wall needs this much space.")
                    .SetRequireRestart(true).AddValueFormat("0.0"))
            .AddFloatingInteger("DefenderSquareMetresPerMan", "Defender wall space per man (m²)", 0.5f, 10f,
                new ProxyRef<float>(() => Config.SiegeConfig.WallCapConfig.DefenderSquareMetresPerMan,
                    value => Config.SiegeConfig.WallCapConfig.DefenderSquareMetresPerMan = value),
                property => property.SetHintText("Each defending footman on a ladder's wall needs this much space.")
                    .SetRequireRestart(true).AddValueFormat("0.0"))
            .AddFloatingInteger("LadderTopRadius", "Ladder top radius (m)", 2f, 15f,
                new ProxyRef<float>(() => Config.SiegeConfig.WallCapConfig.LadderTopRadius,
                    value => Config.SiegeConfig.WallCapConfig.LadderTopRadius = value),
                property => property.SetHintText("How far from a ladder's top the wall cap counts defenders.")
                    .SetRequireRestart(true).AddValueFormat("0.0"));
    }
}

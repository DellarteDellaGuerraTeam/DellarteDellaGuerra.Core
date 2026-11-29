using System;
using System.Linq;
using Bannerlord.ExpandedTemplate.API;
using DellarteDellaGuerra.DisableNativeBehaviour.MissionBehaviours;
using DellarteDellaGuerra.DisplayCompilingShaders;
using DellarteDellaGuerra.Dialogue.Api.Campaign;
using DellarteDellaGuerra.MainMenu;
using DellarteDellaGuerra.Domain.Common.Logging.Port;
using DellarteDellaGuerra.Domain.DisplayCompilingShaders;
using DellarteDellaGuerra.Firearm;
using DellarteDellaGuerra.Heraldry;
using DellarteDellaGuerra.Integration.Visor.Mission;
using DellarteDellaGuerra.Infrastructure.Configuration.Providers;
using DellarteDellaGuerra.Infrastructure.Campaign;
using DellarteDellaGuerra.Infrastructure.Events;
using DellarteDellaGuerra.Infrastructure.SiegeEngines;
using DellarteDellaGuerra.Infrastructure.Scene;
using DellarteDellaGuerra.Integration.CampaignTime;
using DellarteDellaGuerra.Integration.DI;
using DellarteDellaGuerra.Integration.Hideouts;
using DellarteDellaGuerra.Integration.Music.Patches;
using DellarteDellaGuerra.Integration.Naval;
using DellarteDellaGuerra.Integration.Affinities;
using DellarteDellaGuerra.Integration.PrivateWars;
using HarmonyLib;
using DellarteDellaGuerra.Integration.ExpandedTemplateApi.Logging;
using DellarteDellaGuerra.Integration.Music.Patches;
using HarmonyLib;
using DellarteDellaGuerra.Integration.ExpandedTemplateApi.Logging;
using DellarteDellaGuerra.Integration.Initialisation;
using DellarteDellaGuerra.Integration.SiegeEngines;
using DellarteDellaGuerra.Integration.SiegeEngines.Campaign;
using DellarteDellaGuerra.Integration.SiegeEngines.Mission;
using Bannerlord.PrivateWars.Api;
using DellarteDellaGuerra.Domain.Titles.Port;
using DellarteDellaGuerra.Domain.Titles;
using DellarteDellaGuerra.Domain.Tournament.Jousting.Port;
using DellarteDellaGuerra.Infrastructure.Titles;
using DellarteDellaGuerra.Integration.Titles;
using DellarteDellaGuerra.Integration.Titles.UI;
using DellarteDellaGuerra.PoliticalMap.Api.Campaign;
using DellarteDellaGuerra.Titles.Api;
using DellarteDellaGuerra.Titles.Api.Campaign;
using DellarteDellaGuerra.Integration.SiegeTactics.Mission;
using DellarteDellaGuerra.Integration.Tournament.Jousting;
using DellarteDellaGuerra.Integration.Weather;
using DellarteDellaGuerra.Tournament.Api;
using DellarteDellaGuerra.Utils;
using Harmony.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;
using NLog;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;
using ILogger = DellarteDellaGuerra.Domain.Common.Logging.Port.ILogger;
using TournamentSettlementAccessModel = DellarteDellaGuerra.Tournament.Api.DadgSettlementAccessModel;
using DellarteDellaGuerra.Integration.Combat;

namespace DellarteDellaGuerra.Integration
{
    public class SubModule : MBSubModuleBase
    {
        private readonly ILogger _logger;
        private IServiceProvider _serviceProvider;

        public SubModule()
        {
            // Applied before DI is built: this patch must intercept PsaiCore.LoadSoundtrackFromProjectFile
            // which fires during game startup before OnSubModuleLoad. Applying it here ensures it is
            // in place regardless of when the DI container is constructed.
            var earlyHarmony = new HarmonyLib.Harmony("com.dadg.early");
            var musicPatch = new MBMusicManagerInitializePatch();
            earlyHarmony.Patch(musicPatch.TargetMethod, prefix: new HarmonyMethod(musicPatch.PatchMethod));


            var loggerFactory = new LoggingContainer().Build().GetRequiredService<ILoggerFactory>();
            _logger = loggerFactory.CreateLogger<SubModule>();

            new BannerlordExpandedTemplateApi()
                .UseLoggerFactory(new ExpandedTemplateLoggerFactory(loggerFactory))
                .Bind();
        }

        protected override void OnBeforeInitialModuleScreenSetAsRoot()
        {
            // Deferred until here so that the brush factory and the sprite categories are loaded.
            _serviceProvider.GetRequiredService<JoustingFeatureInstaller>().RegisterNameplateBrush();
            PoliticalMap.UI.PoliticalMapToolbar.RegisterIcon(_logger);
            ShipThumbnailBrushes.Register();
            if (CampaignNavigationSelector.IsActive) WaterPartyShips.ApplyPatches();
            InfoPrinter.Display("DADG loaded");
            var currentModule = TaleWorlds.MountAndBlade.Module.CurrentModule;
            _serviceProvider.GetRequiredService<DadgCampaignStartButtonAdder>().AddDadgCampaignStartButton(currentModule);
            _serviceProvider.GetRequiredService<VanillaCampaignButtonsRemover>().RemoveVanillaCampaignOptions(currentModule);
        }

        protected override void OnSubModuleLoad()
        {
            NavalXmlSelector.Apply();
            _serviceProvider = new DadgServiceContainer().Build();
            _serviceProvider.GetRequiredService<IEventPublisher<SubModuleLoadEvent>>()
                .Publish(new SubModuleLoadEvent());

            _serviceProvider.GetRequiredService<DadgScriptComponentRegistrar>()
                .RegisterLoadedDadgTypes();

            _serviceProvider.GetRequiredService<IHarmonyPatcher>().ApplyPatches();

            _serviceProvider.GetRequiredService<DadgUIExtenderRegistrar>().RegisterAndEnable();
            LandingNameplates.DisableIconsWithNavalDLC(_serviceProvider.GetRequiredService<DadgUIExtenderRegistrar>());
            UI.Loading.DadgLoadingArtworkPatch.Apply();
            _serviceProvider.GetRequiredService<JoustingFeatureInstaller>().InstallOnSubModuleLoad();
        }

        protected override void OnSubModuleUnloaded()
        {
            LogManager.Shutdown();
            _serviceProvider.GetRequiredService<DadgConfigWatcher>().Destroy();
        }

        protected override void InitializeGameStarter(Game game, IGameStarter starterObject)
        {
            _serviceProvider.GetRequiredService<CombatFeatureInstaller>().InstallModels(starterObject);

            if (game.GameType is not Campaign || starterObject is not CampaignGameStarter campaignGameStarter) return;

            campaignGameStarter.AddBehavior(new AddedHideoutVisibilityCampaignBehavior());
            campaignGameStarter.AddBehavior(new DadgWandererDialogueBehavior());
            campaignGameStarter.AddBehavior(new NavmeshDiagnosticsCampaignBehavior(
                _serviceProvider.GetRequiredService<ILoggerFactory>()));

            campaignGameStarter.AddModel(ActivatorUtilities.CreateInstance<FemaleNonCombatantHeroCreationModel>(
                _serviceProvider,
                campaignGameStarter.Models.OfType<HeroCreationModel>().Last()));
            campaignGameStarter.AddModel(_serviceProvider.GetRequiredService<DadgCampaignTimeModel>());
            // Supply the private-war mechanism with DADG's feudal hierarchy and configured nameplate
            // tints. The Bannerlord.PrivateWars module has self-wired its own behaviours, models, and
            // patches by this point; DADG only feeds it the two consumer-provided collaborators.
            var privateWarsApi = _serviceProvider.GetRequiredService<IPrivateWarsApi>();
            var feudalHierarchy = new FeudalHierarchyAdapter(
                _serviceProvider.GetRequiredService<SuzeraintyPolicy>(),
                _serviceProvider.GetRequiredService<InMemoryTitleRegistry>(),
                _serviceProvider.GetRequiredService<XmlFeudalStructure>());
            campaignGameStarter.AddBehavior(feudalHierarchy);
            // Retained houses follow their lord into his private wars, so the affinities are laid
            // over the feudal hierarchy before the private wars read it.
            privateWarsApi.SetSuzerainProvider(
                _serviceProvider.GetRequiredService<AffinitiesFeatureInstaller>().InstallCampaign(feudalHierarchy));
            var privateWarConfig = _serviceProvider.GetRequiredService<DadgConfigWatcher>().Config?.PrivateWarConfig;
            privateWarsApi.SetNameplateColors(
                privateWarConfig?.PrivateWarEnemyNameplateColorArgb,
                privateWarConfig?.PrivateWarAllyNameplateColorArgb);

            campaignGameStarter.AddModel(new DadgMapWeatherModel(
                campaignGameStarter.Models.OfType<MapWeatherModel>().Last()));
            campaignGameStarter.AddModel(_serviceProvider.GetRequiredService<DadgTournamentModel>());
            var joustRequirementsProvider = _serviceProvider.GetRequiredService<IJoustRequirementsProvider>();
            SettlementAccessModel settlementAccessModel = new TournamentSettlementAccessModel(
                campaignGameStarter.Models.OfType<SettlementAccessModel>().Last(),
                joustRequirementsProvider);
            campaignGameStarter.AddModel(settlementAccessModel);
            _serviceProvider.GetRequiredService<JoustingFeatureInstaller>().InstallCampaign(campaignGameStarter);

            var loggerFactory = _serviceProvider.GetRequiredService<ILoggerFactory>();
            campaignGameStarter.AddModel(new DadgSiegeStrategyActionModel(
                _serviceProvider.GetService<ICannonRepository>(),
                loggerFactory, MBObjectManager.Instance,
                campaignGameStarter.Models.OfType<DefaultSiegeStrategyActionModel>().Last()));
            campaignGameStarter.AddModel(ActivatorUtilities.CreateInstance<DadgSiegeEventModel>(
                _serviceProvider,
                campaignGameStarter.Models.OfType<SiegeEventModel>().Last()));

            // Feudal title campaign behaviour
            campaignGameStarter.AddBehavior(_serviceProvider.GetRequiredService<FeudalTitleCampaignBehavior>());
            campaignGameStarter.AddBehavior(_serviceProvider.GetRequiredService<ClaimPressureCampaignBehavior>());

            // Political map: the refresh behaviour marks the territories campaign events repaint, the
            // grid behaviour builds the settlement grid, and the overlay draws it and drains the marks
            campaignGameStarter.AddBehavior(_serviceProvider.GetRequiredService<PoliticalMapRefreshCampaignBehavior>());
            campaignGameStarter.AddBehavior(_serviceProvider.GetRequiredService<PoliticalMapGridCampaignBehavior>());
            campaignGameStarter.AddBehavior(_serviceProvider.GetRequiredService<PoliticalMapOverlayCampaignBehavior>());
            campaignGameStarter.AddBehavior(_serviceProvider.GetRequiredService<PoliticalMapLabelsCampaignBehavior>());

            // Initialise the static service locator used by the feudal campaign layer
            FeudalServices.Initialise(
                _serviceProvider.GetRequiredService<ITitleRepository>(),
                _serviceProvider.GetRequiredService<IClaimRepository>(),
                _serviceProvider.GetRequiredService<IFeudalStructure>(),
                _serviceProvider.GetRequiredService<IAssignTitleUseCase>(),
                _serviceProvider.GetRequiredService<SuzeraintyPolicy>(),
                _serviceProvider.GetRequiredService<IEvaluateClaimUseCase>());

            // Initialise the static service locator used by the feudal UI
            // (encyclopedia mixins and the hierarchy screen are created by the game's UI
            // machinery, not by the DI container)
            FeudalUiServices.Initialise(
                _serviceProvider.GetRequiredService<ITitleRepository>(),
                _serviceProvider.GetRequiredService<IFeudalStructure>(),
                _serviceProvider.GetRequiredService<SuzeraintyPolicy>(),
                _serviceProvider.GetRequiredService<IGetDirectVassalsUseCase>(),
                _serviceProvider.GetRequiredService<IBuildFeudalMapUseCase>(),
                _serviceProvider.GetRequiredService<IGenealogy>());

            CompilingShaderNotifier.Init(_serviceProvider.GetRequiredService<DisplayShaderNumber>());
            game.AddGameHandler<CompilingShaderNotifier>();
        }

        // The political map overlay is ticked here rather than on the campaign tick, which stops while paused.
        protected override void OnApplicationTick(float dt)
        {
            PoliticalMap.UI.MapBarPoliticalMapMixin.TickInput();
            Campaign.Current?.GetCampaignBehavior<PoliticalMapOverlayCampaignBehavior>()?.Tick(dt);
            Campaign.Current?.GetCampaignBehavior<PoliticalMapLabelsCampaignBehavior>()?.Tick(dt);
        }

        public override void OnGameInitializationFinished(Game game)
        {
            if (game.GameType is not Campaign) return;
            _serviceProvider.GetRequiredService<CampaignBehaviourDisabler>()
                .Disable(Campaign.Current.CampaignBehaviorManager);
            OrphanedFigureheads.Remove();
            _serviceProvider.GetRequiredService<DadgBattleSceneLoader>().Load();
        }

        public override void OnBeforeMissionBehaviorInitialize(Mission mission)
        {
            base.OnBeforeMissionBehaviorInitialize(mission);
            mission.AddMissionBehavior(_serviceProvider.GetRequiredService<FirearmReloadMissionLogic>());
            mission.AddMissionBehavior(_serviceProvider.GetRequiredService<FirearmSmokeMissionLogic>());
            mission.AddMissionBehavior(_serviceProvider.GetRequiredService<RemoveSiegeTowerSpawnersMissionLogic>());
            mission.AddMissionBehavior(_serviceProvider.GetRequiredService<SiegeAssaultDiagnosticsMissionLogic>());
        mission.AddMissionBehavior(_serviceProvider.GetRequiredService<CapacityWeightedAssaultMissionLogic>());
            mission.AddMissionBehavior(_serviceProvider.GetRequiredService<BannerSurcoatMissionLogic>());
            mission.AddMissionBehavior(_serviceProvider.GetRequiredService<TournamentRecapBannerMissionLogic>());
            mission.AddMissionBehavior(_serviceProvider.GetRequiredService<VisorToggleMissionLogic>());
            mission.AddMissionBehavior(_serviceProvider.GetRequiredService<ShipSwivelGunCrewMissionLogic>());
            mission.AddMissionBehavior(_serviceProvider.GetRequiredService<ShipRudderVisualMissionLogic>());
            mission.AddMissionBehavior(_serviceProvider.GetRequiredService<NavalRaidSailMissionLogic>());
            if (mission.MissionBehaviors.Any(b => b.GetType().FullName == "NavalDLC.Missions.MissionLogics.NavalShipsLogic"))
                mission.AddMissionBehavior(new FleetSailOrderMissionLogic());
            if (_serviceProvider.GetRequiredService<CombatFeatureInstaller>().IsEnabled)
                mission.AddMissionBehavior(_serviceProvider.GetRequiredService<CombatBalanceMissionLogic>());
        }

    }
}

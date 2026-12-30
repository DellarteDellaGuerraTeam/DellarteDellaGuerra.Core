using DellarteDellaGuerra.Domain.SiegeTactics.Port;
using System;
using DellarteDellaGuerra.Infrastructure.Navigation;
using System.Linq;
using Bannerlord.ExpandedTemplate.API;
using Bannerlord.ExpandedTemplate.API.HeroOutfits;
using DellarteDellaGuerra.Domain.SiegeOutfit;
using DellarteDellaGuerra.Integration.ExpandedTemplateApi.SiegeOutfit;
using DellarteDellaGuerra.Integration.SiegeOutfit;
using DellarteDellaGuerra.Integration.Tutorials;
using DellarteDellaGuerra.DisableNativeBehaviour.MissionBehaviours;
using DellarteDellaGuerra.DisplayCompilingShaders;
using DellarteDellaGuerra.Dialogue.Api.Campaign;
using DellarteDellaGuerra.Diplomacy;
using DellarteDellaGuerra.Domain.Diplomacy;
using DellarteDellaGuerra.MainMenu;
using DellarteDellaGuerra.Domain.Common.Logging.Port;
using DellarteDellaGuerra.Domain.DisplayCompilingShaders;
using DellarteDellaGuerra.Domain.ShaderCache;
using DellarteDellaGuerra.Firearm;
using DellarteDellaGuerra.Heraldry;
using DellarteDellaGuerra.Integration.Visor.Mission;
using DellarteDellaGuerra.Infrastructure.Configuration.Mcm;
using DellarteDellaGuerra.Infrastructure.Configuration.Providers;
using DellarteDellaGuerra.Infrastructure.Campaign;
using DellarteDellaGuerra.Infrastructure.Events;
using DellarteDellaGuerra.Domain.SiegeEngines;
using DellarteDellaGuerra.Infrastructure.SiegeEngines;
using DellarteDellaGuerra.Infrastructure.Scene;
using DellarteDellaGuerra.Integration.CampaignTime;
using DellarteDellaGuerra.Integration.DI;
using DellarteDellaGuerra.Hideouts;
using DellarteDellaGuerra.Integration.Hideouts;
using DellarteDellaGuerra.Integration.Music.Patches;
using DellarteDellaGuerra.Integration.Naval;
using DellarteDellaGuerra.Integration.PrivateWars;
using DellarteDellaGuerra.Integration.Recruitment;
using DellarteDellaGuerra.Domain.Recruitment;
using HarmonyLib;
using DellarteDellaGuerra.Integration.ExpandedTemplateApi.Logging;
using DellarteDellaGuerra.Integration.Music.Patches;
using HarmonyLib;
using DellarteDellaGuerra.Integration.ExpandedTemplateApi.Logging;
using DellarteDellaGuerra.Integration.Initialisation;
using DellarteDellaGuerra.Integration.SiegeEngines;
using DellarteDellaGuerra.Integration.SiegeEngines.Campaign;
using DellarteDellaGuerra.Integration.SiegeEngines.Mission;
using DellarteDellaGuerra.Domain.Titles.Port;
using DellarteDellaGuerra.Domain.Titles;
using DellarteDellaGuerra.Domain.Tournament.Jousting.Port;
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
using TaleWorlds.ModuleManager;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;
using ILogger = DellarteDellaGuerra.Domain.Common.Logging.Port.ILogger;
using TournamentSettlementAccessModel = DellarteDellaGuerra.Tournament.Api.DadgSettlementAccessModel;
using DellarteDellaGuerra.Integration.Combat;
using DellarteDellaGuerra.Integration.Cavalry.Mission;
using DellarteDellaGuerra.PrisonBreak.Missions;
using DellarteDellaGuerra.PrisonBreak.Noise;
using DellarteDellaGuerra.PrisonBreak.Prisoner;

namespace DellarteDellaGuerra.Integration
{
    public class SubModule : MBSubModuleBase
    {
        private const string McmModuleId = "Bannerlord.MBOptionScreen";
        private readonly ILogger _logger;
        private readonly HeroOutfitPreview _heroOutfitPreview;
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

            var expandedTemplateApi = new BannerlordExpandedTemplateApi()
                .UseLoggerFactory(new ExpandedTemplateLoggerFactory(loggerFactory));
            new SiegeOutfitRouteAdapter(new SiegeOutfitRoutes()).AddTo(expandedTemplateApi);
            _heroOutfitPreview = expandedTemplateApi.CreateHeroOutfitPreview();
            expandedTemplateApi.Bind();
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
            _serviceProvider.GetRequiredService<CampaignButtonsQualityGuard>().GuardCampaignButtons(currentModule);

            // MCM builds its settings provider in this same callback and loads before DADG. Without the
            // module, MCM's types do not exist, so the page is never created.
            if (ModuleHelper.IsModuleActive(McmModuleId))
            {
                _serviceProvider.GetRequiredService<McmConfigPage>().Register();
            }
        }

        protected override void OnSubModuleLoad()
        {
            NavalXmlSelector.Apply();
            _serviceProvider = new DadgServiceContainer(_heroOutfitPreview).Build();

            // First, before any scene loads and the engine reads its terrain caches.
            _serviceProvider.GetRequiredService<ClearShaderCachesOnFirstRun>().Run();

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

        // Bannerlord.PrivateWars adds its volunteer model in InitializeGameStarter, after this module's.
        // OnGameStart runs once every module has done so, so this wraps that model instead of being
        // replaced by it.
        protected override void OnGameStart(Game game, IGameStarter gameStarterObject)
        {
            if (game.GameType is not Campaign || gameStarterObject is not CampaignGameStarter campaignGameStarter)
            {
                return;
            }

            campaignGameStarter.AddModel(new DadgVolunteerModel(
                campaignGameStarter.Models.OfType<VolunteerModel>().Last(),
                new CastleVillageVolunteerPolicy()));

            // War Sails adds its distance model in its own InitializeGameStarter, so it is wrapped here.
            campaignGameStarter.AddModel(ActivatorUtilities.CreateInstance<LandMassMapDistanceModel>(
                _serviceProvider,
                campaignGameStarter.Models.OfType<MapDistanceModel>().Last()));
        }

        protected override void InitializeGameStarter(Game game, IGameStarter starterObject)
        {
            _serviceProvider.GetRequiredService<CombatFeatureInstaller>().InstallModels(starterObject);

            if (game.GameType is not Campaign || starterObject is not CampaignGameStarter campaignGameStarter) return;

            campaignGameStarter.AddBehavior(new AddedHideoutVisibilityCampaignBehavior());
            campaignGameStarter.AddBehavior(new HideoutSneakOptionsRemover());
            campaignGameStarter.AddBehavior(new DadgWandererDialogueBehavior());
            campaignGameStarter.AddBehavior(new PrisonBreakRescueDialogueBehavior());
            campaignGameStarter.AddBehavior(new PrisonBreakStoneHintBehavior());
            campaignGameStarter.AddBehavior(_serviceProvider.GetRequiredService<SiegeOutfitResetCampaignBehavior>());
            campaignGameStarter.AddBehavior(_serviceProvider.GetRequiredService<SiegeOutfitTutorialCampaignBehavior>());
            campaignGameStarter.AddBehavior(new NavmeshDiagnosticsCampaignBehavior(
                _serviceProvider.GetRequiredService<ILoggerFactory>()));

            campaignGameStarter.AddModel(ActivatorUtilities.CreateInstance<FemaleNonCombatantHeroCreationModel>(
                _serviceProvider,
                campaignGameStarter.Models.OfType<HeroCreationModel>().Last()));
            campaignGameStarter.AddModel(_serviceProvider.GetRequiredService<DadgCampaignTimeModel>());
            _serviceProvider.GetRequiredService<PrivateWarsFeatureInstaller>().InstallCampaign(campaignGameStarter);

            campaignGameStarter.AddModel(
                new DadgDiplomacyModel(_serviceProvider.GetRequiredService<ConstantWarPolicy>()));
            campaignGameStarter.AddBehavior(new ConstantWarCampaignBehavior());

            campaignGameStarter.AddModel(new DadgMapWeatherModel(
                campaignGameStarter.Models.OfType<MapWeatherModel>().Last()));
            campaignGameStarter.AddModel(new DadgHideoutModel(
                campaignGameStarter.Models.OfType<HideoutModel>().Last()));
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
            campaignGameStarter.AddModel(new DadgCombatSimulationModel(
                campaignGameStarter.Models.OfType<CombatSimulationModel>().Last(),
                _serviceProvider.GetRequiredService<ICannonRepository>(),
                new CannonSiegeEquipmentRule()));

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

            // SandBox installs its mission manager in this same callback and loads first.
            Campaign.Current.CampaignMissionManager = new PrisonBreakCampaignMissionManager(
                Campaign.Current.CampaignMissionManager,
                _serviceProvider.GetRequiredService<PrisonBreakMissionOpener>());

            _serviceProvider.GetRequiredService<CampaignTutorialSystem>().Start();
        }

        public override void OnGameEnd(Game game)
        {
            base.OnGameEnd(game);

            if (game.GameType is Campaign)
            {
                _serviceProvider.GetRequiredService<CampaignTutorialSystem>().Stop();
            }
        }

        // The siege diagnostics log several lines a second (the ladder-top trace ten times a second),
        // so they are off unless the configuration turns them on for a playtest.
        private void AddSiegeDiagnostics(Mission mission)
        {
            if (!_serviceProvider.GetRequiredService<ISiegeFeatureToggle>().IsSiegeDiagnosticsEnabled)
            {
                return;
            }

            mission.AddMissionBehavior(_serviceProvider.GetRequiredService<SiegeAssaultDiagnosticsMissionLogic>());
            mission.AddMissionBehavior(_serviceProvider.GetRequiredService<SiegeLadderDiagnosticsMissionLogic>());
            mission.AddMissionBehavior(_serviceProvider.GetRequiredService<FallenLadderDiagnosticsMissionLogic>());
            mission.AddMissionBehavior(_serviceProvider.GetRequiredService<GateLeverDiagnosticsMissionLogic>());
            mission.AddMissionBehavior(_serviceProvider.GetRequiredService<SiegeCrossingDiagnosticsMissionLogic>());
            mission.AddMissionBehavior(_serviceProvider.GetRequiredService<MeleeOutcomeDiagnosticsMissionLogic>());
            mission.AddMissionBehavior(_serviceProvider.GetRequiredService<LadderTopTraceMissionLogic>());
        }

        // DADG's siege AI, unless the configuration keeps vanilla's; the wall caps only with it.
        private void AddSiegeAi(Mission mission)
        {
            var siegeFeatureToggle = _serviceProvider.GetRequiredService<ISiegeFeatureToggle>();

            if (!siegeFeatureToggle.IsSiegeAiEnabled)
            {
                return;
            }

            mission.AddMissionBehavior(_serviceProvider.GetRequiredService<DefenderMopUpMissionLogic>());

            if (siegeFeatureToggle.AreWallCapsEnabled)
            {
                mission.AddMissionBehavior(_serviceProvider.GetRequiredService<WallCapMissionLogic>());
            }

            mission.AddMissionBehavior(_serviceProvider.GetRequiredService<WaitingShieldsMissionLogic>());
            mission.AddMissionBehavior(_serviceProvider.GetRequiredService<DefendersOffLaddersMissionLogic>());
            mission.AddMissionBehavior(_serviceProvider.GetRequiredService<AttackersThroughOpenGateMissionLogic>());
            mission.AddMissionBehavior(_serviceProvider.GetRequiredService<GateFightsFirstMissionLogic>());
            mission.AddMissionBehavior(_serviceProvider.GetRequiredService<PlayerLadderOrdersMissionLogic>());
            mission.AddMissionBehavior(_serviceProvider.GetRequiredService<BreachLanesMissionLogic>());
            mission.AddMissionBehavior(_serviceProvider.GetRequiredService<BreachDefendersInsideMissionLogic>());
            mission.AddMissionBehavior(_serviceProvider.GetRequiredService<BreachDefenceMissionLogic>());
            mission.AddMissionBehavior(_serviceProvider.GetRequiredService<CapacityWeightedAssaultMissionLogic>());
        }

        // Vanilla sets each AI man's shield back to his formation's arrangement in Agent.Tick, every
        // half second; this runs straight after the agents' tick, so a siege's waiting attackers keep
        // their shields raised without a frame down.
        protected override void AfterAsyncTickTick(float dt)
        {
            Mission.Current?.GetMissionBehavior<WaitingShieldsMissionLogic>()?.KeepRaised();
        }

        public override void OnBeforeMissionBehaviorInitialize(Mission mission)
        {
            base.OnBeforeMissionBehaviorInitialize(mission);
            mission.AddMissionBehavior(_serviceProvider.GetRequiredService<FirearmReloadMissionLogic>());
            mission.AddMissionBehavior(_serviceProvider.GetRequiredService<FirearmSmokeMissionLogic>());
            mission.AddMissionBehavior(_serviceProvider.GetRequiredService<RemoveSiegeTowerSpawnersMissionLogic>());
            AddSiegeDiagnostics(mission);
            AddSiegeAi(mission);
            mission.AddMissionBehavior(_serviceProvider.GetRequiredService<CavalryChargeCycleMissionLogic>());
            mission.AddMissionBehavior(_serviceProvider.GetRequiredService<BraceAgainstCavalryMissionLogic>());
            mission.AddMissionBehavior(_serviceProvider.GetRequiredService<CavalryCombatLogMissionLogic>());
            mission.AddMissionBehavior(_serviceProvider.GetRequiredService<CavalrySpeedLogMissionLogic>());
            mission.AddMissionBehavior(_serviceProvider.GetRequiredService<BannerSurcoatMissionLogic>());
            mission.AddMissionBehavior(_serviceProvider.GetRequiredService<TournamentRecapBannerMissionLogic>());
            mission.AddMissionBehavior(_serviceProvider.GetRequiredService<VisorToggleMissionLogic>());
            mission.AddMissionBehavior(_serviceProvider.GetRequiredService<ShipSwivelGunCrewMissionLogic>());
            mission.AddMissionBehavior(_serviceProvider.GetRequiredService<ShipRudderVisualMissionLogic>());
            mission.AddMissionBehavior(_serviceProvider.GetRequiredService<NavalRaidSailMissionLogic>());
            if (mission.MissionBehaviors.Any(b => b.GetType().FullName == "NavalDLC.Missions.MissionLogics.NavalShipsLogic"))
            {
                mission.AddMissionBehavior(new FleetSailOrderMissionLogic());
                mission.AddMissionBehavior(new SinkingShipRammingMissionLogic());
            }
            if (_serviceProvider.GetRequiredService<CombatFeatureInstaller>().IsEnabled)
                mission.AddMissionBehavior(_serviceProvider.GetRequiredService<CombatBalanceMissionLogic>());
        }

    }
}

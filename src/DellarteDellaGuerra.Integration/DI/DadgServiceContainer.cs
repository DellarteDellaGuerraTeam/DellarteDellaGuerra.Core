using DellarteDellaGuerra.Infrastructure.SiegeTactics;
using DellarteDellaGuerra.Domain.Navigation;
using DellarteDellaGuerra.Domain.Navigation.Port;
using DellarteDellaGuerra.Infrastructure.Navigation;
using DellarteDellaGuerra.Infrastructure.Navigation.Patches;
using DellarteDellaGuerra.Domain.SiegeTactics.Port;
using System;
using Bannerlord.PrivateWars.Api;
using Bannerlord.PrivateWars.Domain;
using DellarteDellaGuerra.Integration.Naval;
using DellarteDellaGuerra.Integration.Saving;
using DellarteDellaGuerra.Integration.PrivateWars;
using DellarteDellaGuerra.DisableNativeBehaviour.MissionBehaviours;
using DellarteDellaGuerra.MainMenu;
using DellarteDellaGuerra.DisplayCompilingShaders.Providers;
using DellarteDellaGuerra.Domain.Common.Logging.Port;
using DellarteDellaGuerra.Domain.Diplomacy;
using DellarteDellaGuerra.Domain.Diplomacy.Port;
using DellarteDellaGuerra.Infrastructure.Diplomacy.Spi;
using DellarteDellaGuerra.Domain.DisplayCompilingShaders;
using DellarteDellaGuerra.Domain.DisplayCompilingShaders.Ports;
using DellarteDellaGuerra.Domain.GraphicsQuality;
using DellarteDellaGuerra.Domain.GraphicsQuality.Ports;
using DellarteDellaGuerra.GraphicsQuality;
using DellarteDellaGuerra.Infrastructure.GraphicsQuality;
using DellarteDellaGuerra.Domain.ShaderCache;
using DellarteDellaGuerra.Domain.ShaderCache.Ports;
using DellarteDellaGuerra.Infrastructure.ShaderCache;
using DellarteDellaGuerra.Integration.ShaderCache;
using DellarteDellaGuerra.Domain.PoliticalMap;
using DellarteDellaGuerra.Domain.PoliticalMap.Port;
using DellarteDellaGuerra.Domain.PoliticalMap.Overlay;
using DellarteDellaGuerra.Domain.Quests;
using DellarteDellaGuerra.Domain.SiegeTactics;
using DellarteDellaGuerra.Domain.Titles;
using DellarteDellaGuerra.Domain.Titles.Port;
using DellarteDellaGuerra.Domain.Tournament.Reward;
using DellarteDellaGuerra.Domain.Tournament.Reward.Port;
using DellarteDellaGuerra.Domain.Visor;
using DellarteDellaGuerra.Domain.Visor.Port;
using DellarteDellaGuerra.Firearm;
using DellarteDellaGuerra.Firearm.Reload;
using DellarteDellaGuerra.Heraldry;
using DellarteDellaGuerra.Integration.Visor;
using DellarteDellaGuerra.Integration.Visor.MapConversation;
using DellarteDellaGuerra.Integration.Visor.Mission;
using DellarteDellaGuerra.Infrastructure.CharacterCreation.Patches;
using DellarteDellaGuerra.Infrastructure.Configuration.Mcm;
using DellarteDellaGuerra.Infrastructure.Configuration.Models;
using DellarteDellaGuerra.Infrastructure.Configuration.Providers;
using DellarteDellaGuerra.Infrastructure.Scene;
using DellarteDellaGuerra.Infrastructure.DI;
using DellarteDellaGuerra.Infrastructure.DisplayCompilingShaders.Providers;
using DellarteDellaGuerra.Infrastructure.Events;
using DellarteDellaGuerra.Infrastructure.Firearm.Patches;
using DellarteDellaGuerra.Infrastructure.Heraldry.Patches;
using DellarteDellaGuerra.Integration.Heraldry;
using DellarteDellaGuerra.Infrastructure.Logging;
using DellarteDellaGuerra.Infrastructure.MainMenu.Patches;
using DellarteDellaGuerra.Infrastructure.Quests.Patches;
using DellarteDellaGuerra.Infrastructure.Steam.Patches;
using DellarteDellaGuerra.Infrastructure.Visor.Spi;
using DellarteDellaGuerra.Integration.CampaignTime;
using DellarteDellaGuerra.Infrastructure.PoliticalMap;
using DellarteDellaGuerra.Infrastructure.Titles;
using DellarteDellaGuerra.Integration.Initialisation;
using DellarteDellaGuerra.Integration.Music.Patches;
using DellarteDellaGuerra.Integration.Music.Patches;
using DellarteDellaGuerra.Integration.SiegeEngines.Mission;
using DellarteDellaGuerra.Integration.SiegeEngines.Mission.Patches;
using DellarteDellaGuerra.Integration.SiegeTactics.Mission;
using DellarteDellaGuerra.Integration.Titles;
using DellarteDellaGuerra.Integration.PoliticalMap;
using DellarteDellaGuerra.PoliticalMap.Api.Campaign;
using DellarteDellaGuerra.Titles.Api.Campaign;
using DellarteDellaGuerra.Domain.Tournament.Jousting.Port;
using DellarteDellaGuerra.Infrastructure.Tournament.Jousting;
using DellarteDellaGuerra.Integration.Tournament.Jousting;
using DellarteDellaGuerra.Integration.Tournament.Jousting.UI;
using DellarteDellaGuerra.Tournament.Api;
using DellarteDellaGuerra.Tournament.Jousting.Api.Missions;
using DellarteDellaGuerra.Tournament.Reward.Spi;
using DellarteDellaGuerra.Tournament.Reward.Spi.Mapper;
using DellarteDellaGuerra.Domain.PrisonBreak.Guards;
using DellarteDellaGuerra.Domain.PrisonBreak.Missions;
using DellarteDellaGuerra.Domain.PrisonBreak.Noise;
using DellarteDellaGuerra.Domain.PrisonBreak.Prisoner;
using DellarteDellaGuerra.PrisonBreak.Guards;
using DellarteDellaGuerra.PrisonBreak.Missions;
using DellarteDellaGuerra.PrisonBreak.Noise;
using DellarteDellaGuerra.PrisonBreak.Prisoner;
using Bannerlord.ExpandedTemplate.API.HeroOutfits;
using Harmony.DependencyInjection;
using Harmony.DependencyInjection.Patches;
using Microsoft.Extensions.DependencyInjection;
using NLog.Extensions.Logging;

namespace DellarteDellaGuerra.Integration.DI;

public class DadgServiceContainer
{
    private readonly HeroOutfitPreview _heroOutfitPreview;

    /// <param name="heroOutfitPreview">
    /// From the Expanded Template API, which SubModule sets up in its constructor, before this container exists.
    /// </param>
    public DadgServiceContainer(HeroOutfitPreview heroOutfitPreview)
    {
        _heroOutfitPreview = heroOutfitPreview;
    }

    public IServiceProvider Build()
    {
        // The logger's config path and the War Sails check both read the loaded modules, so they
        // need the game running. Nothing else in the composition does, which is what lets it be tested.
        var provider = Compose(new LoggerConfigPathProvider().Config, !CampaignNavigationSelector.IsActive)
            .BuildServiceProvider();

        return provider.InitializeDadgInfrastructure();
    }

    /**
     * <summary>
     *  Every registration DADG makes, and nothing else: no service is built here and nothing
     *  reads the running game.
     * </summary>
     */
    public IServiceCollection Compose(string? loggerConfigPath, bool warSailsActive)
    {
        var services = new ServiceCollection();
        services.AddLogging(b => { b.AddNLog(loggerConfigPath); });
        RegisterCoreServices(services);
        services.AddDadgInfrastructure();
        RegisterTitleServices(services);
        RegisterPoliticalMapServices(services);
        RegisterTournamentServices(services);
        RegisterDisplayServices(services);
        RegisterMissionServices(services);
        services.AddDadgCombat();
        services.AddDadgCavalry();
        services.AddDadgSiegeOutfit(_heroOutfitPreview);
        RegisterPatches(services, warSailsActive);
        services.AddHarmonyPatching();

        return services;
    }

    private static void RegisterCoreServices(IServiceCollection services)
    {
        services.AddSingleton<ILoggerFactory>(sp =>
            new LoggerFactory(
                sp.GetRequiredService<Microsoft.Extensions.Logging.ILoggerFactory>()));
        services.AddSingleton<DadgConfigFileReader>();
        services.AddSingleton<DadgConfigWatcher>();
        services.AddSingleton<IConfigurationProvider<DadgConfig>>(sp => sp.GetRequiredService<DadgConfigWatcher>());
        services.AddSingleton<DadgConfigXmlMerger>();
        services.AddSingleton<DadgConfigFileWriter>();
        services.AddSingleton<McmConfigPage>();
        RegisterEvent<SubModuleLoadEvent>(services);
        services.AddSingleton<DadgScriptComponentRegistrar>();
        services.AddSingleton<DadgUIExtenderRegistrar>();
        services.AddSingleton<CampaignBehaviourDisabler>();
        services.AddSingleton<DadgBattleSceneLoader>();
        services.AddSingleton<DadgCampaignTimeModel>();

        // Built anew for each campaign start, so an edit to dadg_constant_wars.xml applies to the next game loaded.
        services.AddSingleton<IConstantWarRepository, ConstantWarXmlRepository>();
        services.AddTransient<ConstantWarPolicy>();
        services.AddSingleton<DadgCampaignStartButtonAdder>();
        services.AddSingleton<VanillaCampaignButtonsRemover>();
        services.AddSingleton<CampaignButtonsQualityGuard>();
    }

    private static void RegisterEvent<TEvent>(IServiceCollection services)
    {
        services.AddSingleton<EventBus<TEvent>>();
        services.AddSingleton<IEventPublisher<TEvent>>(sp => sp.GetRequiredService<EventBus<TEvent>>());
        services.AddSingleton<IEventSubscriber<TEvent>>(sp => sp.GetRequiredService<EventBus<TEvent>>());
    }

    private static void RegisterTournamentServices(IServiceCollection services)
    {
        services.AddSingleton<IItemTierMapper, ItemTierMapper>();
        services.AddSingleton<IItemRepository, ItemRepository>();
        services.AddSingleton<ITroopRepository, TroopRepository>();
        services.AddSingleton<ITownRepository, TownRepository>();
        services.AddSingleton<IRandomProvider, RandomProvider>();
        services.AddSingleton<IHighestTownProsperityProvider, HighestTownProsperityProvider>();
        services.AddSingleton<IGetTournamentRewardUseCase, GetTournamentRewardUseCase>();
        services.AddSingleton<IJoustRequirementsProvider>(sp =>
            new JoustRequirementsConfig(sp.GetRequiredService<DadgConfigWatcher>()));
        services.AddSingleton<IJoustingFeatureToggle>(sp =>
            new JoustingFeatureToggleConfig(sp.GetRequiredService<DadgConfigWatcher>()));
        services.AddSingleton<JoustingMissionManager>();
        services.AddTransient<DadgTournamentModel>();
        services.AddSingleton<JoustTournamentNameplateBrushRegistrar>();
        services.AddSingleton<JoustingFeatureInstaller>();
    }

    private static void RegisterDisplayServices(IServiceCollection services)
    {
        services.AddSingleton<ICompilingShaderDisplayer, CompilingShaderDisplayer>();
        services.AddSingleton<ICompilingShaderNumberProvider, CompilingShaderNumberProvider>();
        services.AddSingleton<ICompilingShaderNotifierConfig>(sp =>
            new CompilingShaderNotifierConfig(sp.GetRequiredService<DadgConfigWatcher>()));
        services.AddSingleton<DisplayShaderNumber>();
        services.AddSingleton<NativeGraphicsQualitySettings>();
        services.AddSingleton<IGraphicsQualityReader>(sp => sp.GetRequiredService<NativeGraphicsQualitySettings>());
        services.AddSingleton<IGraphicsQualityWriter>(sp => sp.GetRequiredService<NativeGraphicsQualitySettings>());
        services.AddSingleton<ILowGraphicsQualityWarning, LowGraphicsQualityPopup>();
        services.AddSingleton<WarnLowGraphicsQuality>();

        services.AddSingleton<IShaderCacheClearRequest, ConfigShaderCacheClearRequest>();
        services.AddSingleton<ShaderCacheFolderCleaner>();
        services.AddSingleton<IShaderCacheCleaner, ProgramDataShaderCacheCleaner>();
        services.AddSingleton<ClearShaderCachesOnFirstRun>();
    }

    private static void RegisterMissionServices(IServiceCollection services)
    {
        services.AddTransient<IWeaponEntityRepository, InMemoryWeaponEntityRepository>();
        services.AddTransient<FirearmReloadMissionLogic>();
        services.AddTransient<FirearmSmokeMissionLogic>();
        services.AddTransient<RemoveSiegeTowerSpawnersMissionLogic>();
        services.AddTransient<SiegeAssaultDiagnosticsMissionLogic>();
        services.AddTransient<SiegeLadderDiagnosticsMissionLogic>();
        services.AddTransient<FallenLadderDiagnosticsMissionLogic>();
        services.AddTransient<GateLeverDiagnosticsMissionLogic>();
        services.AddSingleton<UnmannedOpenLaneRule>();
        services.AddSingleton<GateCourtRule>();
        services.AddSingleton<LadderStormRule>();
        services.AddSingleton<GateOpeningRule>();
        services.AddSingleton<StormTargetRule>();
        services.AddSingleton<FlankPartyRule>();
        services.AddSingleton<DefenderMopUpRule>();
        services.AddSingleton<StarvedLadderLaneRule>();
        services.AddSingleton<RamCrewRule>();
        services.AddSingleton<LadderHoldRule>();
        services.AddSingleton(sp => new SiegeFeatureToggleConfig(sp.GetRequiredService<DadgConfigWatcher>()));
        services.AddSingleton<ISiegeFeatureToggle>(sp => sp.GetRequiredService<SiegeFeatureToggleConfig>());
        services.AddSingleton<IWallCapConfiguration>(sp => sp.GetRequiredService<SiegeFeatureToggleConfig>());
        services.AddSingleton<WallCapRule>();
        services.AddSingleton<WallCapSettings>();
        services.AddSingleton<WallSpace>();
        services.AddTransient<LaneWallCaps>();
        services.AddTransient<LaneLadderTops>();
        services.AddTransient<WallCapMissionLogic>();
        services.AddSingleton<BreachHoldRule>();
        services.AddSingleton<BreachDefenceRule>();
        services.AddTransient<DefenderMopUpMissionLogic>();
        services.AddTransient<WaitingShieldsMissionLogic>();
        services.AddTransient<DefendersOffLaddersMissionLogic>();
        services.AddTransient<AttackersThroughOpenGateMissionLogic>();
        services.AddTransient<GateFightsFirstMissionLogic>();
        services.AddTransient<PlayerLadderOrdersMissionLogic>();
        services.AddTransient<BreachLanesMissionLogic>();
        services.AddTransient<BreachDefendersInsideMissionLogic>();
        services.AddTransient<BreachDefenceMissionLogic>();
        services.AddSingleton<LadderTops>();
        services.AddTransient<SiegeCrossingDiagnosticsMissionLogic>();
        services.AddTransient<MeleeOutcomeDiagnosticsMissionLogic>();
        services.AddTransient<LadderTopTraceMissionLogic>();
        services.AddTransient<CapacityWeightedAssaultMissionLogic>();
        services.AddTransient<BannerSurcoatMissionLogic>();
        services.AddTransient<TournamentRecapBannerMissionLogic>();
        services.AddSingleton<IVisorVariantRepository, VisorVariantXmlRepository>();
        services.AddSingleton<VisorVariantCatalog>();
        services.AddSingleton<VisorHelmetResolver>();
        services.AddSingleton<MapConversationVisorOpener>();
        services.AddTransient<VisorToggleMissionLogic>();
        services.AddTransient<ShipSwivelGunCrewMissionLogic>();
        services.AddTransient<ShipRudderVisualMissionLogic>();
        services.AddTransient<NavalRaidSailMissionLogic>();
        services.AddSingleton<PrisonBreakGuardCount>();
        services.AddSingleton<FootstepNoise>();
        services.AddSingleton<PrisonBreakFootstepHearing>();
        services.AddSingleton<PrisonBreakReinforcement>();
        services.AddSingleton<ThrownNoise>();
        services.AddSingleton<PrisonBreakStoneHint>();
        services.AddSingleton<PrisonBreakCorpseSearch>();
        services.AddSingleton<PrisonBreakCorpseSearchOrders>();
        services.AddSingleton<PrisonBreakReinforcementSpawner>();
        services.AddSingleton<PrisonBreakPrisonerAgent>();
        services.AddSingleton<PrisonBreakGuardAgents>();
        services.AddSingleton<PrisonBreakExit>();
        services.AddSingleton<PrisonBreakOutcome>();
        services.AddSingleton<PrisonBreakPrisonerSide>();
        services.AddSingleton<PrisonBreakGuardAlarm>();
        services.AddSingleton<PrisonBreakExitDoors>();
        services.AddSingleton<PrisonBreakStonePouch>();
        services.AddSingleton<PrisonBreakStoneHintNotice>();
        services.AddSingleton<PrisonBreakGuardSight>();
        services.AddSingleton<PrisonBreakNoiseMuffler>();
        services.AddSingleton<PrisonBreakControllerFactory>();
        services.AddSingleton<PrisonBreakMissionOpener>();
    }

    private static void RegisterTitleServices(IServiceCollection services)
    {
        // Infrastructure: persistent registries and de jure structure
        services.AddSingleton<FeudalStructureConfigReader>();
        services.AddSingleton(sp => sp.GetRequiredService<FeudalStructureConfigReader>().CreateStructure());
        services.AddSingleton<IFeudalStructure>(sp => sp.GetRequiredService<XmlFeudalStructure>());
        services.AddSingleton<InMemoryTitleRegistry>();
        services.AddSingleton<ITitleRepository>(sp => sp.GetRequiredService<InMemoryTitleRegistry>());
        services.AddSingleton<InMemoryClaimRegistry>();
        services.AddSingleton<IClaimRepository>(sp => sp.GetRequiredService<InMemoryClaimRegistry>());
        services.AddSingleton<IFeudalStateStore, FeudalStateStoreAdapter>();
        services.AddSingleton<IGenealogy, CampaignGenealogy>();
        services.AddSingleton<ICadetBranch, CadetBranchAdapter>();
        services.AddSingleton<IPrivateWarDeclaration>(sp => new PrivateWarDeclarationAdapter(
            sp.GetRequiredService<IPrivateWarsApi>(),
            new MainGoalSelector()));
        services.AddSingleton<PrivateWarsFeatureInstaller>();

        // Domain use cases
        services.AddSingleton<IAssignTitleUseCase, AssignTitleUseCase>();
        services.AddSingleton<SuzeraintyPolicy>();
        services.AddSingleton<IGetDirectVassalsUseCase, GetDirectVassalsUseCase>();
        services.AddSingleton<IEvaluateClaimUseCase, EvaluateClaimUseCase>();
        services.AddSingleton<IGenerateBloodClaimsUseCase, GenerateBloodClaimsUseCase>();
        services.AddSingleton<IExecuteSuccessionUseCase, ExecuteSuccessionUseCase>();
        services.AddSingleton<IBuildFeudalMapUseCase, BuildFeudalMapUseCase>();
        services.AddSingleton<IGetInheritanceSettlementsUseCase, GetInheritanceSettlementsUseCase>();
        services.AddSingleton<IAwardWonClaimUseCase, AwardWonClaimUseCase>();
        services.AddSingleton<IScreenClaimUseCase, ScreenClaimUseCase>();
        services.AddSingleton<IEvaluatePressClaimUseCase, EvaluatePressClaimUseCase>();
        services.AddSingleton<ISolicitSupportUseCase, SolicitSupportUseCase>();
        services.AddSingleton<IPersonalBondPolicy, PersonalBondPolicy>();

        // Campaign behaviour (resolved lazily in SubModule)
        services.AddSingleton<FeudalTitleCampaignBehavior>(sp => new FeudalTitleCampaignBehavior(
            sp.GetRequiredService<IAssignTitleUseCase>(),
            sp.GetRequiredService<IGenerateBloodClaimsUseCase>(),
            sp.GetRequiredService<IExecuteSuccessionUseCase>(),
            sp.GetRequiredService<IFeudalStateStore>(),
            () => sp.GetRequiredService<XmlFeudalStructure>()
                    .BuildInitialTitles(sp.GetRequiredService<IGenealogy>()),
            () => sp.GetRequiredService<XmlFeudalStructure>().BuildInitialClaims()));
        services.AddSingleton<IClaimWarDeclarationToggle>(sp =>
            new ClaimWarDeclarationToggleConfig(sp.GetRequiredService<DadgConfigWatcher>()));
        services.AddSingleton<ClaimPressureCampaignBehavior>();
    }


    private static void RegisterPoliticalMapServices(IServiceCollection services)
    {
        services.AddSingleton<PoliticalMapTerritories>();
        services.AddSingleton(_ => new PoliticalMapRefreshScheduler());
        services.AddSingleton<PoliticalMapPaintLedger>();
        // The settlement grid is built from the shipped map terrain at session launch, off the main thread.
        services.AddSingleton<IPoliticalMapTerrain, MainMapTerrain>();
        services.AddSingleton<PoliticalMapGridCampaignBehavior>();
        // Every title change is saved through the registry, so the behaviour hears them all there.
        services.AddSingleton(sp =>
        {
            var behavior = ActivatorUtilities.CreateInstance<PoliticalMapRefreshCampaignBehavior>(sp);
            sp.GetRequiredService<InMemoryTitleRegistry>().HolderOrOccupantChanged += behavior.OnTitleChanged;
            return behavior;
        });
        services.AddSingleton<PoliticalMapPainter>();
        services.AddSingleton<PoliticalMapHoverDescriber>();
        // Draws the overlay; ticked every frame from SubModule.OnApplicationTick.
        services.AddSingleton<PoliticalMapOverlayCampaignBehavior>();
        // Names the regions over the overlay; ticked right after it.
        services.AddSingleton<PoliticalMapLabelsCampaignBehavior>();
    }

    private static void RegisterPatches(IServiceCollection services, bool warSailsActive)
    {
        // Saving
        services.AddSingleton<IPatch, SaveConcurrentDictionaryPatch>();
        // Music
        services.AddSingleton<IPatch, MBMusicManagerInitializePatch>();
        services.AddSingleton<IPatch, CampaignMusicHandlerTickPatch>();
        // Character creation
        services.AddSingleton<IPatch, DisableSortingBehaviourInCultureMenuPatch>();
        services.AddSingleton<IPatch, MainCulturesOnlyInCultureMenuPatch>();
        // Quests
        services.AddSingleton<LesserNobleRevoltTroopRequirement>();
        services.AddSingleton<IPatch, OfferLesserNobleRevoltOnlyWithTierSixTroopsPatch>();
        services.AddSingleton<IPatch, LesserNobleRevoltWaitsForPlayerBattlePatch>();
        // Heraldry
        services.AddSingleton<IPatch, AllowSingleplayerExtendedBannerCodeParsingPatch>();
        services.AddSingleton<IPatch, AllowSingleplayerExtendedBannerAppendLayerPatch>();
        services.AddSingleton<IPatch, AllowSingleplayerExtendedBannerInsertLayerPatch>();
        services.AddSingleton<IPatch, KeepBannerMeshAliveUntilTextureReadyPatch>();
        // Firearm
        services.AddSingleton<IPatch, UseCrossbowSkillForFirearmsPatch>();
        services.AddSingleton<IPatch, GetHolsterImageForBuIletsInInventoryPatch>();
        // Steam
        services.AddSingleton<IPatch, FixSettlementFilePathPatch>();
        // Main menu
        services.AddSingleton<IPatch, MainMenuSkipVideoPatch>();
        services.AddSingleton<IPatch, MainMenuHoldLoadingWindowPatch>();
            // Music
        services.AddSingleton<IPatch, MBMusicManagerInitializePatch>();
        // Siege engines
        services.AddSingleton<IPatch, CannonballTrailCleanupPatch>();
        // Political map: native overlays give way to region labels
        services.AddSingleton<IPatch, HideSettlementNameplatesPatch>();
        services.AddSingleton<IPatch, SelectPoliticalMapRegionPatch>();
        services.AddSingleton<IPatch, HidePartyNameplatesPatch>();
        services.AddSingleton<IPatch, HidePlayerPartyLabelsPatch>();
        services.AddSingleton<IPatch, HidePlayerMapTrackerPatch>();
        services.AddSingleton<IPatch, HideBookmarkedMapTrackersPatch>();
        // Visor
        services.AddSingleton<IPatch, MapConversationTableauTickPatch>();
        // Naval: navmesh diagnostics in the mod log
        services.AddSingleton<IPatch, CountPathSearchesPatch>();
        // Navigation: no path search to another land mass by land, and none repeated within a day of failing
        services.AddSingleton<ILandRoutes, BannerlordLandRoutes>();
        services.AddSingleton<LandMasses>();
        services.AddSingleton<DeadEnds>();
        services.AddSingleton<IPatch, SkipKnownDeadEndsPatch>();
        services.AddSingleton<IPatch, RememberDeadEndsPatch>();
        // Naval: the generated no-War-Sails campaign map
        if (!warSailsActive)
        {
            services.AddSingleton<IPatch, ReadNoWarSailsMapPatch>();
            services.AddSingleton<IPatch, ReadNoWarSailsCachePatch>();
            services.AddSingleton<IPatch, StopDirectMoveAtShorePatch>();
            services.AddSingleton<IPatch, KeepPartiesOnLandPatch>();
            services.AddSingleton<IPatch, MarkLandingNameplatesPatch>();
        }
    }
}

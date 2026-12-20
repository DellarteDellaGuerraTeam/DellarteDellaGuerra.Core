using System;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Behaviours;
using Bannerlord.Affinities.DI;
using Bannerlord.Affinities.GameModels;
using Bannerlord.Affinities.UI;
using Microsoft.Extensions.DependencyInjection;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace Bannerlord.Affinities;

/// <summary>
/// Wires the module by itself: it builds its own container when the game loads it, and on campaign
/// start installs its game models and campaign behaviours. A host mod describes its shires, peerage
/// and feuds through the public API; without a host the module falls back on the game's own fiefs.
/// </summary>
public class SubModule : MBSubModuleBase
{
    private IServiceProvider _serviceProvider = null!;
    private LedgerHotKey _ledgerHotKey = null!;
    private Notifier _notifier = null!;

    protected override void OnSubModuleLoad()
    {
        base.OnSubModuleLoad();

        _serviceProvider = new AffinitiesServiceContainer().Build();
        AffinitiesRuntimeServices.Set(_serviceProvider);
        _ledgerHotKey = _serviceProvider.GetRequiredService<LedgerHotKey>();
        _notifier = _serviceProvider.GetRequiredService<Notifier>();
    }

    protected override void OnApplicationTick(float dt)
    {
        base.OnApplicationTick(dt);

        _ledgerHotKey.Poll();

        // Told here rather than on the campaign tick, which stops while the game is paused or in a menu.
        _notifier.TellConsequences();
        _notifier.RaiseHeldWindows();
    }

    /// <summary>
    /// The campaign is over (back to the main menu, a load, a new game): a window of ours left open
    /// would otherwise stay over the menu, or over the next campaign, and act on this one.
    /// </summary>
    public override void OnGameEnd(Game game)
    {
        base.OnGameEnd(game);

        _notifier.ForgetWindows();
    }

    protected override void InitializeGameStarter(Game game, IGameStarter starterObject)
    {
        base.InitializeGameStarter(game, starterObject);

        if (game.GameType is not Campaign || starterObject is not CampaignGameStarter campaignGameStarter)
        {
            return;
        }

        campaignGameStarter.AddModel<ClanFinanceModel>(_serviceProvider.GetRequiredService<AffinitiesClanFinanceModel>());
        campaignGameStarter.AddModel<PartySizeLimitModel>(_serviceProvider.GetRequiredService<AffinitiesPartySizeLimitModel>());

        // The saved state comes first so every later behaviour sees it; the accounts close last,
        // after the day's rounds have changed who holds what.
        campaignGameStarter.AddBehavior(_serviceProvider.GetRequiredService<SavedStateCampaignBehavior>());
        campaignGameStarter.AddBehavior(_serviceProvider.GetRequiredService<EstateRoundCampaignBehavior>());
        campaignGameStarter.AddBehavior(_serviceProvider.GetRequiredService<OfficeRoundCampaignBehavior>());
        campaignGameStarter.AddBehavior(_serviceProvider.GetRequiredService<AffinityRoundCampaignBehavior>());
        campaignGameStarter.AddBehavior(_serviceProvider.GetRequiredService<LadderCampaignBehavior>());
        campaignGameStarter.AddBehavior(_serviceProvider.GetRequiredService<DeedsCampaignBehavior>());
        campaignGameStarter.AddBehavior(_serviceProvider.GetRequiredService<GoodLordshipCampaignBehavior>());
        campaignGameStarter.AddBehavior(_serviceProvider.GetRequiredService<SuccessionCampaignBehavior>());
        campaignGameStarter.AddBehavior(_serviceProvider.GetRequiredService<PromiseRoundCampaignBehavior>());
        campaignGameStarter.AddBehavior(_serviceProvider.GetRequiredService<AccountsCampaignBehavior>());

        campaignGameStarter.AddBehavior(_serviceProvider.GetRequiredService<LedgerAccessCampaignBehavior>());
        campaignGameStarter.AddBehavior(_serviceProvider.GetRequiredService<SettlementAffairsCampaignBehavior>());
        campaignGameStarter.AddBehavior(_serviceProvider.GetRequiredService<LordTalkCampaignBehavior>());
        campaignGameStarter.AddBehavior(_serviceProvider.GetRequiredService<ShireTalkCampaignBehavior>());
        campaignGameStarter.AddBehavior(_serviceProvider.GetRequiredService<MapHoverCampaignBehavior>());
        campaignGameStarter.AddBehavior(_serviceProvider.GetRequiredService<WhoHoldsOfficeCampaignBehavior>());
        campaignGameStarter.AddBehavior(_serviceProvider.GetRequiredService<DutyRoundCampaignBehavior>());
        campaignGameStarter.AddBehavior(_serviceProvider.GetRequiredService<DutyMenuCampaignBehavior>());
        campaignGameStarter.AddBehavior(_serviceProvider.GetRequiredService<MusterRoundCampaignBehavior>());
        campaignGameStarter.AddBehavior(_serviceProvider.GetRequiredService<MusterRideCampaignBehavior>());
        campaignGameStarter.AddBehavior(_serviceProvider.GetRequiredService<MusterTalkCampaignBehavior>());
        campaignGameStarter.AddBehavior(_serviceProvider.GetRequiredService<MusterMenuCampaignBehavior>());
        campaignGameStarter.AddBehavior(_serviceProvider.GetRequiredService<QuarrelRoundCampaignBehavior>());
        campaignGameStarter.AddBehavior(_serviceProvider.GetRequiredService<QuarrelTalkCampaignBehavior>());
        campaignGameStarter.AddBehavior(_serviceProvider.GetRequiredService<MessengerCampaignBehavior>());
    }
}

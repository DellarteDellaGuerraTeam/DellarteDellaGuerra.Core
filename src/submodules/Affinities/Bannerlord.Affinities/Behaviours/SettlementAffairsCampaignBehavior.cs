using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Jurisdiction;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace Bannerlord.Affinities.Behaviours;

/// <summary>
/// What the player can do on the spot in a settlement: call up his tenants in a village where he
/// holds a manor, buy a grant of arms from the heralds in a town, and make an offering where a
/// bishop governs.
/// </summary>
public sealed class SettlementAffairsCampaignBehavior : CampaignBehaviorBase
{
    private readonly Muster _muster;
    private readonly ShireMap _shireMap;
    private readonly LadderAffairs _ladderAffairs;
    private readonly EstateAffairs _estateAffairs;
    private readonly OfficeAffairs _officeAffairs;
    private readonly Notifier _notifier;

    public SettlementAffairsCampaignBehavior(
        Muster muster,
        ShireMap shireMap,
        LadderAffairs ladderAffairs,
        EstateAffairs estateAffairs,
        OfficeAffairs officeAffairs,
        Notifier notifier)
    {
        _muster = muster;
        _shireMap = shireMap;
        _ladderAffairs = ladderAffairs;
        _estateAffairs = estateAffairs;
        _officeAffairs = officeAffairs;
        _notifier = notifier;
    }

    public override void RegisterEvents()
    {
        CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, OnSessionLaunched);
    }

    public override void SyncData(IDataStore dataStore)
    {
    }

    private void OnSessionLaunched(CampaignGameStarter starter)
    {
        starter.AddGameMenuOption(
            "village", "affinities_call_tenants", "{=!}Call up your tenants ({AFFINITIES_TENANTS} men)",
            CanCallTenants, args => Do(_estateAffairs.CallUpTenants(Settlement.CurrentSettlement.StringId)), false, 2);
        starter.AddGameMenuOption(
            "town", "affinities_buy_arms", "{=!}Seek a grant of arms from the heralds ({AFFINITIES_ARMS_COST} denars)",
            CanBuyArms, args => Do(_ladderAffairs.BuyArms()), false, 2);

        foreach (string menuId in new[] { "town", "castle", "village" })
        {
            starter.AddGameMenuOption(
                menuId, "affinities_offering_" + menuId,
                "{=!}Make an offering to {AFFINITIES_SEE} ({AFFINITIES_OFFERING} denars)",
                CanMakeOffering, args => Do(_officeAffairs.MakeOffering(SeeHere()!)), false, 3);
        }
    }

    private bool CanCallTenants(MenuCallbackArgs args)
    {
        int tenants = _muster.IsReady ? _estateAffairs.TenantsAvailable(Settlement.CurrentSettlement.StringId) : 0;
        MBTextManager.SetTextVariable("AFFINITIES_TENANTS", tenants);
        args.optionLeaveType = GameMenuOption.LeaveType.Recruit;

        return tenants > 0;
    }

    private bool CanBuyArms(MenuCallbackArgs args)
    {
        // The price he would pay today: his days of soldiering are already taken off it.
        int price = _ladderAffairs.ArmsPriceToday;
        MBTextManager.SetTextVariable("AFFINITIES_ARMS_COST", price);
        args.optionLeaveType = GameMenuOption.LeaveType.Trade;

        if (Hero.MainHero.Gold < price)
        {
            args.IsEnabled = false;
            args.Tooltip = new TextObject("{=!}A grant of arms costs " + price + " denars, which you do not have.");
        }

        return _muster.IsReady && _ladderAffairs.Rank == Dignity.Commoner;
    }

    private bool CanMakeOffering(MenuCallbackArgs args)
    {
        string? seeId = _muster.IsReady ? SeeHere() : null;

        if (seeId is null)
        {
            return false;
        }

        MBTextManager.SetTextVariable("AFFINITIES_SEE", _shireMap.SeeNameOf(seeId) ?? seeId);
        MBTextManager.SetTextVariable("AFFINITIES_OFFERING", _officeAffairs.OfferingCost);
        int daysToWait = _officeAffairs.OfferingWait(seeId);

        if (daysToWait > 0)
        {
            args.IsEnabled = false;
            args.Tooltip = new TextObject(
                "{=!}Your last offering is fresh in mind. Another will be noticed in " + daysToWait + " days.");
        }

        args.optionLeaveType = GameMenuOption.LeaveType.Trade;

        return true;
    }

    private string? SeeHere() => _shireMap.ShireOf(Settlement.CurrentSettlement.StringId)?.SeeId;

    private void Do(Outcome outcome)
    {
        _notifier.Show(outcome);

        // Redraws the menu, so an option that no longer applies disappears.
        GameMenu.SwitchToMenu(Campaign.Current.CurrentMenuContext.GameMenu.StringId);
    }
}

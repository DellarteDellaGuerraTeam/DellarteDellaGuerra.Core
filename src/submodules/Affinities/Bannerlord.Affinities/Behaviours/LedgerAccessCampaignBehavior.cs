using Bannerlord.Affinities.UI;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameMenus;

namespace Bannerlord.Affinities.Behaviours;

/// <summary>
/// The way into the ledger from a settlement: an option in every town, castle and village menu.
/// The O key on the map is LedgerHotKey's.
/// </summary>
public sealed class LedgerAccessCampaignBehavior : CampaignBehaviorBase
{
    private readonly Muster _muster;
    private readonly LedgerOpener _ledgerOpener;

    public LedgerAccessCampaignBehavior(Muster muster, LedgerOpener ledgerOpener)
    {
        _muster = muster;
        _ledgerOpener = ledgerOpener;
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
        foreach (string menuId in new[] { "town", "castle", "village", "town_wait_menus", "village_wait_menus" })
        {
            starter.AddGameMenuOption(
                menuId, "affinities_ledger_" + menuId, "{=!}Consult your ledger", IsLedgerReady, OpenLedger, false, 1);
        }
    }

    private bool IsLedgerReady(MenuCallbackArgs args)
    {
        args.optionLeaveType = GameMenuOption.LeaveType.Manage;

        return _muster.IsReady;
    }

    private void OpenLedger(MenuCallbackArgs args)
    {
        _ledgerOpener.Open();
    }
}

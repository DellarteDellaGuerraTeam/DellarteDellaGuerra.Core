using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Mustering.Port;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.Localization;

namespace Bannerlord.Affinities.Behaviours;

/// <summary>
/// "Send riders to call out your affinity" in a town, castle or village, for a player who retains
/// any house. When he cannot call them now the option is greyed and says why.
/// </summary>
public sealed class MusterMenuCampaignBehavior : CampaignBehaviorBase
{
    private readonly Muster _muster;
    private readonly CampaignLookup _campaignLookup;
    private readonly IMusterRoll _musterRoll;
    private readonly MusterAffairs _musterAffairs;
    private readonly MusterWords _musterWords;
    private readonly MusterField _musterField;
    private readonly Notifier _notifier;

    public MusterMenuCampaignBehavior(
        Muster muster,
        CampaignLookup campaignLookup,
        IMusterRoll musterRoll,
        MusterAffairs musterAffairs,
        MusterWords musterWords,
        MusterField musterField,
        Notifier notifier)
    {
        _muster = muster;
        _campaignLookup = campaignLookup;
        _musterRoll = musterRoll;
        _musterAffairs = musterAffairs;
        _musterWords = musterWords;
        _musterField = musterField;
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
        foreach (string menuId in new[] { "town", "castle", "village" })
        {
            starter.AddGameMenuOption(
                menuId, "affinities_call_out_" + menuId, "{=!}" + _musterWords.MenuOption,
                CanCallOut, args => CallOut(), false, 3);
        }
    }

    private bool CanCallOut(MenuCallbackArgs args)
    {
        string? playerClanId = _campaignLookup.PlayerClanId;

        if (!_muster.IsReady || playerClanId is null || !_musterAffairs.RetainsAnyone(playerClanId))
        {
            return false;
        }

        string? refusal = _musterAffairs.WhyNotCallAll(playerClanId, _campaignLookup.Today);
        args.optionLeaveType = GameMenuOption.LeaveType.Mission;

        if (refusal is not null)
        {
            args.IsEnabled = false;
            args.Tooltip = new TextObject("{=!}" + refusal);
        }

        return true;
    }

    private void CallOut()
    {
        string playerClanId = _campaignLookup.PlayerClanId!;
        _notifier.Show(_musterAffairs.CallAll(playerClanId, _campaignLookup.Today));
        _musterField.Rouse(_musterRoll.Find(playerClanId)?.CalledClanIds ?? new string[0]);

        // Redraws the menu, so the option greys now that the riders are out.
        GameMenu.SwitchToMenu(Campaign.Current.CurrentMenuContext.GameMenu.StringId);
    }
}

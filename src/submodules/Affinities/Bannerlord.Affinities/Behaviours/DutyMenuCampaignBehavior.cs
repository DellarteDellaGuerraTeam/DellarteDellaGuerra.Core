using System;
using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Duties;
using Bannerlord.Affinities.Domain.Offices;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Localization;

namespace Bannerlord.Affinities.Behaviours;

/// <summary>
/// The duty waiting at a settlement, as a menu option of the town, castle or village there for
/// as long as the duty is open: "Hold the county court (your duty as Sheriff of Warwickshire)".
/// It opens a window that sets out the duty, a case when there is one, and each way of doing it
/// with what it costs and earns; a way the player cannot afford is greyed with the reason.
/// </summary>
public sealed class DutyMenuCampaignBehavior : CampaignBehaviorBase
{
    private const string OptionText = "AFFINITIES_DUTY";

    private readonly Muster _muster;
    private readonly DutyAffairs _dutyAffairs;
    private readonly Notifier _notifier;

    public DutyMenuCampaignBehavior(Muster muster, DutyAffairs dutyAffairs, Notifier notifier)
    {
        _muster = muster;
        _dutyAffairs = dutyAffairs;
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
                menuId, "affinities_duty_" + menuId, "{=!}{" + OptionText + "}", CanDoDuty, args => Open(), false, 2);
        }
    }

    private bool CanDoDuty(MenuCallbackArgs args)
    {
        (Duty Duty, Office Office)? due = Due();

        if (due is null)
        {
            return false;
        }

        MBTextManager.SetTextVariable(OptionText, _dutyAffairs.MenuOption(due.Value.Duty, due.Value.Office));
        args.optionLeaveType = GameMenuOption.LeaveType.Submenu;

        return true;
    }

    private void Open()
    {
        (Duty Duty, Office Office)? due = Due();

        if (due is null)
        {
            return;
        }

        (Duty duty, Office office) = due.Value;
        List<(string Id, string Label, bool IsOpen, string Hint)> choices = _dutyAffairs.Choices(duty, office)
            .Select(choice => (choice.Id, choice.Label, choice.IsOpen, choice.Hint))
            .ToList();

        _notifier.Choose(
            _dutyAffairs.Title(duty, office), _dutyAffairs.Text(duty, office), choices, "So be it", "Not now",
            choiceId => Do(office.Id, choiceId));
    }

    private void Do(string officeId, string choiceId)
    {
        if (!Enum.TryParse(choiceId, out DutyChoice choice))
        {
            return;
        }

        _notifier.Show(_dutyAffairs.Do(officeId, choice));

        // Redraws the menu, so the option of a duty done disappears.
        GameMenu.SwitchToMenu(Campaign.Current.CurrentMenuContext.GameMenu.StringId);
    }

    private (Duty Duty, Office Office)? Due() =>
        _muster.IsReady && Settlement.CurrentSettlement is not null ? _dutyAffairs.DueAt(Settlement.CurrentSettlement.StringId) : null;
}

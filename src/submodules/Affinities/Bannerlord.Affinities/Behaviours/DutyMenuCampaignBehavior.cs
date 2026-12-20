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
/// The duties waiting at a settlement, one menu option of the town, castle or village there for
/// each open duty, for as long as it is open: "Hold the county court (your duty as Sheriff of
/// Warwickshire)". A house holds two offices at most, so two options are enough. Each opens a
/// window that sets out the duty, a case when there is one, and each way of doing it with what it
/// costs and earns; a way the player cannot afford is greyed with the reason.
/// </summary>
public sealed class DutyMenuCampaignBehavior : CampaignBehaviorBase
{
    private const int DutiesShown = 2;
    private const string OptionText = "AFFINITIES_DUTY_";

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
            for (int place = 0; place < DutiesShown; place++)
            {
                int shown = place;
                starter.AddGameMenuOption(
                    menuId, "affinities_duty_" + menuId + "_" + shown, "{=!}{" + OptionText + shown + "}",
                    args => CanDoDuty(args, shown), args => Open(shown), false, 2 + shown);
            }
        }
    }

    private bool CanDoDuty(MenuCallbackArgs args, int place)
    {
        (Duty Duty, Office Office)? due = Due(place);

        if (due is null)
        {
            return false;
        }

        MBTextManager.SetTextVariable(OptionText + place, _dutyAffairs.MenuOption(due.Value.Duty, due.Value.Office));
        args.optionLeaveType = GameMenuOption.LeaveType.Submenu;

        return true;
    }

    private void Open(int place)
    {
        (Duty Duty, Office Office)? due = Due(place);

        if (due is null)
        {
            return;
        }

        (Duty duty, Office office) = due.Value;
        List<WindowChoice> choices = _dutyAffairs.Choices(duty, office).Select(choice => choice.InWindow).ToList();

        _notifier.Choose(
            _dutyAffairs.Title(duty, office), _dutyAffairs.Text(duty, office), choices, "So be it", "Not now",
            choiceId => Do(office.Id, choiceId), matter: WindowMatters.DutyOf + office.Id);
    }

    private void Do(string officeId, string choiceId)
    {
        if (!Enum.TryParse(choiceId, out DutyChoice choice))
        {
            return;
        }

        _notifier.Show(_dutyAffairs.Do(officeId, choice));

        // Redraws the menu, so the option of a duty done disappears.
        if (Campaign.Current.CurrentMenuContext?.GameMenu is { } menu)
        {
            GameMenu.SwitchToMenu(menu.StringId);
        }
    }

    private (Duty Duty, Office Office)? Due(int place) =>
        _muster.IsReady && Settlement.CurrentSettlement is not null ? _dutyAffairs.DueAt(Settlement.CurrentSettlement.StringId, place) : null;
}

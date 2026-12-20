using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.CampaignSystem.Settlements;

namespace Bannerlord.Affinities.Adapters;

/// <summary>
/// Redraws the options of the settlement menu the player stands in, so an option that came or went
/// (a duty laid or done there) shows without his leaving and coming back. The game's own
/// <c>GameMenuManager.RefreshMenuOptions</c> re-asks every option's condition and leaves the time as
/// it runs, where switching to the same menu would stop it.
/// </summary>
public sealed class SettlementMenuRefresh
{
    /// <summary>Redraws the menu when the player is in a settlement menu and stands at one of the places.</summary>
    public void IfAt(IEnumerable<string> placeIds)
    {
        MenuContext? menuContext = Campaign.Current?.CurrentMenuContext;
        string? here = Settlement.CurrentSettlement?.StringId;

        if (menuContext?.GameMenu is null || here is null || !placeIds.Contains(here))
        {
            return;
        }

        Campaign.Current!.GameMenuManager.RefreshMenuOptions(menuContext);
    }
}

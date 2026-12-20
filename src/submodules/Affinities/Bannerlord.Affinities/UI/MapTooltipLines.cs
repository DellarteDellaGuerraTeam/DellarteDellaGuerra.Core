using System.Collections.Generic;
using Bannerlord.Affinities.Seen;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.ViewModelCollection;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;

namespace Bannerlord.Affinities.UI;

/// <summary>
/// Puts the affinity lines into the game's own hover over a party, an army and a settlement on the map.
/// The game looks a tooltip's builder up by the type hovered, and a module may register its own
/// builder for a type (SandBox.View registers the game's when it loads). So this registers a
/// builder that runs the game's own first, untouched, and then slips the affinity lines in
/// under the owner's block, without Harmony. Only one builder can be registered for a type: a
/// mod that registers its own for parties or settlements after this one replaces both.
/// </summary>
public sealed class MapTooltipLines
{
    private const string MovieName = "PropertyBasedTooltip";
    private const string Heading = "Affinity";

    private readonly SeenLines _seenLines;
    private readonly QuietFault _quietFault;

    public MapTooltipLines(SeenLines seenLines, QuietFault quietFault)
    {
        _seenLines = seenLines;
        _quietFault = quietFault;
    }

    public void Register()
    {
        InformationManager.RegisterTooltip<MobileParty, PropertyBasedTooltipVM>(RefreshParty, MovieName);
        InformationManager.RegisterTooltip<Army, PropertyBasedTooltipVM>(RefreshArmy, MovieName);
        InformationManager.RegisterTooltip<Settlement, PropertyBasedTooltipVM>(RefreshSettlement, MovieName);
    }

    private void RefreshParty(PropertyBasedTooltipVM tooltip, object[] args)
    {
        TooltipRefresherCollection.RefreshMobilePartyTooltip(tooltip, args);

        if (args.Length > 0 && args[0] is MobileParty { IsLordParty: true } party)
        {
            Insert(tooltip, "the party hover", () => _seenLines.OfParty(party.LeaderHero?.Clan?.StringId));
        }
    }

    // A lord riding in an army is hovered as the army, not as his own party, so the army's leader speaks for it.
    private void RefreshArmy(PropertyBasedTooltipVM tooltip, object[] args)
    {
        TooltipRefresherCollection.RefreshArmyTooltip(tooltip, args);

        if (args.Length > 0 && args[0] is Army { LeaderParty: { } leaderParty })
        {
            Insert(tooltip, "the army hover", () => _seenLines.OfParty(leaderParty.LeaderHero?.Clan?.StringId));
        }
    }

    private void RefreshSettlement(PropertyBasedTooltipVM tooltip, object[] args)
    {
        TooltipRefresherCollection.RefreshSettlementTooltip(tooltip, args);

        if (args.Length > 0 && args[0] is Settlement { IsHideout: false } settlement)
        {
            Insert(tooltip, "the settlement hover", () => _seenLines.OfSeat(settlement.StringId));
        }
    }

    // The game's own lines are built above and left alone whatever happens here.
    private void Insert(PropertyBasedTooltipVM tooltip, string hook, System.Func<IReadOnlyList<MapLine>> lines)
    {
        _quietFault.Run(hook, () =>
        {
            InsertBlock(tooltip, lines());
            return true;
        }, false);
    }

    /// <summary>
    /// Adds the lines as a block of their own, headed like the game's "Owner" block, right under
    /// that block; at the end when the game drew no owner block.
    /// </summary>
    private static void InsertBlock(PropertyBasedTooltipVM tooltip, IReadOnlyList<MapLine> lines)
    {
        if (lines.Count == 0)
        {
            return;
        }

        MBBindingList<TooltipProperty> properties = tooltip.TooltipPropertyList;
        int at = UnderTheOwner(properties);
        var block = new List<TooltipProperty>
        {
            new(string.Empty, string.Empty, -1),
            new(Heading, " ", 0),
            new(string.Empty, string.Empty, 0, false, TooltipProperty.TooltipPropertyFlags.RundownSeperator)
        };

        foreach (MapLine line in lines)
        {
            block.Add(new TooltipProperty(line.Label, line.Text, 0));
        }

        for (int index = 0; index < block.Count; index++)
        {
            properties.Insert(at + index, block[index]);
        }
    }

    /// <summary>The place just past the game's owner block: its title, its rule and the named lines under it.</summary>
    private static int UnderTheOwner(MBBindingList<TooltipProperty> properties)
    {
        string owner = GameTexts.FindText("str_owner").ToString();
        int at = 0;

        while (at < properties.Count && properties[at].DefinitionLabel != owner)
        {
            at++;
        }

        if (at == properties.Count)
        {
            return properties.Count;
        }

        // The title, then the rule under it, then each line that names something.
        at += 2;

        while (at < properties.Count && !string.IsNullOrEmpty(properties[at].DefinitionLabel))
        {
            at++;
        }

        return at > properties.Count ? properties.Count : at;
    }
}

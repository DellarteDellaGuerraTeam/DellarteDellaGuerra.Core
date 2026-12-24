using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Library;
using TaleWorlds.ObjectSystem;

namespace DellarteDellaGuerra.Integration.Combat;

/// <summary>
/// Replaces a party's troops from the console, for set-piece balance battles: give the player and an
/// enemy lord exactly the rosters a test calls for, then fight it out. Heroes stay.
/// </summary>
public class RosterCommands
{
    [CommandLineFunctionality.CommandLineArgumentFunction("set_roster", "dadg")]
    public static string SetRoster(List<string> args)
    {
        if (args.Count < 3 || args.Count % 2 == 0)
        {
            return "Usage: dadg.set_roster <party id, or main> <troop id> <count> [<troop id> <count> ...]";
        }

        var party = args[0] == "main"
            ? MobileParty.MainParty
            : MobileParty.All.FirstOrDefault(p => p.StringId == args[0]);

        if (party == null)
        {
            return $"No party {args[0]}.";
        }

        var troops = new List<(CharacterObject, int)>();

        for (var i = 1; i < args.Count; i += 2)
        {
            var troop = MBObjectManager.Instance.GetObject<CharacterObject>(args[i]);

            if (troop == null || troop.IsHero || !int.TryParse(args[i + 1], out var count) || count < 1)
            {
                return $"Bad troop or count: {args[i]} {args[i + 1]}.";
            }

            troops.Add((troop, count));
        }

        var roster = party.MemberRoster;

        foreach (var element in roster.GetTroopRoster().Where(e => !e.Character.IsHero).ToList())
        {
            roster.AddToCounts(element.Character, -element.Number, woundedCount: -element.WoundedNumber);
        }

        foreach (var (troop, count) in troops)
        {
            roster.AddToCounts(troop, count);
        }

        return $"{party.Name}: " + string.Join(", ", roster.GetTroopRoster().Select(e => $"{e.Number} {e.Character.Name}"));
    }
}

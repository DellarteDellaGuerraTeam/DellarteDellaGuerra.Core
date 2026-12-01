using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace Bannerlord.Affinities.Cheats;

/// <summary>
/// Gets a test to a fight it could otherwise wait a campaign for: lists the battles in which a
/// house of the map is fighting, puts the player's party beside a party or a party beside the
/// player's, and leaves the campaign for the main menu so that a save can be loaded without the
/// keyboard.
/// </summary>
public sealed class FieldConsole
{
    /// <summary>One line for each battle on the map with a lord's party in it, nearest to the player first.</summary>
    public string Battles()
    {
        List<MapEvent> battles = Campaign.Current.MapEventManager.MapEvents
            .Where(mapEvent => !mapEvent.IsPlayerMapEvent && Parties(mapEvent).Any(party => party.LeaderHero is not null))
            .OrderBy(DistanceFromPlayer)
            .ToList();

        return battles.Count + " battles with a lord's party:\n" + string.Join("\n", battles.Select(Line));
    }

    public string GoTo(List<string> args)
    {
        MobileParty? party = args.Count < 1 ? null : MobileParty.All.FirstOrDefault(each => each.StringId == args[0]);

        if (party is null)
        {
            return "Usage: affinities.go_to <partyId>  (a party on the map, as affinities.battles lists them)";
        }

        MobileParty player = MobileParty.MainParty;

        if (player.CurrentSettlement is not null || player.MapEvent is not null || player.Army is not null)
        {
            return "Leave the settlement, the fight or the army first.";
        }

        player.Position = party.Position;

        return "Your party stands beside " + party.Name + " (" + party.StringId + ").";
    }

    /// <summary>Puts a party of the map on the spot where the player's party stands.</summary>
    public string Bring(List<string> args)
    {
        MobileParty? party = args.Count < 1 ? null : MobileParty.All.FirstOrDefault(each => each.StringId == args[0]);

        if (party is null || party == MobileParty.MainParty)
        {
            return "Usage: affinities.bring <partyId>  (a party on the map other than your own)";
        }

        if (party.CurrentSettlement is not null || party.MapEvent is not null || party.Army is not null)
        {
            return "That party is in a settlement, a fight or an army: it stays where it is.";
        }

        party.Position = MobileParty.MainParty.Position;

        return party.Name + " (" + party.StringId + ") stands beside your party.";
    }

    public string ToMainMenu()
    {
        MBGameManager.EndGame();

        return "Leaving the campaign for the main menu.";
    }

    private static float DistanceFromPlayer(MapEvent mapEvent) => MobileParty.MainParty.Position.Distance(mapEvent.Position);

    private static IEnumerable<MobileParty> Parties(MapEvent mapEvent) =>
        Side(mapEvent, BattleSideEnum.Attacker).Concat(Side(mapEvent, BattleSideEnum.Defender));

    private static IEnumerable<MobileParty> Side(MapEvent mapEvent, BattleSideEnum side) =>
        mapEvent.PartiesOnSide(side)
            .Select(party => party.Party.MobileParty)
            .Where(party => party is not null);

    private static string Line(MapEvent mapEvent) =>
        (int)DistanceFromPlayer(mapEvent) + " away | " + mapEvent.EventType
        + " | attackers " + Names(Side(mapEvent, BattleSideEnum.Attacker))
        + " | defenders " + Names(Side(mapEvent, BattleSideEnum.Defender));

    private static string Names(IEnumerable<MobileParty> parties) =>
        string.Join(", ", parties.Select(party =>
            party.StringId + " (" + (party.LeaderHero?.Clan?.StringId ?? "no lord") + ", " + party.MemberRoster.TotalManCount + " men)"));
}

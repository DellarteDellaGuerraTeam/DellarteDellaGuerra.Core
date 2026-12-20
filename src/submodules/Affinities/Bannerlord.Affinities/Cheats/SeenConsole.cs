using System.Collections.Generic;
using System.Linq;
using System.Text;
using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Seen;
using TaleWorlds.CampaignSystem.Party;

namespace Bannerlord.Affinities.Cheats;

/// <summary>
/// Prints what the map shows of the affinities, so a test can read the hovers and the "Ask who
/// holds office here" answer without pointing at anything.
/// </summary>
public sealed class SeenConsole
{
    private readonly CampaignLookup _campaignLookup;
    private readonly SeenLines _seenLines;
    private readonly WhoHoldsFactsReader _whoHoldsFactsReader;
    private readonly WhoHoldsWords _whoHoldsWords;
    private readonly KnownIds _knownIds;

    public SeenConsole(
        CampaignLookup campaignLookup,
        SeenLines seenLines,
        WhoHoldsFactsReader whoHoldsFactsReader,
        WhoHoldsWords whoHoldsWords,
        KnownIds knownIds)
    {
        _campaignLookup = campaignLookup;
        _seenLines = seenLines;
        _whoHoldsFactsReader = whoHoldsFactsReader;
        _whoHoldsWords = whoHoldsWords;
        _knownIds = knownIds;
    }

    public string PartyLines(List<string> args)
    {
        if (args.Count < 1)
        {
            return "Usage: affinities.party_lines <partyId|clanId>";
        }

        MobileParty? party = MobileParty.All.FirstOrDefault(each => each.StringId == args[0]);
        string? clanId = party is null ? args[0] : party.LeaderHero?.Clan?.StringId;

        if (party is null && !_knownIds.IsHouse(args[0]))
        {
            return "No party or house called '" + args[0] + "'."
                   + (_campaignLookup.PlayerClanId is { } playerClanId ? " Your own house is '" + playerClanId + "'." : "");
        }

        if (party is not null && !party.IsLordParty)
        {
            return party.Name + " is not a lord's party: its hover shows no affinity lines.";
        }

        return Printed(_seenLines.OfParty(clanId), "The hover over " + (party?.Name.ToString() ?? clanId) + " shows no affinity lines.");
    }

    public string SeatLines(List<string> args)
    {
        if (args.Count < 1)
        {
            return "Usage: affinities.seat_lines <settlementId>";
        }

        if (_campaignLookup.Settlement(args[0]) is null)
        {
            return NoSettlement(args[0]);
        }

        return Printed(_seenLines.OfSeat(args[0]), args[0] + " lies in no shire: its hover shows no affinity lines.");
    }

    public string WhoHolds(List<string> args)
    {
        if (args.Count < 1)
        {
            return "Usage: affinities.who_holds <settlementId>";
        }

        if (_campaignLookup.Settlement(args[0]) is null)
        {
            return NoSettlement(args[0]);
        }

        WhoHoldsFacts facts = _whoHoldsFactsReader.Read(args[0], _campaignLookup.PlayerClanId);
        var text = new StringBuilder(_whoHoldsWords.Title(facts) + "\n" + _whoHoldsWords.Text(facts));

        foreach (OfficeHeld office in _whoHoldsWords.Choices(facts))
        {
            text.Append("\nChoice " + office.OfficeId + " | " + _whoHoldsWords.ChoiceLabel(office) + " | "
                        + (_whoHoldsWords.MayPetition(office) ? "open" : "closed: " + _whoHoldsWords.ChoiceHint(office)));
        }

        return text.ToString();
    }

    private static string Printed(IReadOnlyList<MapLine> lines, string none) =>
        lines.Count == 0
            ? none
            : string.Join("\n", lines.Select(line => line.Label.Length == 0 ? line.Text : line.Label + ": " + line.Text));

    private static string NoSettlement(string id) => "No settlement called '" + id + "'.";
}

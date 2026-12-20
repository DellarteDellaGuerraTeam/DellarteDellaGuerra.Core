using System.Globalization;
using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Mustering;
using TaleWorlds.CampaignSystem.Party;

namespace Bannerlord.Affinities.Cheats;

/// <summary>
/// One line of <c>affinities.musters</c> for a called party, read from the party's own orders:
/// whether it truly rides with its lord, to him, or about other business; what the muster holds it
/// to (held, broken off and why, or not ordered); how it is judged this hour; how far it is, and
/// in what measure; and what the game has it doing, its short-term aim too.
/// </summary>
public sealed class MusterPartyReport
{
    private readonly MusterField _musterField;
    private readonly RideFactsReader _rideFactsReader;
    private readonly MusterRide _musterRide;
    private readonly MusterEscorts _musterEscorts;
    private readonly EscortSighting _escortSighting;
    private readonly MusterEscortOrders _musterEscortOrders;
    private readonly MusterWords _musterWords;

    public MusterPartyReport(
        MusterField musterField,
        RideFactsReader rideFactsReader,
        MusterRide musterRide,
        MusterEscorts musterEscorts,
        EscortSighting escortSighting,
        MusterEscortOrders musterEscortOrders,
        MusterWords musterWords)
    {
        _musterField = musterField;
        _rideFactsReader = rideFactsReader;
        _musterRide = musterRide;
        _musterEscorts = musterEscorts;
        _escortSighting = escortSighting;
        _musterEscortOrders = musterEscortOrders;
        _musterWords = musterWords;
    }

    public string Line(MobileParty party, MusterCall musterCall)
    {
        MobileParty? lordParty = _musterField.LordPartyOf(musterCall.LordClanId);
        RideFacts facts = _rideFactsReader.Read(party, musterCall);
        RideVerdict verdict = _musterRide.Judge(facts, _musterEscorts.BrokenOffFor(party.StringId));

        bool escortsLord = lordParty is not null && party.DefaultBehavior == AiBehavior.EscortParty && party.TargetParty == lordParty;
        bool inLordsSettlement = lordParty?.CurrentSettlement is not null && party.CurrentSettlement == lordParty.CurrentSettlement;
        float distance = lordParty is null ? float.MaxValue : party.Position.Distance(lordParty.Position);
        EscortSight sight = _escortSighting.Sight(escortsLord, inLordsSettlement, distance);

        return "    " + party.StringId + ": " + _musterWords.Sight(sight)
               + " | muster: " + MusterHold(party.StringId)
               + " | judged: " + _musterWords.Verdict(verdict)
               + " | " + Away(facts)
               + " | now " + _musterEscortOrders.Doing(party) + "\n";
    }

    private string MusterHold(string partyId) =>
        _musterEscorts.Holds(partyId) ? "held to their lord" :
        _musterEscorts.BrokenOffFor(partyId) is { } reason ? "broke off, " + _musterWords.Verdict(reason) :
        "not ordered";

    private static string Away(RideFacts facts) =>
        facts.RouteDistance is { } distance
            ? distance.ToString("0", CultureInfo.InvariantCulture) + " map units " + (facts.ByRoad ? "of travel away" : "away in a straight line")
            : "no way to their lord";
}

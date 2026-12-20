using System;
using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Behaviours;
using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Retaining.Port;

namespace Bannerlord.Affinities.Seen;

/// <summary>
/// The lines the map and the encyclopedia show, by id, for the hooks the game calls. Nothing is
/// shown before the shires are mustered, nor for a clan that is not a house of a realm, and a
/// fault shows nothing rather than reach the game.
/// </summary>
public sealed class SeenLines
{
    private static readonly IReadOnlyList<MapLine> Nothing = Array.Empty<MapLine>();

    private readonly Muster _muster;
    private readonly CampaignLookup _campaignLookup;
    private readonly IHouseholds _households;
    private readonly IOverlords _overlords;
    private readonly HouseFactsReader _houseFactsReader;
    private readonly PartyLinesWords _partyLinesWords;
    private readonly HouseRecordWords _houseRecordWords;
    private readonly SeatFactsReader _seatFactsReader;
    private readonly SeatLinesWords _seatLinesWords;
    private readonly QuietFault _quietFault;

    public SeenLines(
        Muster muster,
        CampaignLookup campaignLookup,
        IHouseholds households,
        IOverlords overlords,
        HouseFactsReader houseFactsReader,
        PartyLinesWords partyLinesWords,
        HouseRecordWords houseRecordWords,
        SeatFactsReader seatFactsReader,
        SeatLinesWords seatLinesWords,
        QuietFault quietFault)
    {
        _muster = muster;
        _campaignLookup = campaignLookup;
        _households = households;
        _overlords = overlords;
        _houseFactsReader = houseFactsReader;
        _partyLinesWords = partyLinesWords;
        _houseRecordWords = houseRecordWords;
        _seatFactsReader = seatFactsReader;
        _seatLinesWords = seatLinesWords;
        _quietFault = quietFault;
    }

    /// <summary>The lines under a lord's party, by the house its leader belongs to.</summary>
    public IReadOnlyList<MapLine> OfParty(string? clanId) =>
        _quietFault.Run("the party hover", () => IsHouse(clanId)
            ? _partyLinesWords.Lines(_houseFactsReader.Read(clanId!, _campaignLookup.PlayerClanId))
            : Nothing, Nothing);

    public IReadOnlyList<MapLine> OfSeat(string settlementId) =>
        _quietFault.Run("the settlement hover", () =>
        {
            SeatFacts? seat = _muster.IsReady ? _seatFactsReader.Read(settlementId, _campaignLookup.PlayerClanId) : null;

            return seat is null ? Nothing : _seatLinesWords.Lines(seat);
        }, Nothing);

    public IReadOnlyList<MapLine> OfHouse(string clanId) =>
        _quietFault.Run("the house's encyclopedia page", () => IsHouse(clanId)
            ? _houseRecordWords.ForHouse(_houseFactsReader.Read(clanId, _campaignLookup.PlayerClanId))
            : Nothing, Nothing);

    public IReadOnlyList<MapLine> OfPerson(string heroId) =>
        _quietFault.Run("the hero's encyclopedia page", () =>
        {
            string? clanId = _households.ClanOf(heroId);

            return IsHouse(clanId)
                ? _houseRecordWords.ForPerson(
                    _houseFactsReader.Read(clanId!, _campaignLookup.PlayerClanId), _households.HeadOf(clanId!) == heroId)
                : Nothing;
        }, Nothing);

    /// <summary>A house of the realms, as the weekly rounds count them, or the player's own; not a band of outlaws.</summary>
    private bool IsHouse(string? clanId) =>
        _muster.IsReady
        && clanId is not null
        && _households.HeadOf(clanId) is not null
        && (clanId == _campaignLookup.PlayerClanId || _overlords.GetHouses().Contains(clanId));
}

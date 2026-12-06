using System;
using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Domain.Retaining.Port;
using Bannerlord.Affinities.Domain.Standing;

namespace Bannerlord.Affinities.Cheats;

/// <summary>
/// Sets the stage among the houses of the map from the console: puts the player or the head of a
/// house on a rung, writes down a battle a house won at its lord's side, and lists the houses of
/// a degree.
/// </summary>
public sealed class HouseConsole
{
    private readonly CampaignLookup _campaignLookup;
    private readonly IHouseholds _households;
    private readonly IOverlords _overlords;
    private readonly IVictoryRoll _victoryRoll;
    private readonly IPeerage _peerage;
    private readonly Affinity _affinity;
    private readonly StandingLadder _standingLadder;
    private readonly DignityRoll _dignityRoll;
    private readonly KnownIds _knownIds;

    public HouseConsole(
        CampaignLookup campaignLookup,
        IHouseholds households,
        IOverlords overlords,
        IVictoryRoll victoryRoll,
        IPeerage peerage,
        Affinity affinity,
        StandingLadder standingLadder,
        DignityRoll dignityRoll,
        KnownIds knownIds)
    {
        _campaignLookup = campaignLookup;
        _households = households;
        _overlords = overlords;
        _victoryRoll = victoryRoll;
        _peerage = peerage;
        _affinity = affinity;
        _standingLadder = standingLadder;
        _dignityRoll = dignityRoll;
        _knownIds = knownIds;
    }

    /// <summary>
    /// Puts the player on a rung of the ladder. The ladder ends at baron: the ranks above come
    /// with titles, not with a place on it. A baron's rung is held with a title, so the answer
    /// says that it lapses when his house holds none.
    /// </summary>
    public string SetRank(List<string> args)
    {
        if (args.Count < 1 || !IsADegree(args[0], out Dignity rank) || rank > Dignity.Baron)
        {
            return "Usage: affinities.set_rank <"
                   + string.Join("|", Enum.GetNames(typeof(Dignity)).Take((int)Dignity.Baron + 1)) + ">";
        }

        _standingLadder.Place(_campaignLookup.PlayerHeroId!, rank, _campaignLookup.Today);

        return "You are now " + _standingLadder.RankOf(_campaignLookup.PlayerHeroId!) + "."
               + LapseNote(rank, _campaignLookup.PlayerClanId!);
    }

    /// <summary>
    /// Puts the head of a house on a rung. An id that names no house is refused on its own: it is
    /// not a mistake of usage.
    /// </summary>
    public string SetHouseRank(List<string> args)
    {
        if (args.Count >= 1 && !_knownIds.IsHouse(args[0]))
        {
            return _knownIds.NoHouse(args[0]);
        }

        if (args.Count < 2 || !IsADegree(args[1], out Dignity rank))
        {
            return "Usage: affinities.set_house_rank <clanId> <" + string.Join("|", Enum.GetNames(typeof(Dignity)))
                   + ">  (the house must have a head; a title it holds still counts above the rank; Baron or above"
                   + " lapses to Knight at the next daily tick, within 24 hours, unless the house holds a title)";
        }

        string headId = _households.HeadOf(args[0])!;
        _standingLadder.Place(headId, rank, _campaignLookup.Today);

        return "The head of " + args[0] + " stands as " + _standingLadder.RankOf(headId) + "; the house reads as "
               + _dignityRoll.Of(args[0]) + "'s." + LapseNote(rank, args[0]);
    }

    /// <summary>Writes down that the house won a battle today at the side of the lord whose livery it wears.</summary>
    public string HouseVictory(List<string> args)
    {
        if (args.Count >= 1 && !_knownIds.IsHouse(args[0]))
        {
            return _knownIds.NoHouse(args[0]);
        }

        string? lordClanId = args.Count < 1 ? null : _affinity.LordOf(args[0]);

        if (lordClanId is null)
        {
            return "Usage: affinities.house_victory <retainerClanId>  (the house must wear a lord's livery)";
        }

        _victoryRoll.Save(new SharedVictory(args[0], lordClanId, _campaignLookup.Today));

        return args[0] + " won a battle today at the side of " + lordClanId + ".";
    }

    public string Houses(List<string> args)
    {
        if (args.Count < 1 || !IsADegree(args[0], out Dignity rank))
        {
            return "Usage: affinities.houses <" + string.Join("|", Enum.GetNames(typeof(Dignity))) + ">";
        }

        List<string> houses = _overlords.GetHouses().Where(clanId => _dignityRoll.Of(clanId) == rank).ToList();

        return houses.Count + " of " + _overlords.GetHouses().Count + " houses are " + rank + "'s houses:\n"
               + string.Join("\n", houses.Select(clanId => clanId + " | lord " + (_affinity.LordOf(clanId) ?? "-")));
    }

    /// <summary>
    /// What an answer that sets a rank adds about its lapse: a baron's rung or above is held with a
    /// title, so the note is given only when the house holds none. The game's day turns every 24
    /// hours counted from the hour the campaign began, not at midnight.
    /// </summary>
    public string LapseNote(Dignity rank, string clanId) =>
        rank >= Dignity.Baron && _peerage.PeerageOf(clanId) is null
            ? " Without a title the rank lapses to Knight at the next daily tick: within 24 hours, not at midnight."
            : string.Empty;

    // Enum.TryParse takes any number for a degree, "4" as readily as "99", so a degree is known by its name.
    private bool IsADegree(string text, out Dignity rank)
    {
        rank = default;

        return Enum.GetNames(typeof(Dignity)).Contains(text, StringComparer.OrdinalIgnoreCase)
               && Enum.TryParse(text, true, out rank);
    }
}

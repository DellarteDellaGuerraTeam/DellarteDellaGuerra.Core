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
/// Sets the stage among the houses of the map from the console: puts the head of a house on a
/// rung, writes down a battle a house won at its lord's side, and lists the houses of a degree.
/// </summary>
public sealed class HouseConsole
{
    private readonly CampaignLookup _campaignLookup;
    private readonly IHouseholds _households;
    private readonly IOverlords _overlords;
    private readonly IVictoryRoll _victoryRoll;
    private readonly Affinity _affinity;
    private readonly StandingLadder _standingLadder;
    private readonly DignityRoll _dignityRoll;

    public HouseConsole(
        CampaignLookup campaignLookup,
        IHouseholds households,
        IOverlords overlords,
        IVictoryRoll victoryRoll,
        Affinity affinity,
        StandingLadder standingLadder,
        DignityRoll dignityRoll)
    {
        _campaignLookup = campaignLookup;
        _households = households;
        _overlords = overlords;
        _victoryRoll = victoryRoll;
        _affinity = affinity;
        _standingLadder = standingLadder;
        _dignityRoll = dignityRoll;
    }

    public string SetHouseRank(List<string> args)
    {
        string? headId = args.Count < 1 ? null : _households.HeadOf(args[0]);

        if (args.Count < 2 || headId is null || !IsADegree(args[1], out Dignity rank))
        {
            return "Usage: affinities.set_house_rank <clanId> <" + string.Join("|", Enum.GetNames(typeof(Dignity)))
                   + ">  (the house must have a head; a title it holds still counts above the rank)";
        }

        _standingLadder.Place(headId, rank, _campaignLookup.Today);

        return "The head of " + args[0] + " stands as " + _standingLadder.RankOf(headId) + "; the house reads as "
               + _dignityRoll.Of(args[0]) + "'s.";
    }

    /// <summary>Writes down that the house won a battle today at the side of the lord whose livery it wears.</summary>
    public string HouseVictory(List<string> args)
    {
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

    // Enum.TryParse takes any number for a degree, so "99" must be turned away by name.
    private bool IsADegree(string text, out Dignity rank) =>
        Enum.TryParse(text, true, out rank) && Enum.IsDefined(typeof(Dignity), rank);
}

using System;
using System.Collections.Generic;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Jurisdiction.Port;
using Bannerlord.Affinities.Domain.Patronage.Port;
using Bannerlord.Affinities.Domain.Retaining.Port;
using Bannerlord.Affinities.Domain.Standing.Port;

namespace Bannerlord.Affinities.Api;

/// <summary>
/// What a host mod tells the affinities module about its world, and what it may ask in return.
/// Everything the host supplies is optional: without it the module reads the game's own fiefs,
/// with one royal shire per town or castle and no baronies to promise.
/// </summary>
public interface IAffinitiesApi
{
    /// <summary>Supplies the shires: their seats, who governs each, and which are palatine or a bishop's.</summary>
    void SetShires(IShireProvider shireProvider);

    /// <summary>Supplies which houses hold a peerage, and of what degree.</summary>
    void SetPeerage(IPeerage peerage);

    /// <summary>
    /// Supplies the houses that open a campaign as esquire's houses. Without it every house that
    /// holds no title is a knight's house.
    /// </summary>
    void SetLesserGentry(ILesserGentry lesserGentry);

    /// <summary>Supplies the feudal overlord of each house, from which the starting affinities are seeded.</summary>
    void SetOverlords(IOverlords overlords);

    /// <summary>Supplies the baronies a lord can promise, and grants them when a promise is kept.</summary>
    void SetBaronies(IBaronies baronies);

    /// <summary>Supplies the private war each house is fighting, if any.</summary>
    void SetFeuds(IFeuds feuds);

    /// <summary>Supplies whether two houses of one realm are at private war with each other.</summary>
    void SetPrivateHostilities(Func<string, string, bool> areEnemies);

    /// <summary>Supplies which villages are church land, whose manors no layman can buy.</summary>
    void SetChurchLands(Func<string, bool> isChurchLand);

    /// <summary>The house that retains this one by indenture, or null when it wears no livery.</summary>
    string? GetLordOf(string clanId);

    /// <summary>A number that changes whenever any house gains, changes or loses its lord.</summary>
    long AffinityRevision { get; }

    /// <summary>The houses this one retains directly.</summary>
    IReadOnlyList<string> GetRetainersOf(string clanId);

    /// <summary>The degree of the house: its head's rank on the ladder, or its peerage if higher.</summary>
    Dignity GetDegreeOf(string clanId);

    /// <summary>The house whose power dominates the shire, or null when it is contested or unknown.</summary>
    string? GetDominantHouseOf(string shireId);

    /// <summary>
    /// Tells the module a private war is over, so lords are judged by it and promises made on it
    /// fall due. Pass the houses that led each side; pass two empty lists for a white peace.
    /// </summary>
    void NotifyWarEnded(string warId, IReadOnlyCollection<string> winnerClanIds, IReadOnlyCollection<string> loserClanIds);

    /// <summary>Raised when a hero changes degree: hero id, previous degree, new degree.</summary>
    event Action<string, Dignity, Dignity> RankChanged;
}

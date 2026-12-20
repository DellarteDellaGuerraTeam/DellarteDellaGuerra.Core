using System.Collections.Generic;
using System.Linq;

namespace Bannerlord.Affinities.Domain.Mustering;

public enum MusterCause
{
    /// <summary>The lord leads a side of a private war.</summary>
    PrivateWar,

    /// <summary>The player, as a lord, calls out his own men.</summary>
    PlayerCall,

    /// <summary>Staged from the console for a lord who has no private war: it runs its days and is judged by nobody.</summary>
    Console
}

/// <summary>Where the player stands with a muster of the lord whose livery he wears.</summary>
public enum SummonsState
{
    NotSummoned,
    Awaited,
    Answered,
    Shirked
}

/// <summary>
/// A lord's call to his affinity: who called, why, until when, which houses were called out and
/// which of them have stood in a battle at his side since. The player's own summons is kept here
/// too, when he wears the lord's livery, with the hour it was last weighed, so that time in which
/// nobody could have answered it is given back. <see cref="RodeClanIds"/> are the called houses
/// that were ever free to ride to him: only those can have been called out for nothing.
/// </summary>
public sealed record MusterCall(
    string LordClanId,
    MusterCause Cause,
    string? WarId,
    string? EnemyClanId,
    float StartDay,
    float EndDay,
    IReadOnlyList<string> CalledClanIds,
    IReadOnlyList<string> BattleClanIds,
    SummonsState PlayerSummons,
    float AnswerByDay)
{
    public IReadOnlyList<string> RodeClanIds { get; init; } = new List<string>();

    /// <summary>When the summons was last weighed; a muster saved before this was kept reads as its first day.</summary>
    public float SummonsWeighedDay { get; init; }

    public bool Calls(string clanId) => CalledClanIds.Contains(clanId);

    public bool Rode(string clanId) => RodeClanIds.Contains(clanId);

    public bool SawBattle(string clanId) => BattleClanIds.Contains(clanId);

    public MusterCall WithCalled(IEnumerable<string> clanIds) =>
        this with { CalledClanIds = CalledClanIds.Concat(clanIds).Distinct().ToList() };

    public MusterCall WithoutCalled(string clanId) =>
        this with { CalledClanIds = CalledClanIds.Where(called => called != clanId).ToList() };

    public MusterCall WithRider(string clanId) =>
        this with { RodeClanIds = RodeClanIds.Append(clanId).Distinct().ToList() };

    public MusterCall WithBattle(IEnumerable<string> clanIds) =>
        this with { BattleClanIds = BattleClanIds.Concat(clanIds).Distinct().ToList() };
}

/// <summary>A muster the player was summoned to and did not answer in time.</summary>
public sealed record MusterShirk(string LordClanId, float Day);

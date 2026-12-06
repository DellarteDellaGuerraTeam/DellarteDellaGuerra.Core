using Bannerlord.Affinities.Domain.Common;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// How the player stands with the lord he is speaking to, as far as it decides what he may ask:
/// whether the lord heads his house, whether the player soldiers for him or wears his livery,
/// whether the lord is of higher degree and makes knights, and the player's own rung.
/// </summary>
public readonly record struct TalkFacts(
    bool IsHeadOfHouse,
    bool IsEnlisted,
    bool MaySoldier,
    bool SoldiersForHim,
    bool RetainedByHim,
    bool LordIsGreater,
    bool MakesKnights,
    Dignity Rank);

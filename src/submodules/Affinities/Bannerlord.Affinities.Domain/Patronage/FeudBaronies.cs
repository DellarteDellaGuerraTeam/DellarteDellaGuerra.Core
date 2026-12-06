using System;
using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Patronage.Port;

namespace Bannerlord.Affinities.Domain.Patronage;

/// <summary>
/// A lord weighs every private war he leads for a barony to promise, in the order the host gives
/// them, and promises from the first enemy who holds a barony of his own realm. When no enemy
/// does, his answer is given on the war that tells most: an enemy of his own realm who holds only
/// the title his house is known by, then an enemy whose barony lies abroad, then any enemy at all.
/// </summary>
public sealed class FeudBaronies
{
    private readonly IFeuds _feuds;
    private readonly IBaronies _baronies;
    private readonly BaronyRealm _baronyRealm;

    public FeudBaronies(IFeuds feuds, IBaronies baronies, BaronyRealm baronyRealm)
    {
        _feuds = feuds;
        _baronies = baronies;
        _baronyRealm = baronyRealm;
    }

    public IReadOnlyList<Feud> FeudsOf(string patronClanId) => _feuds.FeudsOf(patronClanId);

    /// <summary>
    /// The first of the lord's wars whose enemy holds a barony he could give, leaving out a war
    /// whose barony is passed over; null when there is none.
    /// </summary>
    public Feud? FirstGivable(string patronClanId, Func<Feud, string, bool> passedOver)
    {
        foreach (Feud feud in FeudsOf(patronClanId))
        {
            string? titleId = TitleOn(patronClanId, feud);

            if (titleId is not null && _baronyRealm.LiesInRealmOf(titleId, patronClanId) && !passedOver(feud, titleId))
            {
                return feud;
            }
        }

        return null;
    }

    /// <summary>The war the lord answers a request for a promise on, or null when he is at peace.</summary>
    public Feud? MostTelling(string patronClanId)
    {
        IReadOnlyList<Feud> feuds = FeudsOf(patronClanId);

        if (feuds.Count == 0)
        {
            return null;
        }

        return FirstGivable(patronClanId, (_, _) => false)
               ?? feuds.Where(feud => _baronies.HoldsOnlyHouseTitle(feud.EnemyClanId)).Cast<Feud?>().FirstOrDefault()
               ?? feuds.Where(feud => TitleOn(patronClanId, feud) is not null).Cast<Feud?>().FirstOrDefault()
               ?? feuds[0];
    }

    /// <summary>
    /// Whether the lord has two or more enemies and every one of them holds only the title his house
    /// is known by, so that the lord speaks of them all at once. With a single war he names the house.
    /// </summary>
    public bool EveryEnemyHoldsOnlyHouseTitle(string patronClanId)
    {
        IReadOnlyList<Feud> feuds = FeudsOf(patronClanId);

        return feuds.Count > 1 &&feuds.All(feud => _baronies.HoldsOnlyHouseTitle(feud.EnemyClanId));
    }

    /// <summary>The barony of the enemy's the lord could award on the war, wherever it lies, or null.</summary>
    public string? TitleOn(string patronClanId, Feud feud) => _baronies.FindPromisable(patronClanId, feud.EnemyClanId);
}

using System;
using System.Collections.Generic;
using System.Linq;

namespace DellarteDellaGuerra.Integration.Affinities;

/// <summary>
/// The villages the village liberties have taken for themselves. A claimed village is a seat of
/// its liberty and of no other shire, so the town or castle it is bound to does not bring it into
/// its own shire. That keeps every village in one shire only.
/// </summary>
public sealed class VillageClaims
{
    private readonly HashSet<string> _claimedVillageIds;

    public VillageClaims(IEnumerable<ShireSketch> sketches)
    {
        _claimedVillageIds = new HashSet<string>(
            sketches.SelectMany(sketch => sketch.VillageIds), StringComparer.Ordinal);
    }

    /// <summary>The villages bound to a seat that no liberty has claimed, in the order given.</summary>
    public IReadOnlyList<string> Unclaimed(IEnumerable<string> boundVillageIds) =>
        boundVillageIds.Where(villageId => !_claimedVillageIds.Contains(villageId)).ToList();
}

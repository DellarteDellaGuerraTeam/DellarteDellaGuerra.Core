using System.Collections.Generic;
using System.Linq;

namespace DellarteDellaGuerra.Domain.Quests
{
    /// <summary>
    /// The vanilla Lesser Noble Revolt quest takes the first tier 5 and the first tier 6 troop of the
    /// quest giver's elite troop tree, and throws when either tier is missing. DADG's Scottish elite
    /// tree stops at tier 5, so the quest may only be offered when both tiers exist.
    /// </summary>
    public sealed class LesserNobleRevoltTroopRequirement
    {
        private const int LeaderTier = 5;
        private const int RetinueTier = 6;

        public bool IsMetBy(IEnumerable<int> eliteTreeTiers)
        {
            var tiers = eliteTreeTiers.ToList();

            return tiers.Contains(LeaderTier) && tiers.Contains(RetinueTier);
        }
    }
}

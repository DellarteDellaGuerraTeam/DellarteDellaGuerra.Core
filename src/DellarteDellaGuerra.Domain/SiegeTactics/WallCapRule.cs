using System;

namespace DellarteDellaGuerra.Domain.SiegeTactics
{
    /// <summary>
    /// An experiment: wall fights in DADG sieges grow into blobs of a hundred men or more on a few
    /// metres of wall walk, which is slow to fight through and to watch. A cap keeps a limited number
    /// of each side on a lane's wall: attackers stop climbing while the cap stands on the wall, and
    /// defenders beyond the cap wait below, one going up for each man lost on the wall, so the fight
    /// breathes. A cap of 0 turns it off.
    ///
    /// Defenders are let go by what stands on the wall, not by what the lane has left: counted by
    /// the lane's total, Lincoln's right lane kept 47 men below while its wall fell, its few free
    /// men fighting elsewhere (run 79). A man let go counts as on the wall while he climbs to it, or
    /// every tick of the climb would let another go.
    /// </summary>
    public sealed class WallCapRule
    {
        public bool MayClimb(int attackersOnTheWall, int attackerCap)
        {
            return attackerCap <= 0 || attackersOnTheWall < attackerCap;
        }

        public int DefendersToLetGo(int onTheWallOrClimbing, int heldBack, int defenderCap, bool laneIsUnderAttack)
        {
            if (defenderCap <= 0)
            {
                return heldBack;
            }

            return laneIsUnderAttack ? Math.Min(heldBack, Math.Max(0, defenderCap - onTheWallOrClimbing)) : 0;
        }

        public int DefendersToHoldBack(int freeDefenders, int onTheWallOrClimbing, int defenderCap, bool laneIsUnderAttack)
        {
            if (defenderCap <= 0 || laneIsUnderAttack && onTheWallOrClimbing < defenderCap)
            {
                return 0;
            }

            return Math.Max(0, freeDefenders - defenderCap);
        }
    }
}

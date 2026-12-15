using System;

namespace DellarteDellaGuerra.Domain.SiegeTactics
{
    /// <summary>
    /// Wall fights in DADG sieges grew into blobs of a hundred men or more on a few metres of wall
    /// walk, slow to fight through and to watch. A cap keeps a limited number of each side on a
    /// lane's wall, and the fight breathes: a man goes up for each one lost. A cap of 0 turns it off.
    ///
    /// The cap is a budget of the men on the wall and the men on their way to it: an attacker sent
    /// to a ladder or on its rungs, a defender of the lane walking up. Counting the wall alone, every
    /// ladder kept sending its climbers once the wall had its cap, and 40 became 48-82 (run 87).
    /// </summary>
    public sealed class WallCapRule
    {
        private const int SmallestCap = 10;

        /// <summary>
        /// A lane's cap for each side, from the walkable wall walk where its men are counted: the
        /// area shared by both sides, a man of either side for each squareMetresPerMan, never above
        /// the configured cap. A flat 40 a side crammed
        /// cramped walls such as Framlingham's left ladders, about 85 m2 against 140-170 at Norwich.
        /// </summary>
        public int CapForTheSpace(float wallSquareMetres, int configuredCap, float squareMetresPerMan)
        {
            if (configuredCap <= 0 || squareMetresPerMan <= 0f)
            {
                return 0;
            }

            return Math.Min(configuredCap, Math.Max(SmallestCap, (int)(wallSquareMetres / (2f * squareMetresPerMan))));
        }

        /// <summary>
        /// Whether defenders are held back at all. Once the outer gate is open the fight is inside the
        /// walls: vanilla moved the lanes' melee formations between the wall and the court every ten
        /// seconds, and up to 59 men stayed parked at the reserve for 80 s (run 89).
        /// </summary>
        public bool HoldsDefenders(int defenderCap, bool outerGateIsOpen)
        {
            return defenderCap > 0 && !outerGateIsOpen;
        }

        /// <summary>How many more men of a side may be sent up to the lane's wall.</summary>
        public int RoomOnTheWall(int onTheWall, int onTheirWay, int cap)
        {
            if (cap <= 0)
            {
                return int.MaxValue;
            }

            return Math.Max(0, cap - onTheWall - onTheirWay);
        }

        /// <summary>How many of the defenders on their way up go back to wait below.</summary>
        public int DefendersToHoldBack(int onTheWall, int onTheirWay, int cap)
        {
            if (cap <= 0)
            {
                return 0;
            }

            return Math.Min(onTheirWay, Math.Max(0, onTheWall + onTheirWay - cap));
        }
    }
}

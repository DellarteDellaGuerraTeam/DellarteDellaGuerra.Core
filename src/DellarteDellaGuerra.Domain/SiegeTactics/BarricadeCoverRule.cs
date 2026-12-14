using System;
using System.Collections.Generic;

namespace DellarteDellaGuerra.Domain.SiegeTactics
{
    /// <summary>
    /// Where a ladder lane's waiting men take cover: behind the siege barricades on the lane's side of
    /// the castle, a few ranks deep, so that the lane's archers keep room to shoot and move. A
    /// barricade's places fill before the next barricade's; whoever finds no place stands in the
    /// ranks at the lane's waiting spot.
    /// </summary>
    public sealed class BarricadeCoverRule
    {
        // 2 to 4 ranks behind each barricade: deep enough to shelter a squad, shallow enough to leave
        // room round it.
        private const int Ranks = 4;
        private const float SpacingMetres = 1f;
        // The first rank stands 2 m back from the barricade's centre, about 1.5 m behind it, leaving its
        // foot to the archers who shoot over it: at 1 m, Lancaster's infantry would have stood in the
        // archers' places behind its pavises. At 4 m the men stood too far back to look sheltered.
        private const float FirstRankMetres = 2f;
        // Further out, a barricade is no longer on the lane's way to its ladders.
        private const float ReachMetres = 60f;
        // The ranks run a metre past each end of the barricade.
        private const float OverhangMetres = 1f;

        /// <summary>
        /// True when a barricade shelters this lane: near its waiting spot, on the waiting spot's side
        /// of the ladders (not inside the castle), and nearer this waiting spot than any other lane's.
        /// </summary>
        public bool IsCoverFor((float X, float Y) barricade, (float X, float Y) waitingSpot, (float X, float Y) ladders,
            float metresToNearestOtherWaitingSpot)
        {
            var metresToSpot = Metres(barricade, waitingSpot);
            var outward = (waitingSpot.X - ladders.X) * (barricade.X - ladders.X) + (waitingSpot.Y - ladders.Y) * (barricade.Y - ladders.Y);

            return metresToSpot <= ReachMetres && outward > 0 && metresToSpot < metresToNearestOtherWaitingSpot;
        }

        /// <summary>
        /// The places back from a barricade, away from the ladders: rank by rank, a man every metre along
        /// the barricade's width. A place's Arc is its rank, as in LadderQueueRule.
        /// </summary>
        public IReadOnlyList<(float X, float Y, int Arc)> Places((float X, float Y) barricade, (float X, float Y) ladders,
            float widthMetres)
        {
            var towardX = ladders.X - barricade.X;
            var towardY = ladders.Y - barricade.Y;
            var length = Math.Sqrt(towardX * towardX + towardY * towardY);
            var (forwardX, forwardY) = length > 0 ? (towardX / length, towardY / length) : (1d, 0d);
            var (rightX, rightY) = (forwardY, -forwardX);
            var perRank = Math.Max(1, (int)((widthMetres + 2 * OverhangMetres) / SpacingMetres));
            var places = new List<(float X, float Y, int Arc)>();

            for (var rank = 0; rank < Ranks; rank++)
            {
                var back = FirstRankMetres + rank * SpacingMetres;

                for (var man = 0; man < perRank; man++)
                {
                    var across = (man - (perRank - 1) / 2d) * SpacingMetres;
                    places.Add(((float)(barricade.X + rightX * across - forwardX * back),
                        (float)(barricade.Y + rightY * across - forwardY * back), rank));
                }
            }

            return places;
        }

        private static float Metres((float X, float Y) a, (float X, float Y) b)
        {
            var x = a.X - b.X;
            var y = a.Y - b.Y;

            return (float)Math.Sqrt(x * x + y * y);
        }
    }
}

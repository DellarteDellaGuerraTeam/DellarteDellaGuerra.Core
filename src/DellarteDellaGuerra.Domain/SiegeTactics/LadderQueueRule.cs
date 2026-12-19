using System;
using System.Collections.Generic;
using System.Linq;

namespace DellarteDellaGuerra.Domain.SiegeTactics
{
    /// <summary>
    /// Where the men waiting at a raised ladder stand, and when they move. A waiting man keeps his
    /// place; he only steps into the place in front of him once it empties, as in vanilla's ladder
    /// queue. DADG's earlier rows handed the places out again every 3 s, by each man's rank in
    /// distance to the foot, and 8 to a row 1.5 m apart from 8 m past the base: the whole crowd kept
    /// walking back and forth, 20 to 55 m from the feet.
    ///
    /// The places lie in arcs round the ladder's base, out from the wall, nearest first, like
    /// vanilla's queue, with an aisle to the foot left clear: 300 men fit within 14 m.
    ///
    /// Only a short queue waits at the foot. Every man of a lane queued there made one crowd at the
    /// ladder feet. The rest of the formation stands in ranks at the lane's waiting spot, where
    /// vanilla's infantry waits for the ladders, and men leave it only to refill the queue.
    /// </summary>
    public sealed class LadderQueueRule
    {
        // The first arc leaves the ladder's foot to its climbers.
        private const float FirstArcMetres = 3f;
        // Vanilla's attacker queue packs its men 0.8 m apart in arcs 0.8 m apart.
        private const float ArcStepMetres = 0.8f;
        private const float SpacingMetres = 0.8f;

        // Half the aisle left clear straight out from the foot. At Brougham's L213 the queue stood on the
        // slope in front of the ladder's one-metre entry, and its climbers stood 3 s and more pushing
        // through: 2 or 3 men on the ladder against 6 on its partner, whose queue stood off to one side.
        private const float AisleHalfMetres = 0.8f;

        // Vanilla's attacker queue spreads its arcs over three quarters of a half turn each side.
        private const float ArcRadians = (float)(Math.PI * 3 / 4);

        // The first arc and part of the next: enough to keep a ladder fed while the next men walk
        // up from the waiting spot.
        private const int QueueAtTheFoot = 12;

        // The ranks at the waiting spot: a man every 1.2 m, rows 1.2 m apart, wide enough to keep the
        // lane about 4 ranks deep (the user's 2 to 4), so its archers keep room to shoot and move.
        private const float RankSpacingMetres = 1.2f;
        private const float NarrowestRankMetres = 8f;
        private const float WidestRankMetres = 60f;
        private const int RanksDeep = 4;

        /// <summary>
        /// <paramref name="count"/> places round a ladder's base, arc by arc out from it: the first
        /// arc's places first, each arc centred on the way out from the wall.
        /// </summary>
        public IReadOnlyList<(float X, float Y, int Arc)> ArcPlaces((float X, float Y) foot, (float X, float Y) outward, int count)
        {
            var places = new List<(float X, float Y, int Arc)>();
            var heading = Math.Atan2(outward.Y, outward.X);

            for (var arc = 0; places.Count < count; arc++)
            {
                var radius = FirstArcMetres + arc * ArcStepMetres;
                var men = (int)(ArcRadians * radius / SpacingMetres) + 1;

                for (var man = 0; man < men && places.Count < count; man++)
                {
                    var angle = heading - ArcRadians / 2 + ArcRadians * man / (men - 1);

                    if (Math.Abs(Math.Sin(angle - heading) * radius) < AisleHalfMetres)
                    {
                        continue;
                    }

                    places.Add(((float)(foot.X + Math.Cos(angle) * radius), (float)(foot.Y + Math.Sin(angle) * radius), arc));
                }
            }

            return places;
        }

        /// <summary>
        /// The free place nearest a man joining the queue, or -1 when every place is taken. A man
        /// joining from far off takes a place at the back, and nobody crosses the crowd.
        /// </summary>
        public int PlaceFor(IReadOnlyList<(float X, float Y, int Arc)> places, IReadOnlyCollection<int> taken, (float X, float Y) man)
        {
            return Enumerable.Range(0, places.Count)
                .Where(place => !taken.Contains(place))
                .OrderBy(place => SquaredMetres(places[place], man))
                .DefaultIfEmpty(-1)
                .First();
        }

        /// <summary>
        /// The free place nearest a man joining the ranks, or -1 when every place is taken. Men with
        /// shields stand in front: a shield-bearer takes the frontmost rank that has a free place,
        /// and a man without one keeps out of the front rank while there is room behind it.
        /// </summary>
        public int PlaceFor(IReadOnlyList<(float X, float Y, int Arc)> places, IReadOnlyCollection<int> taken, (float X, float Y) man,
            bool hasShield)
        {
            var free = Enumerable.Range(0, places.Count).Where(place => !taken.Contains(place)).ToList();

            if (free.Count == 0)
            {
                return -1;
            }

            var frontRank = free.Min(place => places[place].Arc);
            var behindFront = free.Where(place => places[place].Arc > 0).ToList();
            var allowed = hasShield
                ? free.Where(place => places[place].Arc == frontRank).ToList()
                : behindFront.Count > 0 ? behindFront : free;

            return allowed.OrderBy(place => SquaredMetres(places[place], man)).First();
        }

        /// <summary>
        /// The taken place whose man steps into an emptied place: the nearest one on the next arc out
        /// that has anyone on it, or -1 when nobody stands further out. Each man moves about a metre.
        /// </summary>
        public int StepInto(IReadOnlyList<(float X, float Y, int Arc)> places, IReadOnlyCollection<int> taken, int emptied)
        {
            var empty = places[emptied];

            return taken
                .Where(place => places[place].Arc > empty.Arc)
                .OrderBy(place => places[place].Arc)
                .ThenBy(place => SquaredMetres(places[place], (empty.X, empty.Y)))
                .DefaultIfEmpty(-1)
                .First();
        }

        /// <summary>How many more men should join a ladder's queue at its foot.</summary>
        public int MenToQueue(int queued)
        {
            return Math.Max(0, QueueAtTheFoot - queued);
        }

        /// <summary>
        /// How wide a lane's ranks stand: the scene's wait position width, or wider when the lane's
        /// men would otherwise stand more than 4 ranks deep.
        /// </summary>
        public float RankWidth(float sceneWidthMetres, int men)
        {
            var width = Math.Max(sceneWidthMetres, (float)Math.Ceiling(men / (double)RanksDeep) * RankSpacingMetres);

            return Math.Min(WidestRankMetres, Math.Max(NarrowestRankMetres, width));
        }

        /// <summary>
        /// <paramref name="count"/> places in ranks at a lane's waiting spot: the front rank through
        /// <paramref name="front"/>, square to the way to the wall, the next ranks behind it. A place's
        /// Arc is its rank, so that PlaceFor and StepInto work on the ranks as on the arcs.
        /// </summary>
        public IReadOnlyList<(float X, float Y, int Arc)> RankPlaces((float X, float Y) front, (float X, float Y) towardWall,
            float widthMetres, int count)
        {
            var length = Math.Sqrt(towardWall.X * towardWall.X + towardWall.Y * towardWall.Y);
            var (forwardX, forwardY) = length > 0 ? (towardWall.X / length, towardWall.Y / length) : (1d, 0d);
            var (rightX, rightY) = (forwardY, -forwardX);
            var width = Math.Min(WidestRankMetres, Math.Max(NarrowestRankMetres, widthMetres));
            var perRank = (int)(width / RankSpacingMetres) + 1;
            var places = new List<(float X, float Y, int Arc)>();

            for (var place = 0; place < count; place++)
            {
                var rank = place / perRank;
                var across = (place % perRank - (perRank - 1) / 2d) * RankSpacingMetres;
                var back = rank * RankSpacingMetres;
                places.Add(((float)(front.X + rightX * across - forwardX * back), (float)(front.Y + rightY * across - forwardY * back), rank));
            }

            return places;
        }

        private static float SquaredMetres((float X, float Y, int Arc) place, (float X, float Y) point)
        {
            var x = place.X - point.X;
            var y = place.Y - point.Y;

            return x * x + y * y;
        }
    }
}

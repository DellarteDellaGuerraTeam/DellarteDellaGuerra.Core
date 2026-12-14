using System.Collections.Generic;
using System.Linq;

namespace DellarteDellaGuerra.Domain.SiegeTactics
{
    /// <summary>
    /// While a ladder lane is defended, vanilla moves its formation to the wall's middle position in
    /// a deep line, facing into the castle. That position faces out, so the rear ranks' slots land
    /// on the ground outside, at the ladder feet: those men are in position and never climb, and
    /// the men who do climb stop in their slots on the wall walk, at the ladder tops. Brough: 8 to
    /// 17 men idle at each foot, 10 standing still at a ladder top, about one climb per 5 s.
    ///
    /// This rule tells when the lane's formation should storm instead, every man making for the
    /// enemy through the ladders: once a ladder of the lane is up against an intact wall. A gate
    /// lane attacks its gate, and a breached lane goes through its breach, as in vanilla. The
    /// ladders' own queues (vanilla's LadderQueueManager) then line the men up at each foot.
    ///
    /// Storming stops once the lane is no longer defended. Its defenders have then fallen back,
    /// often behind an inner gate a charge cannot reach, and vanilla's next step is the right one:
    /// go to the gate and open it from inside. Storming past that point left 13 men idle on a
    /// Brough wall top with no enemy in reach. The lane counts as defended from 15 defenders, and a
    /// fight on the wall walk keeps crossing that line, so the storm only stops once the lane has
    /// stayed undefended for a while: at Brough it flapped on and off four times in 30 s.
    ///
    /// Storming also stops once the gates are open (IsWayInOpen): they are then the way in. Vanilla keeps
    /// moving a formation between the gate lane and its own lane from then on, and at Brough the
    /// storm started and stopped with it every 9 s.
    /// </summary>
    public sealed class LadderStormRule
    {
        private const float UndefendedHoldSeconds = 10f;
        // The defenders open the outer gate for a few seconds to let men in or out: Caister's opened at
        // t138 and t157 and shut 4 to 6 s later, and each time 220 to 232 attackers were barred from
        // the ladders and let back.
        private const float OpenForGoodSeconds = 10f;

        // While this share of the formation is still outside, the storm keeps going even with the
        // lane undefended: handed back to vanilla at Dartmouth, 42 men of the right formation walked
        // to the left ladder feet within 50 s.
        private const float StillOutsideToKeepStorming = 0.25f;

        // A castle's navmesh face groups on the wall walk and inside end in this digit, the ones
        // outside in another; vanilla's ladder queue tells the two sides of a wall apart the same way.
        private const int InsideFaceGroupDigit = 1;

        // A climber walks to his own ladder's foot first, and makes for the wall walk from this close
        // to it, or once he is this far above it, on the rungs. Sent straight to the wall walk, men
        // took whichever ladder of a close pair was nearer: Carisbrooke's L313 and R212 had 0.17 and
        // 0.37 climbs per report, their climbers on the neighbouring ladders.
        private const float AtTheFootMetres = 3f;
        private const float OnTheRungsMetres = 1.5f;

        // A climber who has made for the foot this long goes for the wall walk anyway: at Carisbrooke
        // the left lane's 12 climbers stood 5 to 10 m short of their feet for two minutes, with 0.05
        // climbs per report on both ladders.
        private const float GiveUpOnTheFootSeconds = 15f;

        // A climber who has made for the wall walk this long and is still not on the rungs gives up his
        // place on the ladder: Stokesay's R312 had its 6 climbers standing at its foot for 133 s,
        // holding every place on it, while R313 2 m away climbed. Sent on again, they stayed put.
        private const float GiveUpOnTheLadderSeconds = 20f;

        // DADG's own climbers climbed twice as fast as vanilla's ladder queue, which sends two men at a
        // time at a fifth of their speed: Stokesay's four ladders took 8.3 climbs per report with six
        // climbers each, and 4.2 with vanilla's queue.
        private const int FeedersPerLadder = 6;

        public bool ShouldStorm(bool laneHasGate, bool laneIsBreached, bool outerGateIsOpen, int laddersUp,
            float secondsUndefended, float shareStillOutside)
        {
            var isDefendedOrStillClimbing = secondsUndefended < UndefendedHoldSeconds ||
                                            shareStillOutside >= StillOutsideToKeepStorming;

            return !laneHasGate && !laneIsBreached && !outerGateIsOpen && laddersUp > 0 && isDefendedOrStillClimbing;
        }

        /// <summary>
        /// Whether a ladder lane's formation should march its men straight to their waiting places
        /// before any of its ladders is up. Left to vanilla until then, the whole formation walked to
        /// the ladders' wait position in one block and only then spread to its places once the first
        /// ladder rose. The march is for a formation with every man still outside and a waiting spot
        /// to stand at; a gate lane, a breach or open gates keep their own way in.
        /// </summary>
        public bool ShouldMarchToRanks(bool laneHasGate, bool laneIsBreached, bool wayInIsOpen, bool laneHasWaitingSpot,
            int laddersUp, float shareStillOutside)
        {
            return !laneHasGate && !laneIsBreached && !wayInIsOpen && laneHasWaitingSpot && laddersUp == 0 &&
                   shareStillOutside >= 1f;
        }

        /// <summary>Whether the outer gate has stood open long enough to be the way in.</summary>
        public bool IsGateOpenForGood(float secondsOpen)
        {
            return secondsOpen >= OpenForGoodSeconds;
        }

        /// <summary>
        /// Whether the gates are the way in: the outer gate and the inner one behind it are both open.
        /// The outer gate alone leads only into the court between them: at Clun it stood open from t80
        /// with the inner gate shut, the 320 men outside were barred from the ladders, and 31 got in.
        /// </summary>
        public bool IsWayInOpen(bool outerGateIsOpen, bool innerGateIsOpen)
        {
            return outerGateIsOpen && innerGateIsOpen;
        }

        /// <summary>
        /// Whether a navmesh face group lies on the wall walk or inside the castle.
        /// </summary>
        public bool IsInside(int faceGroup)
        {
            return faceGroup % 10 == InsideFaceGroupDigit;
        }

        /// <summary>
        /// The ladder a man of a storming formation is held to: the lane's ladder with the fewest of
        /// the formation's men still outside, the nearer one on a tie. He keeps it until he is over
        /// the wall. Each man taking the nearest ladder split Brough's waiting men 25 to 322 between
        /// two ladders 7 m apart, and shares recut from where the men stood every few seconds sent
        /// the men near the cut back and forth between the two ladders.
        /// </summary>
        public int LadderFor(IReadOnlyList<int> menPerLadder, IReadOnlyList<float> metresToLadder)
        {
            return Enumerable.Range(0, menPerLadder.Count)
                .OrderBy(ladder => menPerLadder[ladder])
                .ThenBy(ladder => metresToLadder[ladder])
                .First();
        }

        /// <summary>
        /// Whether a climber makes for the wall walk yet, rather than for his ladder's foot. Once he
        /// does, he keeps to it.
        /// </summary>
        public bool ShouldMakeForTheWallWalk(float metresToFoot, float metresAboveFoot, bool isMakingForTheWallWalk,
            float secondsMakingForTheFoot)
        {
            return isMakingForTheWallWalk || metresToFoot <= AtTheFootMetres || metresAboveFoot >= OnTheRungsMetres ||
                   secondsMakingForTheFoot >= GiveUpOnTheFootSeconds;
        }

        /// <summary>
        /// Whether a climber has stalled at his ladder's foot and should give up his place.
        /// </summary>
        public bool IsStalledAtFoot(float secondsMakingForTheWallWalk, float metresAboveFoot)
        {
            return secondsMakingForTheWallWalk >= GiveUpOnTheLadderSeconds && metresAboveFoot < OnTheRungsMetres;
        }

        /// <summary>
        /// The men sent up a ladder: a handful, the ones already on their way first, then the nearest.
        /// The rest wait round the foot. Sending every man at once packed 85 to 105 of them within 4 m
        /// of each Framlingham ladder foot, and the crush let 0 to 5 onto each ladder.
        /// </summary>
        public IReadOnlyList<int> PickFeeders(IReadOnlyList<float> metresToFoot, IReadOnlyList<bool> isFeeder)
        {
            return Enumerable.Range(0, metresToFoot.Count)
                .OrderBy(man => isFeeder[man] ? 0 : 1)
                .ThenBy(man => metresToFoot[man])
                .Take(FeedersPerLadder)
                .ToList();
        }

        /// <summary>
        /// The ladder faces a man held to a ladder is barred from: every other ladder's, but not one
        /// he already stands on. Both ladders of a close pair lead to the same wall walk, and the
        /// pathfinder sent both ladders' climbers up the nearer one: Carisbrooke's L313 and Brougham's
        /// R303 men all went up their neighbour, and those two ladders took 0.22 and 0.40 climbs per
        /// report.
        /// </summary>
        public IReadOnlyList<int> LadderFacesToBar(int ownLadderFace, IReadOnlyList<int> ladderFaces, int currentFace)
        {
            return ladderFaces.Where(face => face != ownLadderFace && face != currentFace).Distinct().ToList();
        }
    }
}

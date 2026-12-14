using System;
using System.Collections.Generic;

namespace DellarteDellaGuerra.Domain.SiegeTactics
{
    /// <summary>
    /// When a storming formation sends part of its idle men another way: to the court side of a
    /// shut gate, to open it, or round behind the enemy it is fighting.
    ///
    /// A formation over the wall charges along the wall walk, so only its front rank fights and the
    /// rest wait behind it. At Coventry 120-150 attackers stood inside from t400 to t1200, most of
    /// them idle, while the gates stayed shut. A party goes only when:
    ///   - the formation is stalled: enough men inside, a fight going on, and at least half of them
    ///     idle, for long enough that a passing scuffle does not count;
    ///   - the way to the goal goes round the fight, not through it. If the shortest walk to the
    ///     goal is the walk to the front and on from there, the only way is through the enemy it is
    ///     already fighting, and splitting gains nothing;
    ///   - the men can walk back from the goal. A path that cannot be walked back is a drop off the
    ///     wall: at Coventry the navmesh offered one from the east wall walk to a floor 7 m below.
    /// </summary>
    public sealed class FlankPartyRule
    {
        private const int MenInsideBeforeSplitting = 20;
        private const float IdleShareToSplit = 0.5f;
        private const float StalledSecondsToSplit = 30f;
        private const float AroundMarginMetres = 4f;
        private const int LargestParty = 30;
        private const int WaypointBearings = 16;
        private static readonly float[] WaypointRadii = { 15f, 30f, 45f, 60f, 75f };

        public bool IsStalled(int menInside, int menFighting, int menIdle)
        {
            if (menInside < MenInsideBeforeSplitting || menFighting == 0)
            {
                return false;
            }

            return menIdle >= (menFighting + menIdle) * IdleShareToSplit;
        }

        public bool HasStalledLongEnough(float secondsStalled)
        {
            return secondsStalled >= StalledSecondsToSplit;
        }

        /// <param name="toGoal">Walk from a rear man to the goal; float.MaxValue when there is none.</param>
        /// <param name="toFront">Walk from him to the fight; float.MaxValue when there is none.</param>
        /// <param name="frontToGoal">Walk from the fight to the goal; float.MaxValue when there is none.</param>
        /// <param name="canWalkBack">Whether the goal has a walk back to him.</param>
        public bool GoesAroundTheFight(float toGoal, float toFront, float frontToGoal, bool canWalkBack)
        {
            if (toGoal == float.MaxValue || !canWalkBack)
            {
                return false;
            }

            if (toFront == float.MaxValue || frontToGoal == float.MaxValue)
            {
                return true;
            }

            return toGoal < toFront + frontToGoal - AroundMarginMetres;
        }

        public int PartySize(int menIdle)
        {
            return Math.Min(menIdle / 2, LargestParty);
        }

        /// <summary>
        /// Places to go by when the shortest walk to the goal runs through the fight: rings round the
        /// goal, nearest first. The engine paths each man the shortest way, so a party sent straight
        /// to Coventry's gate went down the stair the fight was on. Sent first to the foot of the east
        /// stair, the walk round is 121 m against 44 m through the fight. A waypoint is taken when
        /// both legs, to it and on from it, go round the fight (GoesAroundTheFight).
        /// </summary>
        public IReadOnlyList<(float X, float Y)> WaypointsAround(float goalX, float goalY)
        {
            var waypoints = new List<(float X, float Y)>();

            foreach (var radius in WaypointRadii)
            {
                for (var bearing = 0; bearing < WaypointBearings; bearing++)
                {
                    var angle = 2.0 * Math.PI * bearing / WaypointBearings;
                    waypoints.Add((goalX + radius * (float)Math.Cos(angle), goalY + radius * (float)Math.Sin(angle)));
                }
            }

            return waypoints;
        }
    }
}

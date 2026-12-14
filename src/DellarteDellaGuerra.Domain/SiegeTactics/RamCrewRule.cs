using System;

namespace DellarteDellaGuerra.Domain.SiegeTactics
{
    /// <summary>
    /// Vanilla pairs each lane with the nearest formation, so the ram's gate lane can get a formation
    /// of two or three archers while the infantry block takes a ladder lane. Moving the whole block
    /// onto the ram lane gutted the ladder lanes instead: they started with 1-3 men, and at Coventry
    /// they were empty by 140 s while 180 men stood behind the ram at a shut gate (run 77).
    ///
    /// This rule tells how many men a ladder lane's formation hands to the ram's: enough for a crew
    /// that pushes the ram and replaces the men the defenders shoot off it, never more than half the
    /// giver. Once the gate is open, the lanes are evened out by the runaway-lane repair instead.
    /// </summary>
    public sealed class RamCrewRule
    {
        private const int RamCrew = 20;

        public int MenToHandOver(bool ramIsPushingAtAShutGate, int ramLaneCount, int giverCount)
        {
            if (!ramIsPushingAtAShutGate || ramLaneCount >= RamCrew)
            {
                return 0;
            }

            return Math.Min(RamCrew - ramLaneCount, giverCount / 2);
        }
    }
}

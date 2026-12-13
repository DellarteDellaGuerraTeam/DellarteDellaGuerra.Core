using System.Collections.Generic;
using System.Linq;

namespace DellarteDellaGuerra.Domain.SiegeTactics
{
    /// <summary>
    /// One attacker lane as the siege tactic sees it.
    /// </summary>
    public readonly struct AssaultLane
    {
        public AssaultLane(int index, bool isOpen, float capacity, int assignedUnits)
        {
            Index = index;
            IsOpen = isOpen;
            Capacity = capacity;
            AssignedUnits = assignedUnits;
        }

        /// <summary>Position of the lane in the tactic's lane list.</summary>
        public int Index { get; }

        /// <summary>Troops can walk in: the gate is down or the wall is breached.</summary>
        public bool IsOpen { get; }

        /// <summary>How many men the lane can feed in at once.</summary>
        public float Capacity { get; }

        /// <summary>Men in the formation assigned to the lane, 0 when none is.</summary>
        public int AssignedUnits { get; }
    }

    public readonly struct LaneReassignment
    {
        public LaneReassignment(int fromLane, int toLane)
        {
            FromLane = fromLane;
            ToLane = toLane;
        }

        public int FromLane { get; }

        public int ToLane { get; }
    }

    /// <summary>
    /// A lane can open after the formations were handed out, for instance when cannons bring the
    /// gate down and no ram ever reached it. Vanilla gives such a lane a formation only when one is
    /// left over, and once attackers are inside the walls it can no longer split formations to
    /// make one. This rule sends the largest formation from a narrower lane through the opening.
    /// </summary>
    public sealed class UnmannedOpenLaneRule
    {
        private const int UnmannedBelow = 10;
        private const int MinimumDonorUnits = 20;

        public LaneReassignment? FindReassignment(IReadOnlyList<AssaultLane> lanes)
        {
            var opening = lanes
                .Where(lane => lane.IsOpen && lane.AssignedUnits < UnmannedBelow)
                .OrderByDescending(lane => lane.Capacity)
                .Cast<AssaultLane?>()
                .FirstOrDefault();

            if (opening == null)
            {
                return null;
            }

            var donor = lanes
                .Where(lane => lane.Capacity < opening.Value.Capacity && lane.AssignedUnits >= MinimumDonorUnits)
                .OrderByDescending(lane => lane.AssignedUnits)
                .Cast<AssaultLane?>()
                .FirstOrDefault();

            if (donor == null)
            {
                return null;
            }

            return new LaneReassignment(donor.Value.Index, opening.Value.Index);
        }
    }
}

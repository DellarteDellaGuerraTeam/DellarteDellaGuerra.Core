namespace DellarteDellaGuerra.Domain.SiegeTactics
{
    /// <summary>
    /// Attackers who breach a wall go to the gate and open it from inside; only the gate lane
    /// ever attacks a gate. When a breach lands in the court between the outer and the inner
    /// gate (Eilan Donan's left wall), the breachers can open neither: the inner gate's opening
    /// point is on its far side. They stand in the court until the battle times out.
    ///
    /// This rule tells when a formation has to break the shut inner gate: it can walk to the
    /// gate's outer side but not to its inner side, so the gate is what keeps it out. Only a
    /// breach or gate lane qualifies. A ladder lane goes over its wall instead, and from its
    /// ladder feet the court is reachable only up a ladder: Framlingham's ladder formations,
    /// taken for court formations, left their ladders to stand before a gate they could not reach.
    ///
    /// Reachability, not the court's shape: a shape around the gates took in Framlingham's ladder
    /// feet, and a path-length test left out Eilan Donan's breach rubble, from which the court is
    /// a winding walk away. A formation already breaking the gate keeps at it, wherever it stands,
    /// until another way in opens or the gate falls.
    /// </summary>
    public sealed class GateCourtRule
    {
        public bool ShouldBreakInnerGate(bool laneIsBreachOrGate, bool canReachCourtSide, bool canReachInnerSide,
            bool isBreakingGate)
        {
            if (canReachInnerSide)
            {
                return false;
            }

            return isBreakingGate || (laneIsBreachOrGate && canReachCourtSide);
        }
    }
}

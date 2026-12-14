namespace DellarteDellaGuerra.Domain.SiegeTactics
{
    public enum GateToOpen
    {
        None,
        Inner,
        Outer
    }

    /// <summary>
    /// Which gate a ladder formation should send men to open from inside the walls. Vanilla's
    /// BehaviorAssaultWalls does this once its men hold the wall: it puts a few of them on the
    /// inner gate, then on the outer gate, so the rest of the army comes in through the court.
    /// BehaviorStormLadders outweighs it for the whole assault, so without this the gates stay
    /// shut: at Coventry the attackers stood on the wall walks from t400 to t1200 with 120-150
    /// men inside while the outer gate, 12000 hp, lost 185.
    ///
    /// The inner gate goes first, as in vanilla: the outer gate opens onto the court between the
    /// two, so opening it alone lets nobody further in. A formation waits for a foothold first,
    /// so the first few men over the wall hold the ladder heads instead of walking off to a gate.
    /// </summary>
    public sealed class GateOpeningRule
    {
        private const int MenInsideBeforeOpening = 10;

        public GateToOpen GateFor(int menInside, bool innerGateIsShut, bool outerGateIsShut)
        {
            if (menInside < MenInsideBeforeOpening)
            {
                return GateToOpen.None;
            }

            if (innerGateIsShut)
            {
                return GateToOpen.Inner;
            }

            return outerGateIsShut ? GateToOpen.Outer : GateToOpen.None;
        }
    }
}

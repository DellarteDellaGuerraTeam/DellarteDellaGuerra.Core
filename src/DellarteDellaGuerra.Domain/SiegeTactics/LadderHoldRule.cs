namespace DellarteDellaGuerra.Domain.SiegeTactics
{
    /// <summary>
    /// When the attacker AI may start raising its ladders on its own. While a ram is on its way to
    /// the gate the ladders are held, so the ladder lanes and the ram reach the walls together. They
    /// are released once no ram is on its way any more: it has docked at the gate, it was destroyed,
    /// or there never was one. The player releases them early by ordering men onto a ladder, or by
    /// raising one himself. Vanilla's other release stands: two breaches in the walls are ways in
    /// enough. A release is for good: a ladder pushed back while the ram still rolls does not stop
    /// the assault again.
    /// </summary>
    public sealed class LadderHoldRule
    {
        private const int BreachesToRelease = 2;

        public bool AreLaddersReleased(bool wereReleased, int ramsOnTheirWay, bool isALadderOrdered, int breaches)
        {
            return wereReleased || ramsOnTheirWay == 0 || isALadderOrdered || breaches >= BreachesToRelease;
        }
    }
}

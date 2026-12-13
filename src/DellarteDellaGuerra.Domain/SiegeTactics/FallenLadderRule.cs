namespace DellarteDellaGuerra.Domain.SiegeTactics
{
    /// <summary>
    /// When a storming lane lets men go to raise one of its ladders that the defenders pushed back.
    /// The lane's men all stand in ranks, cover places or the feeder queue, each held to a scripted
    /// place, and the game finds none free to send to the fallen ladder: London's L213 lay down
    /// 20 s with attackers 3 m from both its raising points and nobody going to them, and
    /// Newcastle's L203 lay down from t25 to t182.
    /// </summary>
    public sealed class FallenLadderRule
    {
        // Two men raise a ladder; two more cover the first pair falling.
        private const int Raisers = 4;
        // Men let go and not yet at the ladder are given this long before others are let go.
        private const float RetrySeconds = 10f;
        // A man let go is left to the game this long, or until the ladder is up.
        private const float FreedSeconds = 30f;

        /// <summary>How many of the lane's held men to let go to raise a ladder.</summary>
        public int MenToFree(bool ladderIsDown, int raisingPointsTakenOrApproached, float secondsSinceLastFreed)
        {
            if (!ladderIsDown || raisingPointsTakenOrApproached > 0 || secondsSinceLastFreed < RetrySeconds)
            {
                return 0;
            }

            return Raisers;
        }

        /// <summary>Whether a man let go to raise a ladder is still left to the game.</summary>
        public bool StaysFree(bool ladderIsDown, float secondsSinceFreed)
        {
            return ladderIsDown && secondsSinceFreed < FreedSeconds;
        }
    }
}

using System;

namespace DellarteDellaGuerra.Domain.SiegeTactics
{
    /// <summary>
    /// How a man waiting to storm the wall stands in his place, behind a barricade, in the ranks or in
    /// a ladder's queue: facing the wall he is about to assault, his shield up as in vanilla's shield
    /// wall, held forward in the front rank and over the head behind it.
    /// </summary>
    public sealed class WaitingStanceRule
    {
        /// <summary>
        /// The way a man at <paramref name="from"/> faces to look at <paramref name="toward"/>, as a unit
        /// vector; straight along X when both are the same point.
        /// </summary>
        public (float X, float Y) Facing((float X, float Y) from, (float X, float Y) toward)
        {
            var x = toward.X - from.X;
            var y = toward.Y - from.Y;
            var length = Math.Sqrt(x * x + y * y);

            if (length <= 0)
            {
                return (1f, 0f);
            }

            return ((float)(x / length), (float)(y / length));
        }

        /// <summary>
        /// How a man holds his shield in rank <paramref name="rank"/>, 0 being the rank nearest the
        /// barricade, the wall or the ladder's foot.
        /// </summary>
        public ShieldGuard GuardFor(int rank)
        {
            return rank <= 0 ? ShieldGuard.Front : ShieldGuard.Overhead;
        }
    }
}

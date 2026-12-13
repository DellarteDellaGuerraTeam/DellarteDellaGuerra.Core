using System;
using System.Collections.Generic;
using System.Linq;

namespace DellarteDellaGuerra.Domain.SiegeTactics
{
    /// <summary>
    /// Which way a raised ladder leans, and where it meets the wall walk, read from the ladder's own
    /// navmesh faces: their centre lies part way up the ladder, in from its foot. A wall's middle
    /// frame does not tell: Clun's right wall frame faces along the wall, and Stokesay's left ladders
    /// lean onto a wall walk west of them while their wall's middle lies 11.6 m north.
    /// </summary>
    public sealed class LadderLean
    {
        // Below this, the faces give no direction.
        private const float LeastLean = 0.3f;

        /// <summary>
        /// The horizontal direction in, and the point where the ladder reaches the walk height; null
        /// when the faces give no lean.
        /// </summary>
        public ((float X, float Y) Inward, (float X, float Y) Top)? Lean((float X, float Y, float Z) foot,
            IReadOnlyList<(float X, float Y, float Z)> faceCentres, float walkHeight)
        {
            if (faceCentres.Count == 0)
            {
                return null;
            }

            var centreX = faceCentres.Average(centre => centre.X) - foot.X;
            var centreY = faceCentres.Average(centre => centre.Y) - foot.Y;
            var rise = faceCentres.Average(centre => centre.Z) - foot.Z;
            var run = (float)Math.Sqrt(centreX * centreX + centreY * centreY);

            if (run < LeastLean || rise <= 0f)
            {
                return null;
            }

            var inward = (centreX / run, centreY / run);
            var reach = (walkHeight - foot.Z) * run / rise;

            return (inward, (foot.X + inward.Item1 * reach, foot.Y + inward.Item2 * reach));
        }
    }
}

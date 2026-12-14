using System.Collections.Generic;
using System.Linq;

namespace DellarteDellaGuerra.Domain.SiegeTactics
{
    /// <summary>
    /// The enemy formation a storming formation charges. The nearest to its ladders, among those
    /// its men over the wall can walk to, and among those, real formations before stragglers.
    ///
    /// The nearest alone is not enough. At Coventry (t1070) the left formation charged a one-man
    /// "formation" sealed in a tower room no path reached, while 82 of its 96 men stood idle on the
    /// wall walk; the right formation charged another lone man. When nothing is reachable, for
    /// instance before anyone is over the wall, it falls back to the nearest.
    /// </summary>
    public sealed class StormTargetRule
    {
        private const int StragglerMen = 2;

        /// <returns>The index of the formation to charge, or -1 when there is none.</returns>
        public int Choose(IReadOnlyList<int> men, IReadOnlyList<float> metresFromLadders, IReadOnlyList<bool> reachable)
        {
            var all = Enumerable.Range(0, men.Count).ToList();

            if (all.Count == 0)
            {
                return -1;
            }

            var reachableOnes = all.Where(index => reachable[index]).ToList();
            var formed = reachableOnes.Where(index => men[index] > StragglerMen).ToList();
            var pool = formed.Count > 0 ? formed : reachableOnes.Count > 0 ? reachableOnes : all;

            return pool.OrderBy(index => metresFromLadders[index]).First();
        }
    }
}

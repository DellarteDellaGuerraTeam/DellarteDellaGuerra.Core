using System.Collections.Generic;
using System.Linq;

namespace DellarteDellaGuerra.Domain.SiegeTactics
{
    /// <summary>
    /// With two walls breached, every attacker charging into the castle takes whichever breach his
    /// path finds cheaper, whatever lane his formation was given: at Eilan Donan, walls down, 509 men
    /// went through the left breach and none through the right one, and once the breach navmesh was
    /// fixed, 224 through the right one and 3 through the left.
    ///
    /// This rule holds a man of a breach lane's formation to his own breach while he is still
    /// outside the walls and not clearly nearer it than the other breach, and lets him go once he
    /// is, where his own breach is the way in. Holding every man until he stood at the rubble sent
    /// a whole formation to one point: run 34 had 163 men inside by t150, run 32 without the hold
    /// 490 by t100.
    /// </summary>
    public sealed class BreachHoldRule
    {
        // Within this of his breach's outside rubble, his own breach is the way in.
        private const float AtTheBreachMetres = 4f;

        // This much nearer his own breach's rubble than the other one, his path goes through his own.
        // Eilan Donan's two breaches lie 29 m apart.
        private const float ClearlyNearerMetres = 8f;

        // A man who has been inside is never held again: fighting at the breach he steps back onto
        // the outside rubble, and holding him there pulled him out again. Run 33 at Eilan Donan had
        // 525 crossings but only 25-100 men inside at a time, and the inner gate never fell.
        public bool ShouldHold(bool isInside, bool hasBeenInside, float metresToBreach, float metresToOtherBreach)
        {
            return !isInside && !hasBeenInside && metresToBreach > AtTheBreachMetres &&
                   metresToBreach + ClearlyNearerMetres > metresToOtherBreach;
        }

        // A held man is sent to his breach's OUTSIDE rubble, and from beside the other breach his
        // cheapest path there ran in through the other breach, across the court and out of his own:
        // at Newcastle, walls down, the right breach's formation all crossed the left breach and its
        // defenders were never attacked from outside. Barring him from the other breaches' rubble
        // faces keeps his path outside the walls. The face he stands on is never barred, or he
        // would be stranded on it.
        public IReadOnlyList<int> BreachFacesToBar(IEnumerable<int> otherBreachFaces, int currentFace)
        {
            return otherBreachFaces.Where(face => face > 0 && face != currentFace).Distinct().ToList();
        }
    }
}

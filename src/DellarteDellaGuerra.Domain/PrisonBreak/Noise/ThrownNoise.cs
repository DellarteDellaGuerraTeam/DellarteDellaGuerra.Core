using System;
using System.Collections.Generic;
using System.Linq;

namespace DellarteDellaGuerra.Domain.PrisonBreak.Noise
{
    /// <summary>
    /// What a guard makes of a noise, as vanilla 1.5.7 hears it (<c>AlarmedBehaviorGroup.OnAddSoundAlarmFactor</c>), for
    /// the only noises a prison break guard still listens to: thrown missiles landing, such as a stone thrown to lure
    /// a guard away. Vanilla gives a stone or boulder a loudness of 13.1, another thrown weapon 9 and an arrow or
    /// bolt 7. Melee clangs (8), broken shields (15) and guard yells (10) are not thrown noises. Unlike vanilla, a noise
    /// only reaches the two nearest guards in earshot, so one stone lures a pair of guards, never a whole room.
    /// </summary>
    public sealed class ThrownNoise
    {
        private const float StoneLoudness = 13.1f;
        private const float ThrownWeaponLoudness = 9f;
        private const float AmmoLoudness = 7f;
        private const float Tolerance = 0.01f;
        private const float RangeAttenuation = 0.7f;
        private const float BaseFalloff = 20f;
        private const int MaxListeners = 2;

        public bool IsThrown(float loudness) =>
            Matches(loudness, StoneLoudness) || Matches(loudness, ThrownWeaponLoudness) || Matches(loudness, AmmoLoudness);

        /// <summary>The alarm the noise adds to a guard that far from it: nothing out of earshot.</summary>
        public float AlarmFactor(float loudness, float distanceSquared)
        {
            float rangeSquared = loudness * loudness / RangeAttenuation - BaseFalloff;
            if (rangeSquared <= 0f || distanceSquared >= rangeSquared)
            {
                return 0f;
            }

            return loudness * loudness / (BaseFalloff + distanceSquared);
        }

        /// <summary>
        /// Which guards the noise reaches, as indexes into the guards' squared distances from it: the ones in earshot,
        /// nearest first, at most two.
        /// </summary>
        public IReadOnlyList<int> Listeners(float loudness, IReadOnlyList<float> distancesSquared) =>
            Enumerable.Range(0, distancesSquared.Count)
                .Where(index => AlarmFactor(loudness, distancesSquared[index]) > 0f)
                .OrderBy(index => distancesSquared[index])
                .Take(MaxListeners)
                .ToList();

        private static bool Matches(float loudness, float expected) => Math.Abs(loudness - expected) < Tolerance;
    }
}

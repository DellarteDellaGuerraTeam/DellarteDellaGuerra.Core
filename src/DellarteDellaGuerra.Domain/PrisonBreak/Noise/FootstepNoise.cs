using System;

namespace DellarteDellaGuerra.Domain.PrisonBreak.Noise
{
    /// <summary>
    /// How much a footstep raises a listening guard's alarm each second, as vanilla 1.5.7 hears it
    /// (<c>AlarmedBehaviorGroup.GetSoundFactor</c>, without its water splashes). Running is loudest, walking a bit
    /// quieter, crouch-running quiet and crouch-walking silent; bumping into the guard is very loud. Roguery and
    /// stealthy equipment muffle it, and it fades with the square of the distance. Anything too faint is not heard.
    /// </summary>
    public sealed class FootstepNoise
    {
        private const float FullSpeedNoise = 125f;
        private const float TouchingMultiplier = 12f;
        private const float WalkingMultiplier = 0.7f;
        private const float CrouchRunningMultiplier = 0.25f;
        private const float RogueryMuffling = 0.0001f;
        private const float EquipmentMuffling = 0.002f;
        private const float BaseFalloff = 20f;
        private const float DistanceFalloff = 2.5f;
        private const float HearingThreshold = 0.125f;

        public float Loudness(Footstep footstep)
        {
            if (!footstep.IsMoving)
            {
                return 0f;
            }

            float noise = FullSpeedNoise * Math.Min(1f, footstep.SpeedRatio) * GaitMultiplier(footstep);
            noise *= Math.Max(0f, 1f - (footstep.Roguery * RogueryMuffling + footstep.EquipmentStealthBonus * EquipmentMuffling));
            noise /= BaseFalloff + footstep.Distance * footstep.Distance * DistanceFalloff;

            return noise > HearingThreshold ? noise : 0f;
        }

        private static float GaitMultiplier(Footstep footstep)
        {
            if (footstep.IsTouching)
            {
                return TouchingMultiplier;
            }

            switch (footstep.Gait)
            {
                case Gait.Walking:
                    return WalkingMultiplier;
                case Gait.CrouchRunning:
                    return CrouchRunningMultiplier;
                case Gait.CrouchWalking:
                    return 0f;
                default:
                    return 1f;
            }
        }
    }
}

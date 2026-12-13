using DellarteDellaGuerra.Domain.PrisonBreak.Noise;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.PrisonBreak.Noise
{
    /// <summary>Reads an agent's movement as a guard hears it, for <see cref="FootstepNoise"/>.</summary>
    public sealed class PrisonBreakFootstepHearing
    {
        private const float MovingSpeedSquared = 0.01f;
        private const float TouchingCapsuleRadii = 2.5f;

        private readonly FootstepNoise _footstepNoise;

        public PrisonBreakFootstepHearing(FootstepNoise footstepNoise)
        {
            _footstepNoise = footstepNoise;
        }

        public float Loudness(Agent listener, Agent agent)
        {
            // Vanilla measures both ends at the moving agent's eye height.
            Vec3 eyeHeight = new Vec3(0f, 0f, agent.GetEyeGlobalHeight());
            float distance = (agent.Position + eyeHeight).Distance(listener.Position + eyeHeight);
            float topSpeed = agent.GetMaximumForwardUnlimitedSpeed();

            Footstep footstep = new Footstep(
                agent.Velocity.LengthSquared > MovingSpeedSquared,
                topSpeed > 0f ? agent.AverageVelocity.Length / topSpeed : 0f,
                GaitOf(agent),
                distance,
                agent.HasMount || distance <= agent.CollisionCapsule.Radius * TouchingCapsuleRadii,
                MissionGameModels.Current.AgentStatCalculateModel.GetEffectiveSkill(agent, DefaultSkills.Roguery),
                MissionGameModels.Current.AgentStatCalculateModel.GetEquipmentStealthBonus(agent));

            return _footstepNoise.Loudness(footstep);
        }

        private static Gait GaitOf(Agent agent)
        {
            if (!agent.IsActive() || !agent.AgentVisuals.IsValid())
            {
                return Gait.Other;
            }

            switch (agent.AgentVisuals.GetMovementMode())
            {
                case HumanWalkingMovementMode.Running:
                    return Gait.Running;
                case HumanWalkingMovementMode.Walking:
                    return Gait.Walking;
                case HumanWalkingMovementMode.CrouchRunning:
                    return Gait.CrouchRunning;
                case HumanWalkingMovementMode.CrouchWalking:
                    return Gait.CrouchWalking;
                default:
                    return Gait.Other;
            }
        }
    }
}

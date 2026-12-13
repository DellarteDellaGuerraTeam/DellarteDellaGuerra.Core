using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.PrisonBreak.Guards
{
    /// <summary>Where a prison break guard looks and what it bothers to look at, as vanilla 1.5.7 does.</summary>
    public sealed class PrisonBreakGuardSight
    {
        /// <summary>Vanilla's head look direction, tilted by the slope of the ground ahead.</summary>
        public Vec3 LookDirection(Agent guard)
        {
            Vec3 lookDirection = guard.LookDirection;

            if (guard.IsHuman && guard.AgentVisuals.IsValid())
            {
                MatrixFrame frame = guard.Frame;
                MatrixFrame headFrame = guard.GetBoneEntitialFrame(guard.Monster.HeadLookDirectionBoneIndex, true);
                lookDirection = frame.rotation.TransformToParent(headFrame.rotation.f);
            }

            WorldPosition ahead = guard.GetWorldPosition();
            ahead.SetVec2(ahead.AsVec2 + lookDirection.AsVec2.Normalized() * 1.25f);
            float slope = MBMath.ClampFloat(MathF.Tan(ahead.GetGroundVec3().z - guard.Position.z), -0.025f, 0.55f);
            Vec3 side = Vec3.CrossProduct(Vec3.Up, lookDirection);

            return lookDirection.RotateAboutAnArbitraryVector(side.NormalizedCopy(), 0.02f - slope);
        }

        /// <summary>Enemies on their feet, and the bodies of anyone knocked out or killed that it still counts.</summary>
        public bool IsWorthLookingAt(Agent guard, Agent target, ISet<Agent> ignoredCorpses)
        {
            if (target == guard || !target.IsHuman || !target.AgentVisuals.IsValid())
            {
                return false;
            }

            if (target.IsActive())
            {
                return guard.IsEnemyOf(target);
            }

            bool isBody = target.State == AgentState.Unconscious || target.State == AgentState.Killed;

            return isBody && !ignoredCorpses.Contains(target);
        }
    }
}

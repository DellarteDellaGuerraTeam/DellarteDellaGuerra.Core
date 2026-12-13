using System.Collections.Generic;
using DellarteDellaGuerra.Domain.PrisonBreak.Guards;
using SandBox.Missions.AgentBehaviors;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.PrisonBreak.Guards
{
    /// <summary>
    /// Sends a cautious prison break guard that has seen a body to it, then round the spots about it, looking around a
    /// few seconds at each, until the guard calms down and goes back to its post. It stands in for vanilla's
    /// <c>CautiousBehavior</c>, which <see cref="PrisonBreakStandGuardConverter"/> removes: without it, a guard that saw a
    /// body only stared at it.
    /// </summary>
    public sealed class PrisonBreakCorpseSearchBehavior : AgentBehavior
    {
        private const float LookAroundSeconds = 3f;

        // Above vanilla's CautiousBehavior (10), which reinforcements still have, so a body beats a plain look around.
        private const float SearchAvailability = 11f;

        private WorldPosition _body = WorldPosition.Invalid;
        private IReadOnlyList<WorldPosition> _spots = new List<WorldPosition>();
        private int _nextSpot = -1;
        private bool _isWalking;
        private float _lookAround;

        public PrisonBreakCorpseSearchBehavior(AgentBehaviorGroup behaviorGroup) : base(behaviorGroup)
        {
        }

        public bool IsSearching => _body.IsValid;

        public void Search(WorldPosition body, IReadOnlyList<WorldPosition> spots)
        {
            _body = body;
            _spots = spots;
            _nextSpot = -1;
            _isWalking = false;
            _lookAround = 0f;
        }

        public override float GetAvailability(bool isSimulation) =>
            IsSearching && (OwnerAgent.IsCautious() || OwnerAgent.IsPatrollingCautious()) ? SearchAvailability : 0f;

        public override void Tick(float dt, bool isSimulation)
        {
            if (_isWalking)
            {
                if (Navigator.TargetPosition.IsValid && !Navigator.IsTargetReached())
                {
                    return;
                }

                _isWalking = false;
                _lookAround = LookAroundSeconds;
                OwnerAgent.SetActionChannel(1, ActionIndexCache.act_stealth_mission_guard_look_around_cautious_1);
                return;
            }

            if (_lookAround > 0f)
            {
                _lookAround -= dt;
                return;
            }

            WalkTo(NextTarget());
        }

        public override string GetDebugInfo() => $"PrisonBreakCorpseSearch {_nextSpot}/{_spots.Count}";

        protected override void OnDeactivate()
        {
            _body = WorldPosition.Invalid;
            Navigator.ClearTarget();

            if (OwnerAgent.IsActive() && !OwnerAgent.IsAlarmed())
            {
                OwnerAgent.SetActionChannel(1, ActionIndexCache.act_none, additionalFlags: AnimFlags.amf_priority_jump);
            }
        }

        // The body first, then round the spots about it, over and over.
        private WorldPosition NextTarget()
        {
            WorldPosition target = _nextSpot < 0 || _spots.Count == 0 ? _body : _spots[_nextSpot];
            _nextSpot = _spots.Count == 0 ? -1 : (_nextSpot + 1) % _spots.Count;

            return target;
        }

        // Only as far as the guard can walk straight, as vanilla's search does, so a spot behind a wall stops at the wall.
        private void WalkTo(WorldPosition target)
        {
            target.SetVec2(OwnerAgent.FindLongestDirectMoveToPosition(target.AsVec2, true, false, out _));
            Vec2 heading = target.AsVec2 - OwnerAgent.Position.AsVec2;

            OwnerAgent.SetActionChannel(1, ActionIndexCache.act_none, additionalFlags: AnimFlags.amf_priority_jump);
            OwnerAgent.SetAILastSuspiciousPosition(target, true);
            Navigator.SetTargetFrame(target, heading.LengthSquared > 0f ? heading.RotationInRadians : OwnerAgent.Frame.rotation.f.AsVec2.RotationInRadians);
            _isWalking = true;
        }
    }
}

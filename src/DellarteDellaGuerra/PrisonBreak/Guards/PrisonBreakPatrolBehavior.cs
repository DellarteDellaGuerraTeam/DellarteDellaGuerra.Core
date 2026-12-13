using System.Collections.Generic;
using SandBox.Missions.AgentBehaviors;
using TaleWorlds.Engine;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.PrisonBreak.Guards
{
    /// <summary>
    /// Walks a soldier back and forth along a route of points, pausing a few seconds at each. Unlike vanilla's
    /// <c>PatrolAgentBehavior</c>, it needs no patrol areas in the scene: the route is any list of positions.
    /// </summary>
    public sealed class PrisonBreakPatrolBehavior : AgentBehavior
    {
        private const float PauseSeconds = 3f;

        private IReadOnlyList<WorldPosition> _route = new List<WorldPosition>();
        private int _index;
        private int _step = 1;
        private float _pause;

        public PrisonBreakPatrolBehavior(AgentBehaviorGroup behaviorGroup) : base(behaviorGroup)
        {
        }

        public void SetRoute(IReadOnlyList<WorldPosition> route)
        {
            _route = route;
            _index = 0;
            _step = 1;
            _pause = 0f;
            Navigator.ClearTarget();
        }

        public override float GetAvailability(bool isSimulation) => _route.Count > 0 ? 1f : 0f;

        public override void Tick(float dt, bool isSimulation)
        {
            if (_route.Count == 0 || Navigator.TargetPosition.IsValid)
            {
                return;
            }

            // The navigator clears the target once it is reached: wait a moment, then walk to the next point.
            if (_pause > 0f)
            {
                _pause -= dt;
                return;
            }

            Navigator.SetTargetFrame(_route[_index], OwnerAgent.Frame.rotation.f.AsVec2.RotationInRadians);
            _pause = PauseSeconds;
            Advance();
        }

        protected override void OnActivate()
        {
            _pause = 0f;
        }

        public override string GetDebugInfo() => $"PrisonBreakPatrol {_index}/{_route.Count}";

        // Back and forth along the route: 0, 1, 2, 1, 0, 1...
        private void Advance()
        {
            if (_route.Count == 1)
            {
                return;
            }

            if (_index + _step < 0 || _index + _step >= _route.Count)
            {
                _step = -_step;
            }

            _index += _step;
        }
    }
}

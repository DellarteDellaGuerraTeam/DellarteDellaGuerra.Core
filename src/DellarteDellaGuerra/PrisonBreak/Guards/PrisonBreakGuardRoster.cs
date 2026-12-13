using System.Collections.Generic;
using System.Linq;
using SandBox;
using SandBox.Missions.MissionLogics;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.PrisonBreak.Guards
{
    /// <summary>
    /// The dungeon guards of one prison break: those posted (<see cref="PrisonBreakGuardAgents"/>), the surplus faded
    /// out on the first tick as in 1.2, and the one soldier who comes down once every guard is down
    /// (<see cref="PrisonBreakReinforcementSpawner"/>). One roster per mission.
    /// </summary>
    public sealed class PrisonBreakGuardRoster
    {
        private readonly PrisonBreakGuardAgents _prisonBreakGuardAgents;
        private readonly PrisonBreakReinforcementSpawner _prisonBreakReinforcementSpawner;
        private List<Agent> _guardAgents = new List<Agent>();
        private List<Agent> _surplusGuardAgents = new List<Agent>();
        private MatrixFrame _playerSpawnFrame = MatrixFrame.Identity;
        private bool _isReinforcementDue;
        private bool _isReinforcementSent;

        public PrisonBreakGuardRoster(PrisonBreakGuardAgents prisonBreakGuardAgents,
            PrisonBreakReinforcementSpawner prisonBreakReinforcementSpawner)
        {
            _prisonBreakGuardAgents = prisonBreakGuardAgents;
            _prisonBreakReinforcementSpawner = prisonBreakReinforcementSpawner;
        }

        public IReadOnlyList<Agent> GuardAgents => _guardAgents;

        /// <summary>Every guard has been put down at least once; a reinforcement may stand since.</summary>
        public bool AreDown { get; private set; }

        public bool IsAnyLeft => _guardAgents.Count > 0;

        public bool IsAnyAlarmed => _guardAgents.Any(guard => guard.IsAlarmed());

        public bool CanCallReinforcement => AreDown && !_isReinforcementDue && !_isReinforcementSent;

        /// <summary>Posts the spawned guards; the reinforcement will later come in where the player did.</summary>
        public void Post(Mission mission, MissionAgentHandler missionAgentHandler, MatrixFrame playerSpawnFrame)
        {
            _playerSpawnFrame = playerSpawnFrame;

            List<Agent> guardAgents = _prisonBreakGuardAgents.FindIn(mission);
            _surplusGuardAgents = _prisonBreakGuardAgents.SelectSurplus(guardAgents);
            _guardAgents = guardAgents.Except(_surplusGuardAgents).ToList();
            _prisonBreakGuardAgents.SetUp(mission, _guardAgents, missionAgentHandler);
        }

        public bool Contains(Agent agent) => _guardAgents.Contains(agent);

        public void FadeOutSurplus()
        {
            if (_surplusGuardAgents.Count == 0)
            {
                return;
            }

            SandBoxHelpers.MissionHelper.FadeOutAgents(_surplusGuardAgents, true, true);
            _surplusGuardAgents.Clear();
        }

        /// <returns>Whether it was a guard.</returns>
        public bool Remove(Agent agent)
        {
            if (!_guardAgents.Remove(agent))
            {
                return false;
            }

            if (_guardAgents.Count == 0)
            {
                AreDown = true;
            }

            return true;
        }

        /// <summary>The soldier comes down on the next tick, outside the engine's agent removal.</summary>
        public void CallReinforcement()
        {
            _isReinforcementDue = true;
        }

        /// <returns>The soldier sent down this tick, if any.</returns>
        public Agent? SendDueReinforcement(Mission mission)
        {
            if (!_isReinforcementDue)
            {
                return null;
            }

            _isReinforcementDue = false;
            _isReinforcementSent = true;

            Agent? soldier = _prisonBreakReinforcementSpawner.Send(mission, _playerSpawnFrame);

            if (soldier != null)
            {
                _guardAgents.Add(soldier);
            }

            return soldier;
        }
    }
}

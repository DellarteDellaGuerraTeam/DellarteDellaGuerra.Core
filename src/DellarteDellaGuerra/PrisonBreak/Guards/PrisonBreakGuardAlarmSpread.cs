using System.Collections.Generic;
using System.Linq;
using SandBox;
using SandBox.Missions.AgentBehaviors;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.PrisonBreak.Guards
{
    /// <summary>
    /// When a prison break guard becomes alarmed, the other guards within 5 m become alarmed too. The spread does not
    /// chain: a guard alarmed this way does not alarm its own neighbours, so a fight only pulls in the guards right
    /// next to the one that noticed the player.
    /// </summary>
    public sealed class PrisonBreakGuardAlarmSpread : MissionLogic
    {
        private const float SpreadDistanceSquared = 25f;
        private const float AlarmedAlarmFactor = 2f;

        private readonly HashSet<Agent> _guardsAlarmedBySpread = new HashSet<Agent>();

        public override void OnAgentAlarmedStateChanged(Agent agent, Agent.AIStateFlag flag)
        {
            if (flag != Agent.AIStateFlag.Alarmed || !IsGuard(agent))
            {
                return;
            }

            if (_guardsAlarmedBySpread.Remove(agent))
            {
                return;
            }

            List<Agent> neighbours = Mission.PlayerEnemyTeam.ActiveAgents
                .Where(guard => guard != agent && IsGuard(guard) && !guard.IsAlarmed() &&
                                guard.Position.DistanceSquared(agent.Position) < SpreadDistanceSquared)
                .ToList();

            foreach (Agent neighbour in neighbours)
            {
                _guardsAlarmedBySpread.Add(neighbour);
                neighbour.GetComponent<CampaignAgentComponent>().AgentNavigator.GetBehaviorGroup<AlarmedBehaviorGroup>()
                    .AddAlarmFactor(AlarmedAlarmFactor, agent.GetWorldPosition());
                neighbour.SetAlarmState(Agent.AIStateFlag.Alarmed);
            }
        }

        private bool IsGuard(Agent agent) =>
            agent.IsActive() && agent.IsAIControlled && agent.Team == Mission.PlayerEnemyTeam &&
            agent.GetComponent<CampaignAgentComponent>()?.AgentNavigator?.GetBehaviorGroup<AlarmedBehaviorGroup>() != null;
    }
}

using System.Collections.Generic;
using System.Linq;
using DellarteDellaGuerra.Domain.PrisonBreak.Guards;
using SandBox;
using SandBox.Missions.MissionLogics;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Objects;

namespace DellarteDellaGuerra.PrisonBreak.Guards
{
    /// <summary>
    /// What the 1.2.12 prison break did to the dungeon guards once they spawned: send home those beyond
    /// the settlement's guard count, put the rest on the enemy team, let them be alarmed but never
    /// retreat, and post each at one of the dungeon's area markers.
    /// </summary>
    public sealed class PrisonBreakGuardAgents
    {
        private readonly PrisonBreakGuardCount _prisonBreakGuardCount;

        public PrisonBreakGuardAgents(PrisonBreakGuardCount prisonBreakGuardCount)
        {
            _prisonBreakGuardCount = prisonBreakGuardCount;
        }

        public List<Agent> FindIn(Mission mission) => mission.Agents.Where(IsGuard).ToList();

        public List<Agent> SelectSurplus(List<Agent> guardAgents)
        {
            Town town = Settlement.CurrentSettlement.Town;
            int wanted = _prisonBreakGuardCount.For(town.GetWallLevel(), town.Security);

            return guardAgents.Skip(wanted).ToList();
        }

        public void SetUp(Mission mission, List<Agent> guardAgents, MissionAgentHandler missionAgentHandler)
        {
            foreach (Agent guard in guardAgents)
            {
                guard.SetTeam(mission.PlayerEnemyTeam, true);
                guard.SetAgentFlags((guard.GetAgentFlags() | AgentFlag.CanGetAlarmed) & ~AgentFlag.CanRetreat);
            }

            List<AreaMarker> areaMarkers = mission.ActiveMissionObjects.OfType<AreaMarker>().OrderBy(marker => marker.AreaIndex).ToList();

            if (areaMarkers.Count == 0)
            {
                return;
            }

            for (int i = 0; i < guardAgents.Count; i++)
            {
                guardAgents[i].GetComponent<CampaignAgentComponent>().AgentNavigator.SpecialTargetTag = areaMarkers[i % areaMarkers.Count].Tag;
                missionAgentHandler.SimulateAgent(guardAgents[i]);
            }
        }

        private static bool IsGuard(Agent agent) =>
            agent.Character is CharacterObject character &&
            (character.Occupation == Occupation.Soldier || character.Occupation == Occupation.PrisonGuard ||
             character.Occupation == Occupation.Guard);
    }
}

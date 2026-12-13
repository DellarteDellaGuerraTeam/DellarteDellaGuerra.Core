using System.Collections.Generic;
using System.Linq;
using DellarteDellaGuerra.Domain.Common.Logging.Port;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.Integration.SiegeTactics.Mission;

/// <summary>
/// Keeps a siege's defenders off the attackers' ladders. A raised ladder opens its navmesh faces to
/// everyone, and defenders chasing an enemy below walked down it and fought outside the walls:
/// Coventry had 28 at its right ladder feet, some still on ladder face 52, and Lincoln 2 at its L43
/// foot. Each defender is barred from every ladder's faces; attackers keep them.
/// </summary>
public class DefendersOffLaddersMissionLogic : MissionLogic
{
    private const float CheckInterval = 1f;

    private readonly ILogger _logger;
    private readonly HashSet<Agent> _barred = new();

    private float _nextCheckTime;

    public DefendersOffLaddersMissionLogic(ILoggerFactory loggerFactory)
    {
        _logger = loggerFactory.CreateLogger<DefendersOffLaddersMissionLogic>();
    }

    public override void OnMissionTick(float dt)
    {
        base.OnMissionTick(dt);
        var now = Mission.CurrentTime;

        if (now < _nextCheckTime || Mission.MissionTeamAIType != TaleWorlds.MountAndBlade.Mission.MissionTeamAITypeEnum.Siege)
        {
            return;
        }

        _nextCheckTime = now + CheckInterval;

        var ladderFaces = Mission.ActiveMissionObjects.OfType<SiegeLadder>()
            .Select(ladder => ladder.OnWallNavMeshId)
            .Where(faceId => faceId > 0)
            .Distinct()
            .ToList();

        if (ladderFaces.Count == 0)
        {
            return;
        }

        var newDefenders = Mission.Agents
            .Where(agent => agent.IsActive() && agent.IsHuman && agent.Team?.Side == BattleSideEnum.Defender && !_barred.Contains(agent))
            .ToList();

        foreach (var defender in newDefenders)
        {
            ladderFaces.ForEach(faceId => defender.SetAgentExcludeStateForFaceGroupId(faceId, true));
            _barred.Add(defender);
        }

        if (newDefenders.Count > 0)
        {
            _logger.Info($"[siege-ai] defenders barred from ladders: {newDefenders.Count} men, faces {string.Join(",", ladderFaces)}");
        }
    }

    public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
    {
        base.OnAgentRemoved(affectedAgent, affectorAgent, agentState, blow);
        _barred.Remove(affectedAgent);
    }
}

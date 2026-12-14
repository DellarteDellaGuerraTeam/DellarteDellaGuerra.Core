using System.Collections.Generic;
using System.Linq;
using DellarteDellaGuerra.Domain.Common.Logging.Port;
using DellarteDellaGuerra.Domain.SiegeTactics;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.Integration.SiegeTactics.Mission;

/// <summary>
/// Sends a siege's attackers through the gates once both are open, instead of up the ladders.
/// The ladder storm hands its formations back to vanilla when the gate opens (LadderStormRule), but
/// a raised ladder is often the pathfinder's shorter way in: at Corfe the gate was opened from
/// inside at t202, and by t250 up to 98 men stood at each ladder foot in vanilla's slow queue while
/// the gate stood open. Every attacker still outside is barred from the ladders' faces; men on a
/// ladder or already inside are left alone. A gate counts as open once it has stood open a while
/// (LadderStormRule.IsGateOpenForGood), not while the defenders open it for a moment, and only
/// with the inner gate open behind it (LadderStormRule.IsWayInOpen).
/// </summary>
public class AttackersThroughOpenGateMissionLogic : MissionLogic
{
    private const float CheckInterval = 1f;

    private readonly LadderStormRule _ladderStormRule;
    private readonly ILogger _logger;
    private readonly HashSet<Agent> _barred = new();

    private float _nextCheckTime;
    private float? _openSince;

    /// <summary>Whether both gates have stood open long enough to be the way in.</summary>
    public bool IsWayInOpenForGood { get; private set; }

    public AttackersThroughOpenGateMissionLogic(LadderStormRule ladderStormRule, ILoggerFactory loggerFactory)
    {
        _ladderStormRule = ladderStormRule;
        _logger = loggerFactory.CreateLogger<AttackersThroughOpenGateMissionLogic>();
    }

    public override void OnMissionTick(float dt)
    {
        base.OnMissionTick(dt);
        var now = Mission.CurrentTime;

        if (now < _nextCheckTime || Mission.MissionTeamAIType != TaleWorlds.MountAndBlade.Mission.MissionTeamAITypeEnum.Siege ||
            !Mission.IsDeploymentFinished)
        {
            return;
        }

        _nextCheckTime = now + CheckInterval;
        var siegeAi = Mission.AttackerTeam?.TeamAI as TeamAISiegeComponent;
        var outerGate = siegeAi?.OuterGate;
        var innerGate = siegeAi?.InnerGate;

        var ladderFaces = Mission.ActiveMissionObjects.OfType<SiegeLadder>()
            .Select(ladder => ladder.OnWallNavMeshId)
            .Where(faceId => faceId > 0)
            .Distinct()
            .ToList();

        if (outerGate == null || ladderFaces.Count == 0)
        {
            return;
        }

        if (!_ladderStormRule.IsWayInOpen(outerGate.IsGateOpen, innerGate == null || innerGate.IsGateOpen))
        {
            _openSince = null;
            IsWayInOpenForGood = false;
            LiftBars(ladderFaces);
            return;
        }

        _openSince ??= now;
        IsWayInOpenForGood = _ladderStormRule.IsGateOpenForGood(now - _openSince.Value);

        if (!IsWayInOpenForGood)
        {
            return;
        }

        var outside = Mission.Agents
            .Where(agent => agent.IsActive() && agent.IsHuman && agent.Team?.Side == BattleSideEnum.Attacker && !_barred.Contains(agent))
            .Where(agent => !_ladderStormRule.IsInside(agent.GetCurrentNavigationFaceId()) &&
                            !ladderFaces.Contains(agent.GetCurrentNavigationFaceId()))
            .ToList();

        foreach (var attacker in outside)
        {
            ladderFaces.ForEach(faceId => attacker.SetAgentExcludeStateForFaceGroupId(faceId, true));
            _barred.Add(attacker);
        }

        if (outside.Count > 0)
        {
            _logger.Info($"[siege-ai] gates open: {outside.Count} attackers outside barred from ladders, faces {string.Join(",", ladderFaces)}");
        }
    }

    // A gate opened only for the defenders' sally closes again: the ladders are the way in once more.
    private void LiftBars(List<int> ladderFaces)
    {
        if (_barred.Count == 0)
        {
            return;
        }

        foreach (var attacker in _barred.Where(agent => agent.IsActive()))
        {
            ladderFaces.ForEach(faceId => attacker.SetAgentExcludeStateForFaceGroupId(faceId, false));
        }

        _logger.Info($"[siege-ai] a gate shut again: {_barred.Count} attackers may use the ladders");
        _barred.Clear();
    }

    public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
    {
        base.OnAgentRemoved(affectedAgent, affectorAgent, agentState, blow);
        _barred.Remove(affectedAgent);
    }
}

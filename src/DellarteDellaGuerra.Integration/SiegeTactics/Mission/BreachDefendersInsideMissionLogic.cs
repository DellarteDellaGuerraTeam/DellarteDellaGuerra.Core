using System.Collections.Generic;
using System.Linq;
using DellarteDellaGuerra.Domain.Common.Logging.Port;
using DellarteDellaGuerra.Domain.SiegeTactics;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.Integration.SiegeTactics.Mission;

/// <summary>
/// Keeps the defenders of a breached castle inside it. A breach's defenders are only ordered to
/// its middle, and each man then walks to the nearest enemy: at Lincoln, walls down, 74 to 172
/// defenders fought on the slope outside the left breach for 90 s while its attackers stood 12 to
/// 15 m out. Every defender is barred from each breach's outside rubble faces, so he fights from
/// the rubble crest and the attackers climb to him. The face a man stands on is never barred
/// (BreachHoldRule.BreachFacesToBar), or he would be stranded on it.
/// </summary>
public class BreachDefendersInsideMissionLogic : MissionLogic
{
    private const float TickSeconds = 1f;
    private const float ReportSeconds = 10f;
    private const int OutsideGroundFace = 0;

    private readonly BreachHoldRule _breachHoldRule;
    private readonly ILogger _logger;
    private readonly BreachRubbleFaces _breachRubbleFaces = new();
    private readonly BreachFaceBars _breachFaceBars = new();
    private readonly Dictionary<Agent, int> _barredFaceCountOfMan = new();

    private List<int> _outsideRubbleFaces = new();
    private float _nextTickTime;
    private float _nextReportTime;

    public BreachDefendersInsideMissionLogic(BreachHoldRule breachHoldRule, ILoggerFactory loggerFactory)
    {
        _breachHoldRule = breachHoldRule;
        _logger = loggerFactory.CreateLogger<BreachDefendersInsideMissionLogic>();
    }

    public override void OnMissionTick(float dt)
    {
        if (Mission.CurrentTime < _nextTickTime || !Mission.IsDeploymentFinished ||
            Mission.MissionTeamAIType != TaleWorlds.MountAndBlade.Mission.MissionTeamAITypeEnum.Siege)
        {
            return;
        }

        _nextTickTime = Mission.CurrentTime + TickSeconds;
        UpdateOutsideRubbleFaces();

        if (_outsideRubbleFaces.Count == 0)
        {
            return;
        }

        var defenders = Mission.Agents
            .Where(agent => agent.IsActive() && agent.IsHuman && agent.Team?.Side == BattleSideEnum.Defender)
            .ToList();

        foreach (var defender in defenders)
        {
            Bar(defender);
        }

        Report(defenders);
    }

    public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
    {
        _barredFaceCountOfMan.Remove(affectedAgent);
        _breachFaceBars.Lift(affectedAgent);
    }

    private void UpdateOutsideRubbleFaces()
    {
        var faces = Mission.ActiveMissionObjects.FindAllWithType<WallSegment>()
            .Where(wall => wall.IsBreachedWall)
            .Select(_breachRubbleFaces.OutsideOf)
            .Where(face => face > 0)
            .Distinct()
            .OrderBy(face => face)
            .ToList();

        if (faces.SequenceEqual(_outsideRubbleFaces))
        {
            return;
        }

        _outsideRubbleFaces = faces;
        _barredFaceCountOfMan.Clear();
        _logger.Info($"[siege-ai] breach defenders kept inside: outside rubble faces {string.Join(",", faces)}");
    }

    // A man standing on an outside rubble face is barred from the others only, and barred again
    // once he has stepped off it.
    private void Bar(Agent defender)
    {
        if (_barredFaceCountOfMan.TryGetValue(defender, out var barred) && barred == _outsideRubbleFaces.Count)
        {
            return;
        }

        var faces = _breachHoldRule.BreachFacesToBar(_outsideRubbleFaces, defender.GetCurrentNavigationFaceId());
        _breachFaceBars.Bar(defender, faces);
        _barredFaceCountOfMan[defender] = faces.Count;
    }

    private void Report(List<Agent> defenders)
    {
        if (Mission.CurrentTime < _nextReportTime)
        {
            return;
        }

        _nextReportTime = Mission.CurrentTime + ReportSeconds;
        var onGround = defenders.Count(agent => agent.GetCurrentNavigationFaceId() == OutsideGroundFace);
        var onRubble = defenders.Count(agent => _outsideRubbleFaces.Contains(agent.GetCurrentNavigationFaceId()));

        if (onGround + onRubble > 0)
        {
            _logger.Debug($"[siege-ai t={Mission.CurrentTime:0}] defenders outside: {onGround} on outside ground, {onRubble} on outside rubble");
        }
    }
}

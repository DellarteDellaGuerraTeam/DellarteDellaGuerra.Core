using System.Collections.Generic;
using System.Linq;
using DellarteDellaGuerra.Domain.Common.Logging.Port;
using DellarteDellaGuerra.Domain.SiegeTactics;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.Integration.SiegeTactics.Mission;

/// <summary>
/// Sends the men of each breach lane's formation to their own breach while they are outside the
/// walls (see BreachHoldRule), when the AI attacks through two or more breaches. Each man is moved
/// on his own to his breach's outside rubble (BreachOutsideRubble), and let go there or once inside, where the
/// formation's charge takes over. Only AI formations of the siege attacker's team AI are steered:
/// the player's orders or a single breach let every man go at once. A formation given two
/// breaches is held to the first.
/// </summary>
public class BreachLanesMissionLogic : MissionLogic
{
    private const float TickSeconds = 1f;

    private readonly BreachHoldRule _breachHoldRule;
    private readonly LadderStormRule _ladderStormRule;
    private readonly ILogger _logger;
    private readonly BreachOutsideRubble _breachOutsideRubble = new();
    private readonly Dictionary<Agent, WallSegment> _breachOfMan = new();
    private readonly HashSet<Agent> _beenInside = new();

    private float _nextTickTime;
    private int _loggedBreaches;

    public BreachLanesMissionLogic(BreachHoldRule breachHoldRule, LadderStormRule ladderStormRule, ILoggerFactory loggerFactory)
    {
        _breachHoldRule = breachHoldRule;
        _ladderStormRule = ladderStormRule;
        _logger = loggerFactory.CreateLogger<BreachLanesMissionLogic>();
    }

    public override void OnMissionTick(float dt)
    {
        if (Mission.CurrentTime < _nextTickTime || TeamAISiegeComponent.SiegeLanes == null || !Mission.IsDeploymentFinished)
        {
            return;
        }

        _nextTickTime = Mission.CurrentTime + TickSeconds;

        var breaches = Mission.Teams
            .Where(team => team.Side == BattleSideEnum.Attacker && team.TeamAI is TeamAISiegeAttacker)
            .SelectMany(BreachesOf)
            .GroupBy(breach => breach.Formation)
            .Select(formationBreaches => formationBreaches.First())
            .ToList();

        if (breaches.Select(breach => breach.Wall).Distinct().Count() < 2)
        {
            ReleaseAll();
            return;
        }

        LogOnce(breaches);

        foreach (var agent in _breachOfMan.Keys
                     .Where(agent => !agent.IsActive() || !breaches.Any(breach => breach.Formation == agent.Formation && breach.Wall == _breachOfMan[agent]))
                     .ToList())
        {
            Release(agent);
        }

        foreach (var breach in breaches)
        {
            var otherRubble = breaches.Where(other => other.Wall != breach.Wall).Select(other => _breachOutsideRubble.Of(other.Wall)).ToList();
            breach.Formation.ApplyActionOnEachUnit(agent => Hold(agent, breach.Wall, otherRubble));
        }
    }

    private static IEnumerable<(Formation Formation, WallSegment Wall)> BreachesOf(Team team)
    {
        return TeamAISiegeComponent.SiegeLanes
            .Where(lane => lane.IsBreach && !lane.CalculateIsLaneUnusable())
            .Select(lane => (Formation: lane.GetLastAssignedFormation(team.TeamIndex),
                Wall: lane.DefensePoints.OfType<WallSegment>().FirstOrDefault(wall => wall.IsBreachedWall)))
            .Where(breach => breach.Formation != null && breach.Wall != null && breach.Formation.IsAIControlled &&
                             breach.Formation.CountOfUnits > 0)
            .Select(breach => (breach.Formation!, breach.Wall!));
    }

    private void Hold(Agent agent, WallSegment wall, List<WorldPosition> otherRubble)
    {
        if (agent.IsUsingGameObject || agent.AIMoveToGameObjectIsEnabled() || agent.IsDetachedFromFormation)
        {
            return;
        }

        var breach = _breachOutsideRubble.Of(wall);
        var isInside = _ladderStormRule.IsInside(agent.GetCurrentNavigationFaceId());

        if (isInside)
        {
            _beenInside.Add(agent);
        }

        var metresToOtherBreach = otherRubble.Min(other => agent.Position.AsVec2.Distance(other.AsVec2));

        if (!_breachHoldRule.ShouldHold(isInside, _beenInside.Contains(agent), agent.Position.AsVec2.Distance(breach.AsVec2), metresToOtherBreach))
        {
            Release(agent);
            return;
        }

        if (_breachOfMan.TryGetValue(agent, out var held) && held == wall)
        {
            return;
        }

        agent.SetScriptedPosition(ref breach, addHumanLikeDelay: false);
        _breachOfMan[agent] = wall;
    }

    private void LogOnce(List<(Formation Formation, WallSegment Wall)> breaches)
    {
        if (breaches.Count == _loggedBreaches)
        {
            return;
        }

        _loggedBreaches = breaches.Count;
        _logger.Info("[siege-ai] breach lanes held: " + string.Join(" ", breaches.Select(breach =>
            $"{breach.Formation.FormationIndex}[n={breach.Formation.CountOfUnits}]->({_breachOutsideRubble.Of(breach.Wall).X:0},{_breachOutsideRubble.Of(breach.Wall).Y:0})")));
    }

    private void ReleaseAll()
    {
        foreach (var agent in _breachOfMan.Keys.ToList())
        {
            Release(agent);
        }
    }

    private void Release(Agent agent)
    {
        if (_breachOfMan.Remove(agent) && agent.IsActive())
        {
            agent.DisableScriptedMovement();
        }
    }
}

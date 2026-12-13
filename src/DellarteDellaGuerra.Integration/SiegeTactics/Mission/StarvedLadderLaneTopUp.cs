using System.Collections.Generic;
using System.Linq;
using DellarteDellaGuerra.Domain.Common.Logging.Port;
using DellarteDellaGuerra.Domain.SiegeTactics;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.Integration.SiegeTactics.Mission;

/// <summary>
/// Hands men from a crowded lane's formation to a starved one's (see StarvedLadderLaneRule): the men
/// outside the walls nearest the starved lane. Vanilla's own transfer is locked once one attacker is
/// inside the walls, so the men are moved one by one. Breach lanes count too: at Eilan, with both
/// walls breached, 509 men took the left breach while 40 archers held the right one.
/// </summary>
public class StarvedLadderLaneTopUp
{
    private readonly Team _team;
    private readonly StarvedLadderLaneRule _starvedLadderLaneRule;
    private readonly ILogger _logger;

    public StarvedLadderLaneTopUp(Team team, StarvedLadderLaneRule starvedLadderLaneRule, ILogger logger)
    {
        _team = team;
        _starvedLadderLaneRule = starvedLadderLaneRule;
        _logger = logger;
    }

    /// <summary>Tops up the most starved ladder or breach lane; true if men were moved.</summary>
    public bool TopUp()
    {
        // At deployment's end the team AI already ticks, but a breach lane's position is not set up
        // yet: reading its navmesh height killed the game at Eilan with both walls down.
        if (!TaleWorlds.MountAndBlade.Mission.Current.IsDeploymentFinished)
        {
            return false;
        }

        var ladderLanes = TeamAISiegeComponent.SiegeLanes?
            .Where(lane => !lane.CalculateIsLaneUnusable() && !lane.HasGate)
            .Select(lane => (Lane: lane, Formation: lane.GetLastAssignedFormation(_team.TeamIndex)))
            .Where(pair => pair.Formation != null && pair.Formation.CountOfUnits > 0 && pair.Formation.IsAIControlled)
            .ToList();

        if (ladderLanes == null || ladderLanes.Count < 2)
        {
            return false;
        }

        var starved = ladderLanes.OrderBy(pair => pair.Formation.CountOfUnits).First();
        var crowded = ladderLanes.OrderByDescending(pair => pair.Formation.CountOfUnits).First();
        var count = _starvedLadderLaneRule.MenToHandOver(starved.Formation.CountOfUnits, crowded.Formation.CountOfUnits);

        if (count == 0)
        {
            return false;
        }

        var starvedLanePosition = starved.Lane.GetCurrentAttackerPosition().AsVec2;
        var candidates = new List<Agent>();

        crowded.Formation.ApplyActionOnEachUnit(agent =>
        {
            if (!agent.IsDetachedFromFormation && !agent.IsUsingGameObject && !agent.AIMoveToGameObjectIsEnabled() && !IsInside(agent))
            {
                candidates.Add(agent);
            }
        });

        var men = candidates
            .OrderBy(agent => agent.Position.AsVec2.DistanceSquared(starvedLanePosition))
            .Take(count)
            .ToList();

        men.ForEach(agent => agent.Formation = starved.Formation);

        _logger.Info($"[siege-ai] topped up starved lane: {men.Count} men " +
                     $"{crowded.Formation.FormationIndex}[{crowded.Lane.LaneSide}] -> " +
                     $"{starved.Formation.FormationIndex}[{starved.Lane.LaneSide}], now n={crowded.Formation.CountOfUnits}/{starved.Formation.CountOfUnits}");

        return men.Count > 0;
    }

    // Vanilla's inside test: the face group ids inside the walls end in 1.
    private static bool IsInside(Agent agent)
    {
        return agent.GetCurrentNavigationFaceId() % 10 == 1;
    }
}

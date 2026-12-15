using System.Collections.Generic;
using System.Linq;
using DellarteDellaGuerra.Domain.Common.Logging.Port;
using DellarteDellaGuerra.Domain.SiegeTactics;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.Integration.SiegeTactics.Mission;

/// <summary>
/// Hands men from the largest ladder lane's formation to the ram lane's while the ram pushes at a
/// shut gate (see RamCrewRule): the men nearest the ram, outside the walls and on no machine. Only
/// foot men without a bow or crossbow count as its crew: at Framlingham the ram lane fell to 60
/// archers once its mixed formation, its infantry shot off the ram, turned cavalry, and the ram
/// stood still with a "full" crew (run 99).
/// </summary>
public class RamCrewTopUp
{
    private readonly Team _team;
    private readonly RamCrewRule _ramCrewRule;
    private readonly ILogger _logger;

    public RamCrewTopUp(Team team, RamCrewRule ramCrewRule, ILogger logger)
    {
        _team = team;
        _ramCrewRule = ramCrewRule;
        _logger = logger;
    }

    /// <summary>Tops up the ram lane's formation; true if men were moved.</summary>
    public bool TopUp()
    {
        if (!TaleWorlds.MountAndBlade.Mission.Current.IsDeploymentFinished)
        {
            return false;
        }

        var lanes = TeamAISiegeComponent.SiegeLanes?
            .Where(lane => !lane.CalculateIsLaneUnusable())
            .Select(lane => (Lane: lane, Formation: lane.GetLastAssignedFormation(_team.TeamIndex)))
            .Where(pair => pair.Formation != null && pair.Formation.CountOfUnits > 0 && pair.Formation.IsAIControlled)
            .ToList();
        if (lanes == null)
        {
            return false;
        }

        // A value tuple: no gate lane left shut gives (null, null), never null.
        var ramLane = lanes.FirstOrDefault(pair => pair.Lane.HasGate && !pair.Lane.IsOpen);
        var ram = ramLane.Lane?.PrimarySiegeWeapons.OfType<BatteringRam>().FirstOrDefault(r => !r.IsDestroyed);

        if (ramLane.Formation == null || ram == null)
        {
            return false;
        }

        var giver = lanes.Where(pair => !pair.Lane.HasGate).OrderByDescending(pair => pair.Formation.CountOfUnits).FirstOrDefault();

        if (giver.Formation == null)
        {
            return false;
        }

        var count = _ramCrewRule.MenToHandOver(true, CrewOf(ramLane.Formation), giver.Formation.CountOfUnits);

        if (count == 0)
        {
            return false;
        }

        var ramPosition = ram.GameEntity.GlobalPosition.AsVec2;
        var candidates = new List<Agent>();

        giver.Formation.ApplyActionOnEachUnit(agent =>
        {
            if (!agent.IsDetachedFromFormation && !agent.IsUsingGameObject && !agent.AIMoveToGameObjectIsEnabled())
            {
                candidates.Add(agent);
            }
        });

        var men = candidates.Where(IsRamCrew).OrderBy(agent => agent.Position.AsVec2.DistanceSquared(ramPosition)).Take(count).ToList();
        men.ForEach(agent => agent.Formation = ramLane.Formation);

        _logger.Info($"[siege-ai] crewed the ram: {men.Count} men {giver.Formation.FormationIndex}[{giver.Lane.LaneSide}] -> " +
                     $"{ramLane.Formation.FormationIndex}[{ramLane.Lane.LaneSide}], " +
                     $"now n={giver.Formation.CountOfUnits}/{ramLane.Formation.CountOfUnits}");

        return men.Count > 0;
    }

    private static int CrewOf(Formation formation)
    {
        var crew = 0;
        formation.ApplyActionOnEachUnit(agent => crew += IsRamCrew(agent) ? 1 : 0);

        return crew;
    }

    private static bool IsRamCrew(Agent agent)
    {
        return !agent.HasMount && !agent.IsRangedCached;
    }
}

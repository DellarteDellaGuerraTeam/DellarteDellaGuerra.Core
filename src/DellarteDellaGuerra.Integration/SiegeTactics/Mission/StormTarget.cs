using System;
using System.Collections.Generic;
using System.Linq;
using DellarteDellaGuerra.Domain.Common.Logging.Port;
using DellarteDellaGuerra.Domain.SiegeTactics;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.Integration.SiegeTactics.Mission;

/// <summary>
/// The enemy formation a storming formation charges (StormTargetRule). Reachability is walked
/// from one of the formation's men over the wall to a man of each enemy formation, never from a
/// median, which can lie off the navmesh. With nobody over the wall yet, nothing counts as
/// reachable and the nearest formation is charged, as before.
/// </summary>
public class StormTarget
{
    // Paths are costly: one per enemy formation every couple of seconds is enough.
    private const float PathRefreshSeconds = 2f;

    private readonly StormTargetRule _stormTargetRule;
    private readonly LadderStormRule _ladderStormRule;
    private readonly ILogger _logger;
    private readonly Dictionary<Formation, bool> _reachable = new();

    private float _nextPathTime;
    private Formation? _target;

    public StormTarget(StormTargetRule stormTargetRule, LadderStormRule ladderStormRule, ILogger logger)
    {
        _stormTargetRule = stormTargetRule;
        _ladderStormRule = ladderStormRule;
        _logger = logger;
    }

    public Formation? Choose(Formation formation, Vec2 laddersCentre)
    {
        var enemies = TaleWorlds.MountAndBlade.Mission.Current.Teams
            .Where(team => team.IsEnemyOf(formation.Team))
            .SelectMany(team => team.FormationsIncludingEmpty)
            .Where(enemy => enemy.CountOfUnits > 0)
            .ToList();

        if (enemies.Count == 0)
        {
            return null;
        }

        RefreshReachability(formation, enemies);
        var index = _stormTargetRule.Choose(
            enemies.Select(enemy => enemy.CountOfUnits).ToList(),
            enemies.Select(enemy => enemy.CachedMedianPosition.AsVec2.Distance(laddersCentre)).ToList(),
            enemies.Select(enemy => _reachable.TryGetValue(enemy, out var reachable) && reachable).ToList());
        var target = enemies[index];

        if (target != _target)
        {
            _target = target;
            _logger.Info($"[siege-ai] storm target: {formation.FormationIndex}[n={formation.CountOfUnits}] " +
                         $"side={formation.AI.Side} -> {target.FormationIndex}[n={target.CountOfUnits}] | " +
                         string.Join(" ", enemies.Select(enemy =>
                             $"{enemy.FormationIndex}[n={enemy.CountOfUnits} reachable={_reachable.TryGetValue(enemy, out var r) && r}]")));
        }

        return target;
    }

    private void RefreshReachability(Formation formation, List<Formation> enemies)
    {
        var now = TaleWorlds.MountAndBlade.Mission.Current.CurrentTime;

        if (now < _nextPathTime)
        {
            return;
        }

        _nextPathTime = now + PathRefreshSeconds;
        _reachable.Clear();
        var start = ManOverTheWall(formation);

        if (start == null)
        {
            return;
        }

        var from = start.GetWorldPosition();

        foreach (var enemy in enemies)
        {
            var man = UnitNearestMedian(enemy);
            _reachable[enemy] = man != null && HasPath(from, man.GetWorldPosition());
        }
    }

    private Agent? ManOverTheWall(Formation formation)
    {
        Agent? found = null;

        formation.ApplyActionOnEachUnit(agent =>
        {
            if (found == null && _ladderStormRule.IsInside(agent.GetCurrentNavigationFaceId()))
            {
                found = agent;
            }
        });

        return found;
    }

    private static Agent? UnitNearestMedian(Formation formation)
    {
        var median = formation.CachedMedianPosition.AsVec2;
        Agent? nearest = null;
        var nearestDistance = float.MaxValue;

        formation.ApplyActionOnEachUnit(agent =>
        {
            var distance = agent.Position.AsVec2.DistanceSquared(median);

            if (distance < nearestDistance)
            {
                nearest = agent;
                nearestDistance = distance;
            }
        });

        return nearest;
    }

    private static bool HasPath(WorldPosition from, WorldPosition to)
    {
        return TaleWorlds.MountAndBlade.Mission.Current.Scene.GetPathDistanceBetweenPositions(ref from, ref to, 0.1f, out _);
    }
}

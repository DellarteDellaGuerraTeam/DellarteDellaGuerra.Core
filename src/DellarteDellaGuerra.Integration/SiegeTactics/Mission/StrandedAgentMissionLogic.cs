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
/// Puts a soldier stranded off the navmesh in a siege back on the navmesh beside him (see
/// StrandedAgentRule), so that he can move and be reached again.
/// </summary>
public class StrandedAgentMissionLogic : MissionLogic
{
    private const float CheckInterval = 2f;
    private const float StillMetres = 0.5f;

    // Rings searched around the man for navmesh at his own height.
    private static readonly float[] SearchRadii = { 1f, 2f, 3f, 4f };
    private const int SearchDirections = 12;
    private const float SameHeightMetres = 1.5f;

    private readonly StrandedAgentRule _strandedAgentRule;
    private readonly ILogger _logger;
    private readonly Dictionary<Agent, (Vec3 Position, float Since)> _still = new();

    private float _nextCheckTime;

    public StrandedAgentMissionLogic(StrandedAgentRule strandedAgentRule, ILoggerFactory loggerFactory)
    {
        _strandedAgentRule = strandedAgentRule;
        _logger = loggerFactory.CreateLogger<StrandedAgentMissionLogic>();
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

        foreach (var gone in _still.Keys.Where(agent => !agent.IsActive()).ToList())
        {
            _still.Remove(gone);
        }

        foreach (var agent in Mission.Agents.Where(agent => agent.IsActive() && agent.IsHuman && agent.IsAIControlled).ToList())
        {
            Check(agent, now);
        }
    }

    private void Check(Agent agent, float now)
    {
        var position = agent.Position;

        if (!_still.TryGetValue(agent, out var still) || still.Position.Distance(position) > StillMetres)
        {
            _still[agent] = (position, now);
            return;
        }

        var metresToHisFace = Math.Abs(agent.GetWorldPosition().GetNavMeshZ() - position.z);

        if (!_strandedAgentRule.ShouldPutBackOnNavmesh(metresToHisFace, now - still.Since))
        {
            return;
        }

        var place = NavmeshBeside(position);
        _still.Remove(agent);

        if (place == null)
        {
            _logger.Info($"[siege-ai] stranded agent left: {agent.Team?.Side} at ({position.x:F1},{position.y:F1},{position.z:F1}), " +
                         $"face {metresToHisFace:F1} m away, no navmesh within {SearchRadii.Last():F0} m");
            return;
        }

        agent.TeleportToPosition(place.Value);
        _logger.Info($"[siege-ai] stranded agent moved: {agent.Team?.Side} retreating={agent.IsRetreating()} " +
                     $"from ({position.x:F1},{position.y:F1},{position.z:F1}) to ({place.Value.x:F1},{place.Value.y:F1},{place.Value.z:F1}), " +
                     $"his face was {metresToHisFace:F1} m away");
    }

    // The nearest point around the man whose navmesh face is at his own height.
    private Vec3? NavmeshBeside(Vec3 position)
    {
        var scene = Mission.Scene;

        foreach (var radius in SearchRadii)
        {
            for (var direction = 0; direction < SearchDirections; direction++)
            {
                var angle = direction * 2f * MathF.PI / SearchDirections;
                var point = position + new Vec3(MathF.Cos(angle), MathF.Sin(angle)) * radius;
                var candidate = new WorldPosition(scene, UIntPtr.Zero, point, false);

                if (Math.Abs(candidate.GetNavMeshZ() - position.z) <= SameHeightMetres)
                {
                    return candidate.GetNavMeshVec3();
                }
            }
        }

        return null;
    }
}

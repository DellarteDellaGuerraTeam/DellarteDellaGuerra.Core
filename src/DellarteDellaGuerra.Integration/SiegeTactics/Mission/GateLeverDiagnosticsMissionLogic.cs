using System.Collections.Generic;
using System.Linq;
using DellarteDellaGuerra.Domain.Common.Logging.Port;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.Integration.SiegeTactics.Mission;

/// <summary>
/// Diagnostic for gates that open and shut in a loop (Coventry, Norwich, Lincoln every 3.5 s, Clun 17
/// times in 130 s). Logs every gate state change and every man who walks to or takes a gate's
/// standing point: his side, formation and behaviour, and who stands near him at that moment, so the
/// log shows who shuts a gate the attackers opened and whether enemies were in the gateway.
/// </summary>
public class GateLeverDiagnosticsMissionLogic : MissionLogic
{
    private const float NearMetres = 5f;

    private readonly ILogger _logger;
    private readonly Dictionary<CastleGate, CastleGate.GateState> _states = new();
    private readonly Dictionary<CastleGate, string> _formations = new();
    private readonly Dictionary<StandingPoint, (Agent? User, Agent? Mover)> _points = new();

    public GateLeverDiagnosticsMissionLogic(ILoggerFactory loggerFactory)
    {
        _logger = loggerFactory.CreateLogger<GateLeverDiagnosticsMissionLogic>();
    }

    public override void OnMissionTick(float dt)
    {
        base.OnMissionTick(dt);

        if (Mission.MissionTeamAIType != TaleWorlds.MountAndBlade.Mission.MissionTeamAITypeEnum.Siege || !Mission.IsDeploymentFinished)
        {
            return;
        }

        foreach (var gate in Mission.ActiveMissionObjects.OfType<CastleGate>())
        {
            CheckState(gate);
            CheckFormations(gate);
            CheckPoints(gate);
        }
    }

    // Who claims the gate: a defender formation taking an open gate is the start of the open-shut loop.
    private void CheckFormations(CastleGate gate)
    {
        var formations = string.Join(",", gate.UserFormations.Select(formation =>
            $"{formation.Team?.Side}:{formation.FormationIndex}[{formation.AI?.ActiveBehavior?.GetType().Name}]"));

        if (_formations.TryGetValue(gate, out var was) && was == formations)
        {
            return;
        }

        _formations[gate] = formations;
        _logger.Info($"[siege-gate-lever t={Mission.CurrentTime:F1}] {Name(gate)} state={gate.State} disabledForAI={gate.IsDisabledForAI} " +
                     $"formations [{was}] -> [{formations}]");
    }

    private void CheckState(CastleGate gate)
    {
        if (_states.TryGetValue(gate, out var was) && was == gate.State)
        {
            return;
        }

        _states[gate] = gate.State;
        var formations = string.Join(",", gate.UserFormations.Select(formation =>
            $"{formation.Team?.Side}:{formation.FormationIndex}[{formation.AI?.ActiveBehavior?.GetType().Name}]"));
        var near = Near(gate.GameEntity.GlobalPosition);
        _logger.Info($"[siege-gate-lever t={Mission.CurrentTime:F1}] {Name(gate)} state {was}->{gate.State} destroyed={gate.IsDestroyed} " +
                     $"disabledForAI={gate.IsDisabledForAI} formations=[{formations}] nearGate att={near.Attackers} def={near.Defenders}");
    }

    private void CheckPoints(CastleGate gate)
    {
        foreach (var point in gate.StandingPoints)
        {
            var now = (point.UserAgent, point.HasAIMovingTo ? point.MovingAgent : null);
            _points.TryGetValue(point, out var was);
            _points[point] = now;

            if (now.Item1 != null && now.Item1 != was.User)
            {
                Log(gate, point, now.Item1, "uses");
            }

            if (now.Item2 != null && now.Item2 != was.Mover)
            {
                Log(gate, point, now.Item2, "walks to");
            }
        }
    }

    private void Log(CastleGate gate, StandingPoint point, Agent agent, string what)
    {
        var at = agent.Position;
        var near = Near(at);
        var enemySide = agent.Team?.Side == BattleSideEnum.Attacker ? BattleSideEnum.Defender : BattleSideEnum.Attacker;
        var nearestEnemy = Mission.Agents
            .Where(other => other.IsActive() && other.Team?.Side == enemySide)
            .Select(other => other.Position.Distance(at))
            .DefaultIfEmpty(float.MaxValue)
            .Min();
        _logger.Info($"[siege-gate-lever t={Mission.CurrentTime:F1}] {Name(gate)} state={gate.State} {agent.Team?.Side} agent {agent.Index} " +
                     $"{what} {string.Join("/", point.GameEntity.Tags)} from ({at.x:F1},{at.y:F1},{at.z:F1}) " +
                     $"dist={at.Distance(point.GameEntity.GlobalPosition):F1} formation={agent.Formation?.FormationIndex}" +
                     $"[{agent.Formation?.AI?.ActiveBehavior?.GetType().Name}] nearestEnemy={nearestEnemy:F1} " +
                     $"within{NearMetres:F0}m att={near.Attackers} def={near.Defenders}");
    }

    private (int Attackers, int Defenders) Near(Vec3 at)
    {
        var attackers = 0;
        var defenders = 0;

        foreach (var agent in Mission.Agents)
        {
            if (!agent.IsActive() || agent.Position.Distance(at) > NearMetres || agent.Position.z < at.z - 2f || agent.Position.z > at.z + 4f)
            {
                continue;
            }

            if (agent.Team?.Side == BattleSideEnum.Attacker)
            {
                attackers++;
            }
            else if (agent.Team?.Side == BattleSideEnum.Defender)
            {
                defenders++;
            }
        }

        return (attackers, defenders);
    }

    private static string Name(CastleGate gate)
    {
        return gate.GameEntity.HasTag(CastleGate.InnerGateTag) ? "inner" : "outer";
    }
}

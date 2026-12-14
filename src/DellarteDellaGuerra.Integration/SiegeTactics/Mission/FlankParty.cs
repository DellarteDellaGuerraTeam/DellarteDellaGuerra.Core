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
/// Part of a stalled storming formation's idle men sent another way (FlankPartyRule): first to the
/// court side of the shut gate, where GateOpeners' man opens it, else round behind the enemy the
/// formation is fighting. The men stay in their formation; each is sent with a scripted move,
/// which still lets him fight whoever he meets. When every goal's shortest walk runs through the
/// fight, the party goes by a waypoint whose two legs go round it (FlankDetour), each man on to the
/// goal once he reaches the waypoint.
///
/// The party is let go once its gate is open, once it stands behind the enemy, or after two
/// minutes. The formation's own charge then takes the men again.
/// </summary>
public class FlankParty
{
    private const float CheckSeconds = 2f;
    private const float FightingMetres = 3f;
    private const float ArrivedMetres = 5f;
    private const float LongestHoldSeconds = 120f;

    // Distances along the gate axis, on the gate's castle side, that the party may stand at. Several,
    // because a single point can fall on a patch with no path to it (see BehaviorBreakInnerGate).
    private static readonly float[] GateSideOffsets = { 2f, 6f, 10f };

    private readonly FlankPartyRule _flankPartyRule;
    private readonly LadderStormRule _ladderStormRule;
    private readonly ILogger _logger;
    private readonly FlankDetour _flankDetour;
    private readonly List<Agent> _party = new();
    private readonly HashSet<Agent> _pastWaypoint = new();

    private CastleGate? _gate;
    private Vec3 _goal;
    private Vec3? _waypoint;
    private float _sentAt;
    private float _stalledSince = -1f;
    private float _nextCheckTime;

    public FlankParty(FlankPartyRule flankPartyRule, LadderStormRule ladderStormRule, ILogger logger)
    {
        _flankPartyRule = flankPartyRule;
        _ladderStormRule = ladderStormRule;
        _logger = logger;
        _flankDetour = new FlankDetour(flankPartyRule, ladderStormRule);
    }

    public void Tick(Formation formation)
    {
        var now = TaleWorlds.MountAndBlade.Mission.Current.CurrentTime;

        if (now < _nextCheckTime)
        {
            return;
        }

        _nextCheckTime = now + CheckSeconds;
        _party.RemoveAll(agent => !agent.IsActive() || agent.Formation != formation);

        if (_party.Count > 0)
        {
            KeepOrLetGo(formation, now);
            return;
        }

        TrySend(formation, now);
    }

    public void LetGo(Formation formation, string reason)
    {
        if (_party.Count == 0)
        {
            return;
        }

        foreach (var agent in _party.Where(agent => agent.IsActive()))
        {
            agent.DisableScriptedMovement();
        }

        _logger.Info($"[siege-ai] flank party let go: {formation.FormationIndex}[n={formation.CountOfUnits}] " +
                     $"side={formation.AI.Side} men={_party.Count} reason={reason}");
        _party.Clear();
        _pastWaypoint.Clear();
        _gate = null;
        _waypoint = null;
    }

    private void KeepOrLetGo(Formation formation, float now)
    {
        SendOnPastTheWaypoint();
        var arrived = _party.Any(agent => (_waypoint == null || _pastWaypoint.Contains(agent)) &&
                                          agent.Position.DistanceSquared(_goal) < ArrivedMetres * ArrivedMetres);
        var reason =
            _gate != null && (_gate.IsGateOpen || _gate.IsDestroyed) ? "gate_open" :
            _gate == null && arrived ? "behind_the_enemy" :
            now - _sentAt > LongestHoldSeconds ? "timed_out" :
            null;

        if (reason != null)
        {
            LetGo(formation, reason);
        }
    }

    private void TrySend(Formation formation, float now)
    {
        var inside = new List<Agent>();
        formation.ApplyActionOnEachUnit(agent =>
        {
            if (IsFree(agent) && _ladderStormRule.IsInside(agent.GetCurrentNavigationFaceId()))
            {
                inside.Add(agent);
            }
        });

        var mission = TaleWorlds.MountAndBlade.Mission.Current;
        var fighting = inside.Where(agent => mission.GetClosestEnemyAgent(formation.Team, agent.Position, FightingMetres) != null).ToList();
        var idle = inside.Except(fighting).ToList();

        if (!_flankPartyRule.IsStalled(inside.Count, fighting.Count, idle.Count))
        {
            _stalledSince = -1f;
            _flankDetour.Reset();
            return;
        }

        if (_stalledSince < 0f)
        {
            _stalledSince = now;
        }

        if (!_flankPartyRule.HasStalledLongEnough(now - _stalledSince))
        {
            return;
        }

        var front = Medoid(fighting);
        var rear = idle.OrderByDescending(agent => agent.Position.DistanceSquared(front.Position)).First();

        var goals = Goals(formation, front).ToList();

        foreach (var (goal, gate) in goals)
        {
            if (GoesAround(rear, front, goal, out var paths))
            {
                Send(formation, idle, rear, goal, gate, null, now, paths);
                return;
            }
        }

        if (goals.Count > 0 && _flankDetour.Find(rear, front, goals[0].Goal) is { } waypoint)
        {
            Send(formation, idle, rear, goals[0].Goal, goals[0].Gate, waypoint, now, "detour");
        }
    }

    // Each man who reaches the waypoint goes on to the goal; the rest keep making for the waypoint.
    private void SendOnPastTheWaypoint()
    {
        if (_waypoint is not { } waypoint)
        {
            return;
        }

        var scene = TaleWorlds.MountAndBlade.Mission.Current.Scene;

        foreach (var agent in _party.Where(agent => !_pastWaypoint.Contains(agent) &&
                                                    agent.Position.DistanceSquared(waypoint) < ArrivedMetres * ArrivedMetres))
        {
            var target = new WorldPosition(scene, UIntPtr.Zero, _goal, false);
            agent.SetScriptedPosition(ref target, addHumanLikeDelay: false);
            _pastWaypoint.Add(agent);
        }
    }

    private bool GoesAround(Agent rear, Agent front, Vec3 goal, out string paths)
    {
        var scene = TaleWorlds.MountAndBlade.Mission.Current.Scene;
        var goalPosition = new WorldPosition(scene, UIntPtr.Zero, goal, false);
        var toGoal = Path(rear.GetWorldPosition(), goalPosition);
        var toFront = Path(rear.GetWorldPosition(), front.GetWorldPosition());
        var frontToGoal = Path(front.GetWorldPosition(), goalPosition);
        var back = Path(goalPosition, rear.GetWorldPosition());

        paths = $"toGoal={Text(toGoal)} toFront={Text(toFront)} frontToGoal={Text(frontToGoal)} back={Text(back)}";
        return _flankPartyRule.GoesAroundTheFight(toGoal, toFront, frontToGoal, back < float.MaxValue);
    }

    private void Send(Formation formation, List<Agent> idle, Agent rear, Vec3 goal, CastleGate? gate, Vec3? waypoint, float now,
        string paths)
    {
        var scene = TaleWorlds.MountAndBlade.Mission.Current.Scene;
        var size = _flankPartyRule.PartySize(idle.Count);

        foreach (var agent in idle.OrderBy(agent => agent.Position.DistanceSquared(rear.Position)).Take(size))
        {
            var target = new WorldPosition(scene, UIntPtr.Zero, waypoint ?? goal, false);
            agent.SetScriptedPosition(ref target, addHumanLikeDelay: false);
            _party.Add(agent);
        }

        _gate = gate;
        _goal = goal;
        _waypoint = waypoint;
        _sentAt = now;
        _stalledSince = -1f;
        _logger.Info($"[siege-ai] flank party sent: {formation.FormationIndex}[n={formation.CountOfUnits}] " +
                     $"side={formation.AI.Side} men={_party.Count} idle={idle.Count} goal={(gate == null ? "behind_enemy" : "gate")} " +
                     $"at=({goal.x:F1},{goal.y:F1},{goal.z:F1}) " +
                     (waypoint is { } via ? $"via=({via.x:F1},{via.y:F1},{via.z:F1}) " : "") +
                     $"rear=({rear.Position.x:F1},{rear.Position.y:F1},{rear.Position.z:F1}) {paths}");
    }

    // The gate to open, on its castle side, then the rear of the enemy formation at the fight.
    private static IEnumerable<(Vec3 Goal, CastleGate? Gate)> Goals(Formation formation, Agent front)
    {
        if (formation.Team?.TeamAI is TeamAISiegeComponent { InnerGate: { } innerGate, OuterGate: { } outerGate })
        {
            var gate = IsShut(innerGate) ? innerGate : IsShut(outerGate) ? outerGate : null;

            if (gate != null)
            {
                var toOuter = (outerGate.GameEntity.GlobalPosition - innerGate.GameEntity.GlobalPosition).AsVec2.Normalized().ToVec3();

                foreach (var offset in GateSideOffsets)
                {
                    yield return (gate.GameEntity.GlobalPosition - toOuter * offset, gate);
                }
            }
        }

        var enemy = TaleWorlds.MountAndBlade.Mission.Current.GetClosestEnemyAgent(formation.Team, front.Position, FightingMetres);

        if (enemy?.Formation != null)
        {
            yield return (FarthestUnit(enemy.Formation, front.Position).Position, null);
        }
    }

    private static bool IsFree(Agent agent)
    {
        return !agent.IsUsingGameObject && !agent.AIMoveToGameObjectIsEnabled() && !agent.IsDetachedFromFormation;
    }

    private static bool IsShut(CastleGate gate)
    {
        return !gate.IsGateOpen && !gate.IsDestroyed;
    }

    // The fighting man with the most fighting men around him: the heart of the fight.
    private static Agent Medoid(List<Agent> men)
    {
        return men.OrderBy(man => men.Sum(other => other.Position.DistanceSquared(man.Position))).First();
    }

    private static Agent FarthestUnit(Formation formation, Vec3 point)
    {
        Agent? farthest = null;
        var farthestDistance = -1f;

        formation.ApplyActionOnEachUnit(agent =>
        {
            var distance = agent.Position.DistanceSquared(point);

            if (distance > farthestDistance)
            {
                farthest = agent;
                farthestDistance = distance;
            }
        });

        return farthest!;
    }

    private static float Path(WorldPosition from, WorldPosition to)
    {
        return TaleWorlds.MountAndBlade.Mission.Current.Scene.GetPathDistanceBetweenPositions(ref from, ref to, 0.1f, out var distance)
            ? distance
            : float.MaxValue;
    }

    private static string Text(float path)
    {
        return path == float.MaxValue ? "none" : path.ToString("F0");
    }
}

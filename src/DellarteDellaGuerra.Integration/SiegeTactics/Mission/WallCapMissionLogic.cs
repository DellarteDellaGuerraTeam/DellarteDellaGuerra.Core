using System.Collections.Generic;
using System.Linq;
using DellarteDellaGuerra.Domain.Common.Logging.Port;
using DellarteDellaGuerra.Domain.SiegeTactics;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.Integration.SiegeTactics.Mission;

/// <summary>
/// Keeps each ladder lane's wall to the caps of the experiment (see WallCapRule). A lane's wall is
/// the walk within WallRadius of its defence point (vanilla's DefenderOrigin) and within WallDrop
/// of its height. Attackers ask MayClimb before going up a ladder. Melee defenders of the lane
/// beyond the cap wait at the lane's vanilla wait position; one is let go for each man the wall is
/// short of the cap, and a waiting man is let go at once when an attacker comes near him.
/// </summary>
public class WallCapMissionLogic : MissionLogic
{
    private const float TickSeconds = 0.5f;
    private const float LogSeconds = 10f;
    private const float WallRadius = 15f;
    private const float WallDrop = 2.5f;
    private const float ThreatRadius = 6f;
    private const float ClimbSeconds = 20f;

    private readonly WallCapSettings _wallCapSettings;
    private readonly WallCapRule _wallCapRule;
    private readonly ILogger _logger;
    private readonly Dictionary<FormationAI.BehaviorSide, int> _attackersOnWall = new();
    private readonly Dictionary<FormationAI.BehaviorSide, HashSet<Agent>> _heldBack = new();
    private readonly Dictionary<Agent, float> _letGoAt = new();
    private float _nextTick;
    private float _nextLog;

    public WallCapMissionLogic(WallCapSettings wallCapSettings, WallCapRule wallCapRule, ILoggerFactory loggerFactory)
    {
        _wallCapSettings = wallCapSettings;
        _wallCapRule = wallCapRule;
        _logger = loggerFactory.CreateLogger<WallCapMissionLogic>();
    }

    public bool MayClimb(FormationAI.BehaviorSide side)
    {
        _attackersOnWall.TryGetValue(side, out var onWall);
        return _wallCapRule.MayClimb(onWall, _wallCapSettings.AttackerCap);
    }

    public void SetCaps(int attackerCap, int defenderCap)
    {
        _wallCapSettings.AttackerCap = attackerCap;
        _wallCapSettings.DefenderCap = defenderCap;
        _logger.Info($"[siege-cap] caps set: attackers={attackerCap} defenders={defenderCap}");
    }

    public override void OnMissionTick(float dt)
    {
        var now = Mission.CurrentTime;

        if (now < _nextTick || !Mission.IsDeploymentFinished || TeamAISiegeComponent.SiegeLanes == null)
        {
            return;
        }

        // Off, the default: nothing to count once no one is held back.
        if (_wallCapSettings.AttackerCap <= 0 && _wallCapSettings.DefenderCap <= 0 && _heldBack.Values.All(held => held.Count == 0))
        {
            _attackersOnWall.Clear();
            return;
        }

        _nextTick = now + TickSeconds;
        var shouldLog = now >= _nextLog;

        if (shouldLog)
        {
            _nextLog = now + LogSeconds;
        }

        foreach (var lane in TeamAISiegeComponent.SiegeLanes.Where(lane => !lane.HasGate && !lane.IsBreach))
        {
            CapLane(lane, now, shouldLog);
        }
    }

    protected override void OnEndMission()
    {
        foreach (var agent in _heldBack.Values.SelectMany(held => held).Where(agent => agent.IsActive()))
        {
            agent.DisableScriptedMovement();
        }

        _heldBack.Clear();
        _letGoAt.Clear();
    }

    private void CapLane(SiegeLane lane, float now, bool shouldLog)
    {
        var wall = lane.DefenderOrigin.GetGroundVec3();
        var onWall = Mission.Agents.Where(agent => agent.IsHuman && agent.IsActive() && IsOnWall(agent.Position, wall)).ToList();
        _attackersOnWall[lane.LaneSide] = onWall.Count(agent => agent.Team?.Side == BattleSideEnum.Attacker);

        if (!_heldBack.TryGetValue(lane.LaneSide, out var held))
        {
            held = new HashSet<Agent>();
            _heldBack[lane.LaneSide] = held;
        }

        held.RemoveWhere(agent => !agent.IsActive());
        var reserve = ReserveSpot(lane, wall);
        var defenders = DefendersOf(lane);

        if (reserve == null)
        {
            LetGo(held, held.ToList(), now);
        }
        else
        {
            KeepTheCap(held, defenders, reserve.Value, wall, IsUnderAttack(lane), now);
        }

        if (shouldLog)
        {
            _logger.Info($"[siege-cap t={now:F1}] side={lane.LaneSide} caps={_wallCapSettings.AttackerCap}/{_wallCapSettings.DefenderCap} " +
                         $"attackersOnWall={_attackersOnWall[lane.LaneSide]} defendersOnWall={onWall.Count(agent => agent.Team?.Side == BattleSideEnum.Defender)} " +
                         $"laneDefenders={defenders.Count} heldBack={held.Count} onWallOrClimbing={OnTheWallOrClimbing(defenders, held, wall, now)} wallZ={wall.z:F1} reserve={(reserve == null ? "none" : $"{reserve.Value.GetGroundVec3().z:F1}")}");
        }
    }

    private void KeepTheCap(HashSet<Agent> held, List<Agent> defenders, WorldPosition reserve, Vec3 wall, bool isUnderAttack, float now)
    {
        LetGo(held, held.Where(agent => Mission.HasAnyAgentsOfSideInRange(agent.Position, ThreatRadius, BattleSideEnum.Attacker)).ToList(), now);
        var onWallOrClimbing = OnTheWallOrClimbing(defenders, held, wall, now);
        var toLetGo = _wallCapRule.DefendersToLetGo(onWallOrClimbing, held.Count, _wallCapSettings.DefenderCap, isUnderAttack);

        if (toLetGo > 0)
        {
            LetGo(held, held.OrderBy(agent => agent.Position.DistanceSquared(wall)).Take(toLetGo).ToList(), now);
            return;
        }

        var free = defenders.Where(agent => !held.Contains(agent)).ToList();
        var toHold = _wallCapRule.DefendersToHoldBack(free.Count, onWallOrClimbing, _wallCapSettings.DefenderCap, isUnderAttack);
        var newlyHeld = free
            .Where(agent => !IsOnWall(agent.Position, wall) && !IsClimbing(agent, now) && !agent.IsUsingGameObject &&
                            !agent.IsDetachedFromFormation &&
                            !Mission.HasAnyAgentsOfSideInRange(agent.Position, ThreatRadius, BattleSideEnum.Attacker))
            .OrderByDescending(agent => agent.Position.DistanceSquared(wall))
            .Take(toHold)
            .ToList();

        foreach (var agent in newlyHeld)
        {
            var spot = reserve;
            agent.SetScriptedPosition(ref spot, false);
            held.Add(agent);
        }
    }

    // Vanilla's SiegeLane.IsUnderAttack waits for 30 attackers in the lane's region: the reserves of
    // every right lane stayed below for a minute while their wall was short (run 80).
    private bool IsUnderAttack(SiegeLane lane)
    {
        return _attackersOnWall[lane.LaneSide] > 0 ||
               lane.PrimarySiegeWeapons.OfType<SiegeLadder>().Any(ladder => ladder.State == SiegeLadder.LadderState.OnWall);
    }

    // The lane's free men on the wall, and those let go who are still on their way up.
    private int OnTheWallOrClimbing(List<Agent> defenders, HashSet<Agent> held, Vec3 wall, float now)
    {
        return defenders.Count(agent => !held.Contains(agent) && (IsOnWall(agent.Position, wall) || IsClimbing(agent, now)));
    }

    private bool IsClimbing(Agent agent, float now)
    {
        return _letGoAt.TryGetValue(agent, out var letGoAt) && now - letGoAt < ClimbSeconds;
    }

    private void LetGo(HashSet<Agent> held, List<Agent> agents, float now)
    {
        foreach (var agent in agents)
        {
            agent.DisableScriptedMovement();
            held.Remove(agent);
            _letGoAt[agent] = now;
        }
    }

    // The melee formations vanilla set to defend this lane's wall; archers keep their wall places.
    private List<Agent> DefendersOf(SiegeLane lane)
    {
        var defenders = new List<Agent>();

        foreach (var formation in Mission.DefenderTeam?.FormationsIncludingEmpty.Where(formation =>
                     formation.CountOfUnits > 0 && formation.AI.Side == lane.LaneSide &&
                     formation.AI.ActiveBehavior is BehaviorDefendCastleKeyPosition) ?? Enumerable.Empty<Formation>())
        {
            formation.ApplyActionOnEachUnit(agent => defenders.Add(agent));
        }

        return defenders;
    }

    // The lane's vanilla wait position, when it lies off the wall; no reserve otherwise.
    private static WorldPosition? ReserveSpot(SiegeLane lane, Vec3 wall)
    {
        var keyPosition = lane.DefensePoints.FirstOrDefault();
        var spot = keyPosition?.WaitPosition?.Position ?? keyPosition?.DefenseWaitFrame.Origin;

        if (spot == null || !spot.Value.IsValid || IsOnWall(spot.Value.GetGroundVec3(), wall))
        {
            return null;
        }

        return spot;
    }

    private static bool IsOnWall(Vec3 position, Vec3 wall)
    {
        return position.AsVec2.DistanceSquared(wall.AsVec2) <= WallRadius * WallRadius && MathF.Abs(position.z - wall.z) <= WallDrop;
    }
}

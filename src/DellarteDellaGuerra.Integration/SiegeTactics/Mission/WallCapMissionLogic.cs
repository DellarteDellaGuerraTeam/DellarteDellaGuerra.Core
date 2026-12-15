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
/// Keeps each ladder lane's wall to its caps (see WallCapRule), with the numbers of WallCapSettings.
/// A lane's wall is the walk within WallRadius of its defence point (vanilla's DefenderOrigin) and
/// within WallHeightBand of its height. Attackers count while fighting within LadderTopRadius of one
/// of the lane's ladder tops, and ask how many more may start up the lane's ladders. Melee defenders of the lane beyond
/// the cap wait at the lane's vanilla wait position: every defender on the wall and every man of the
/// lane on his way up counts, one is let go for each place free, and a waiting man is let go at once
/// when an attacker comes near him.
/// </summary>
public class WallCapMissionLogic : MissionLogic
{
    private const float TickSeconds = 0.5f;
    private const float LogSeconds = 10f;
    private const float ThreatRadius = 6f;

    private readonly WallCapSettings _wallCapSettings;
    private readonly LaneWallCaps _laneWallCaps;
    private readonly LaneLadderTops _laneLadderTops;
    private readonly WallCapRule _wallCapRule;
    private readonly ILogger _logger;
    private readonly Dictionary<FormationAI.BehaviorSide, int> _attackersOnWall = new();
    private readonly Dictionary<FormationAI.BehaviorSide, HashSet<Agent>> _heldBack = new();
    private readonly Dictionary<FormationAI.BehaviorSide, int> _attackersOnTheirWay = new();
    private float _nextTick;
    private float _nextLog;

    public WallCapMissionLogic(WallCapSettings wallCapSettings, LaneWallCaps laneWallCaps, LaneLadderTops laneLadderTops, WallCapRule wallCapRule,
        ILoggerFactory loggerFactory)
    {
        _wallCapSettings = wallCapSettings;
        _laneWallCaps = laneWallCaps;
        _laneLadderTops = laneLadderTops;
        _wallCapRule = wallCapRule;
        _logger = loggerFactory.CreateLogger<WallCapMissionLogic>();
    }

    /// <summary>
    /// How many more attackers may be sent up the lane's ladders, given the men already sent to them
    /// or on their rungs.
    /// </summary>
    public int AttackersWhoMayStartClimbing(FormationAI.BehaviorSide side, int onTheirWay)
    {
        _attackersOnWall.TryGetValue(side, out var onWall);
        _attackersOnTheirWay[side] = onTheirWay;

        return _wallCapRule.RoomOnTheWall(onWall, onTheirWay, _laneWallCaps.AttackerCapOf(side));
    }

    public void SetCaps(int attackerCap, int defenderCap, float squareMetresPerMan)
    {
        _wallCapSettings.AttackerCap = attackerCap;
        _wallCapSettings.DefenderCap = defenderCap;
        _wallCapSettings.SquareMetresPerMan = squareMetresPerMan;
        _laneWallCaps.Forget();
        _logger.Info($"[siege-cap] caps set: attackers={attackerCap} defenders={defenderCap} perMan={squareMetresPerMan:F1}m2");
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

        var ladderLanes = TeamAISiegeComponent.SiegeLanes.Where(lane => !lane.HasGate && !lane.IsBreach).ToList();
        var tops = ladderLanes.SelectMany(lane => _laneLadderTops.Of(lane).Select(top => (lane.LaneSide, Top: top))).ToList();

        foreach (var lane in ladderLanes)
        {
            CapLane(lane, tops, now, shouldLog);
        }
    }

    protected override void OnEndMission()
    {
        foreach (var agent in _heldBack.Values.SelectMany(held => held).Where(agent => agent.IsActive()))
        {
            agent.DisableScriptedMovement();
        }

        _heldBack.Clear();
    }

    private void CapLane(SiegeLane lane, List<(FormationAI.BehaviorSide Side, Vec3 Top)> tops, float now, bool shouldLog)
    {
        var wall = lane.DefenderOrigin.GetGroundVec3();
        var caps = _laneWallCaps.Of(lane, wall, _wallCapSettings.WallRadius, _wallCapSettings.WallHeightBand);
        var onWall = Mission.Agents.Where(agent => agent.IsHuman && agent.IsActive() && IsOnWall(agent.Position, wall)).ToList();
        // Only attackers fighting at the ladders take a place: men on a quiet stretch held a Framlingham
        // lane full for 150 s (run 92), and men fighting at its tower door, 10 m along the wall, kept
        // its clear ladders idle (run 95). A wall with no defenders left counts none.
        var attackersOnWall = Mission.Agents
            .Where(agent => agent.IsHuman && agent.IsActive() && agent.Team?.Side == BattleSideEnum.Attacker && IsAtALadderTopOf(lane.LaneSide, agent.Position, tops))
            .ToList();
        _attackersOnWall[lane.LaneSide] = attackersOnWall.Count(IsFighting);

        if (!_heldBack.TryGetValue(lane.LaneSide, out var held))
        {
            held = new HashSet<Agent>();
            _heldBack[lane.LaneSide] = held;
        }

        held.RemoveWhere(agent => !agent.IsActive());
        var reserve = ReserveSpot(lane, wall);
        var defenders = DefendersOf(lane);
        var defendersOnWall = onWall.Where(agent => agent.Team?.Side == BattleSideEnum.Defender).ToList();

        if (reserve == null || !_wallCapRule.HoldsDefenders(caps.Defenders, IsOuterGateOpen()))
        {
            LetGo(held, held.ToList());
        }
        else
        {
            KeepTheCap(held, defenders, defendersOnWall, reserve.Value, wall, caps.Defenders);
        }

        if (shouldLog)
        {
            _attackersOnTheirWay.TryGetValue(lane.LaneSide, out var attackersOnTheirWay);
            _logger.Info($"[siege-cap t={now:F1}] side={lane.LaneSide} caps={caps.Attackers}/{caps.Defenders} " +
                         $"attackersOnWall={_attackersOnWall[lane.LaneSide]} attackersIdle={attackersOnWall.Count - _attackersOnWall[lane.LaneSide]} attackersOnTheirWay={attackersOnTheirWay} defendersOnWall={defendersOnWall.Count} " +
                         $"defendersOnTheirWay={OnTheirWay(defenders, held, wall).Count} laneDefenders={defenders.Count} heldBack={held.Count} wallZ={wall.z:F1} " +
                         $"reserve={(reserve == null ? "none" : $"{reserve.Value.GetGroundVec3().z:F1}")}");
        }
    }

    private void KeepTheCap(HashSet<Agent> held, List<Agent> defenders, List<Agent> defendersOnWall, WorldPosition reserve, Vec3 wall, int defenderCap)
    {
        LetGo(held, held.Where(IsThreatened).ToList());
        var onTheWall = defendersOnWall.Count(agent => !held.Contains(agent));
        var onTheirWay = OnTheirWay(defenders, held, wall);
        var room = _wallCapRule.RoomOnTheWall(onTheWall, onTheirWay.Count, defenderCap);

        if (room > 0)
        {
            LetGo(held, held.OrderBy(agent => agent.Position.DistanceSquared(wall)).Take(room).ToList());
            return;
        }

        var toHold = _wallCapRule.DefendersToHoldBack(onTheWall, onTheirWay.Count, defenderCap);
        var newlyHeld = onTheirWay
            .Where(agent => !agent.IsUsingGameObject && !agent.IsDetachedFromFormation)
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

    // The lane's men neither held back nor on the wall yet: all walk up to it, and count against the
    // cap until they arrive. Counted for 20 s after being let go, a slow climber dropped out of the
    // count and another went up. A man fighting an attacker below is not on his way.
    private List<Agent> OnTheirWay(List<Agent> defenders, HashSet<Agent> held, Vec3 wall)
    {
        return defenders.Where(agent => !held.Contains(agent) && !IsOnWall(agent.Position, wall) && !IsThreatened(agent)).ToList();
    }

    private bool IsOuterGateOpen()
    {
        var outerGate = (Mission.DefenderTeam?.TeamAI as TeamAISiegeComponent)?.OuterGate;

        return outerGate != null && (outerGate.IsGateOpen || outerGate.IsDestroyed);
    }

    private bool IsFighting(Agent attacker)
    {
        return Mission.HasAnyAgentsOfSideInRange(attacker.Position, _wallCapSettings.FightRadius, BattleSideEnum.Defender);
    }

    private bool IsThreatened(Agent agent)
    {
        return Mission.HasAnyAgentsOfSideInRange(agent.Position, ThreatRadius, BattleSideEnum.Attacker);
    }

    private void LetGo(HashSet<Agent> held, List<Agent> agents)
    {
        foreach (var agent in agents)
        {
            agent.DisableScriptedMovement();
            held.Remove(agent);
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
    private WorldPosition? ReserveSpot(SiegeLane lane, Vec3 wall)
    {
        var keyPosition = lane.DefensePoints.FirstOrDefault();
        var spot = keyPosition?.WaitPosition?.Position ?? keyPosition?.DefenseWaitFrame.Origin;

        if (spot == null || !spot.Value.IsValid || IsOnWall(spot.Value.GetGroundVec3(), wall))
        {
            return null;
        }

        return spot;
    }

    private bool IsOnWall(Vec3 position, Vec3 wall)
    {
        return IsNear(position, wall, _wallCapSettings.WallRadius);
    }

    // Near a ladder top of this lane, and nearer it than any other lane's: Caister's R213 and L312
    // tops lie 7.7 m apart, and men between them counted against both lanes (run 97).
    private bool IsAtALadderTopOf(FormationAI.BehaviorSide side, Vec3 position, List<(FormationAI.BehaviorSide Side, Vec3 Top)> tops)
    {
        if (tops.Count == 0)
        {
            return false;
        }

        var nearest = tops.OrderBy(top => top.Top.AsVec2.DistanceSquared(position.AsVec2)).First();

        return nearest.Side == side && IsNear(position, nearest.Top, _wallCapSettings.LadderTopRadius);
    }

    private bool IsNear(Vec3 position, Vec3 spot, float radius)
    {
        return position.AsVec2.DistanceSquared(spot.AsVec2) <= radius * radius && MathF.Abs(position.z - spot.z) <= _wallCapSettings.WallHeightBand;
    }
}

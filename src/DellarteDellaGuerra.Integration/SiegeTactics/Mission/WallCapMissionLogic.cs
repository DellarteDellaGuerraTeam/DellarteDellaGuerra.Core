using System;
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
/// of the lane's ladder tops, and ask how many more may start up the lane's ladders.
///
/// The lane's infantry on the wall are a formation of their own (WallFormations), filled to the cap
/// from the men vanilla has defending the lane, the nearest first. Every other man of those formations
/// waits behind the barricades by the lane's vanilla wait position (DefenderReserve), and is let go at
/// once when an attacker comes near him. The cap is a ceiling: any other defender on the wall counts
/// against it, and those above it who are not in the fight are taken off. Once vanilla gives the wall
/// up, no one more is sent to it.
///
/// Only infantry fill a cap and are held to it: men on foot with no bow, crossbow or gun, and not
/// crewing a cannon (CountsAgainstTheCap). Archers and cannoneers of either side take the wall as
/// usual; counted, the defenders' archers at their wall places used up the cap their infantry
/// should have had.
/// </summary>
public class WallCapMissionLogic : MissionLogic
{
    private const float TickSeconds = 0.5f;
    private const float LogSeconds = 10f;
    private const float ThreatRadius = 6f;
    // A defender this close to an attacker on his level is in the fight and stays on the wall.
    private const float EngagedRadius = 2f;

    private readonly WallCapSettings _wallCapSettings;
    private readonly LaneWallCaps _laneWallCaps;
    private readonly WallCrowdReport _wallCrowdReport = new();
    private readonly LaneLadderTops _laneLadderTops;
    private readonly WallCapRule _wallCapRule;
    private readonly ILogger _logger;
    private readonly WallFormations _wallFormations = new();
    private readonly DefenderReserve _defenderReserve = new();
    private readonly MBList<Agent> _nearbyAgents = new();
    // Men taken off a wall above its cap, whatever their formation: held until there is room or an
    // attacker comes near, or the next tick would let them walk straight back up.
    private readonly HashSet<Agent> _takenOffTheWall = new();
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

    /// <summary>Whether the man fills a wall cap and is held to it: infantry only, cannon crews left out.</summary>
    public bool CountsAgainstTheCap(Agent agent)
    {
        return !agent.HasMount && !agent.IsRangedCached && agent.Detachment is not RangedSiegeWeapon;
    }

    /// <summary>Whether the formation is a lane's wall formation (WallFormations).</summary>
    public bool IsWallFormation(Formation formation)
    {
        return _wallFormations.IsWallFormation(formation);
    }

    public void SetCaps(int attackerCap, int defenderCap, float squareMetresPerMan)
    {
        _wallCapSettings.AttackerCap = attackerCap;
        _wallCapSettings.DefenderCap = defenderCap;
        _wallCapSettings.SquareMetresPerMan = squareMetresPerMan;
        _wallCapSettings.DefenderSquareMetresPerMan = squareMetresPerMan;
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
        _wallFormations.Clear();
        _defenderReserve.LeaveAll();
        _takenOffTheWall.Clear();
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
            .Where(agent => agent.IsHuman && agent.IsActive() && agent.Team?.Side == BattleSideEnum.Attacker &&
                            CountsAgainstTheCap(agent) && IsAtALadderTopOf(lane.LaneSide, agent.Position, tops))
            .ToList();
        _attackersOnWall[lane.LaneSide] = attackersOnWall.Count(IsFighting);

        if (!_heldBack.TryGetValue(lane.LaneSide, out var held))
        {
            held = new HashSet<Agent>();
            _heldBack[lane.LaneSide] = held;
        }

        var reserve = ReserveSpot(lane, wall);
        var defendersOnWall = onWall.Where(agent => agent.Team?.Side == BattleSideEnum.Defender && CountsAgainstTheCap(agent)).ToList();
        var defenders = DefendingMenOf(lane);
        var defending = new HashSet<Agent>(defenders);
        // The wall formation fills from the AI's men defending the wall or, when the player commands
        // the defenders, from his own infantry.
        var source = defenders.Count > 0 ? defenders : PlayerInfantry();

        // Men who fell, or whose formation vanilla no longer has defending this wall, are let go at once:
        // let go a few a tick by the cap, 58 stood at Coventry's left reserve after their lane was given
        // up (run 11); kept while their formation was still the lane's, 91 stood there to the end (run 18).
        LetGo(held, held.Where(agent => !agent.IsActive() || !defending.Contains(agent) && !_takenOffTheWall.Contains(agent)).ToList());

        var wallFormation = _wallFormations.Of(lane.LaneSide);

        if (reserve == null || !_wallCapRule.HoldsDefenders(caps.Defenders))
        {
            LetGo(held, held.ToList());
        }
        else
        {
            if (source.Count > 0 && Mission.DefenderTeam != null)
            {
                wallFormation = _wallFormations.Raise(lane, Mission.DefenderTeam, wall, reserve.Value.AsVec2, _wallCapSettings.WallHeightBand);
            }

            KeepTheCap(lane, held, defenders, source, defendersOnWall, reserve.Value, wall, _wallFormations.MenOf(lane.LaneSide, caps.Defenders),
                wallFormation);
        }

        if (shouldLog)
        {
            _attackersOnTheirWay.TryGetValue(lane.LaneSide, out var attackersOnTheirWay);
            _logger.Info($"[siege-cap t={now:F1}] side={lane.LaneSide} caps={caps.Attackers}/{caps.Defenders} " +
                         $"attackersOnWall={_attackersOnWall[lane.LaneSide]} attackersIdle={attackersOnWall.Count - _attackersOnWall[lane.LaneSide]} attackersOnTheirWay={attackersOnTheirWay} defendersOnWall={defendersOnWall.Count} " +
                         $"laneDefenders={defenders.Count} heldBack={held.Count} wallZ={wall.z:F1} " +
                         $"reserve={(reserve == null ? "none" : $"{reserve.Value.GetGroundVec3().z:F1}")} " +
                         $"places={_wallFormations.PlacesOf(lane.LaneSide, caps.Defenders)} wallFormation={_wallFormations.Describe(lane.LaneSide, position => IsOnWall(position, wall))} " +
                         $"waiting={_defenderReserve.Describe(lane.LaneSide)} " +
                         _wallCrowdReport.Describe(onWall, tops.Where(top => top.Side == lane.LaneSide).Select(top => top.Top), wallFormation));
        }
    }

    private void KeepTheCap(SiegeLane lane, HashSet<Agent> held, List<Agent> defenders, List<Agent> source, List<Agent> defendersOnWall,
        WorldPosition reserve, Vec3 wall, int defenderCap, Formation? wallFormation)
    {
        // A man taken off a crowded wall walks down past attackers: only a fight within reach lets him go.
        LetGo(held, held.Where(agent => _takenOffTheWall.Contains(agent) ? HasEnemyWithin(agent, EngagedRadius) : IsThreatened(agent)).ToList());

        if (wallFormation != null)
        {
            _wallFormations.Trim(lane, Mission.DefenderTeam, wall, defenderCap, CountsAgainstTheCap);
            FillTheWallFormation(held, source, defendersOnWall, wallFormation, wall, defenderCap);
        }

        // The lane's other men wait behind the barricades; with no wall formation they are left to the game.
        var newlyHeld = wallFormation == null
            ? new List<Agent>()
            : defenders.Where(agent => agent.IsActive() && agent.Formation != wallFormation && !held.Contains(agent) && !agent.IsUsingGameObject &&
                                       !agent.IsDetachedFromFormation && !IsThreatened(agent)).ToList();

        // Above the cap on the wall itself, the men not in the fight go down too, the calm ones first,
        // then the furthest out. Taking off only calm men let 43-45 defenders stand on Coventry's left
        // wall, capped at 22, once the attackers were on it: every man had one within 6 m (run 14). Men
        // the player commands go where he orders them.
        var onTheWall = defendersOnWall.Count(agent => !held.Contains(agent));
        var toTakeOff = _wallCapRule.DefendersToTakeOffTheWall(onTheWall, defenderCap);
        var takenOff = defendersOnWall
            .Where(agent => agent.Formation is { IsAIControlled: true } && agent.Formation != wallFormation && !held.Contains(agent) &&
                            !newlyHeld.Contains(agent) && !agent.IsUsingGameObject &&
                            !agent.IsDetachedFromFormation && !HasEnemyWithin(agent, EngagedRadius))
            .OrderBy(agent => IsThreatened(agent))
            .ThenByDescending(agent => agent.Position.DistanceSquared(wall))
            .Take(toTakeOff)
            .ToList();
        _takenOffTheWall.UnionWith(takenOff);
        newlyHeld.AddRange(takenOff);

        var otherReserves = OtherReserves(lane);

        foreach (var agent in newlyHeld)
        {
            _defenderReserve.Stand(lane, agent, reserve, wall, otherReserves, defenders.Count);
            held.Add(agent);
        }
    }

    // Fills the wall formation to the cap, less the other defenders on the wall, from the men waiting
    // behind the barricades and the source (see CapLane), the nearest first. Once vanilla gives the wall
    // up (no formation defends it) no one more is sent.
    private void FillTheWallFormation(HashSet<Agent> held, List<Agent> source, List<Agent> defendersOnWall, Formation wallFormation, Vec3 wall,
        int defenderCap)
    {
        if (source.Count == 0)
        {
            return;
        }

        var othersOnWall = defendersOnWall.Count(agent => agent.Formation != wallFormation && !held.Contains(agent));
        var room = _wallCapRule.RoomOnTheWall(othersOnWall, wallFormation.CountOfUnits, defenderCap);
        var joining = held.Concat(source)
            .Distinct()
            .Where(agent => agent.IsActive() && agent.Formation != wallFormation && !agent.IsUsingGameObject && !agent.IsDetachedFromFormation)
            .OrderBy(agent => agent.Position.DistanceSquared(wall))
            .Take(room)
            .ToList();
        LetGo(held, joining.Where(held.Contains).ToList());

        foreach (var agent in joining)
        {
            agent.Formation = wallFormation;
        }
    }

    // The other ladder lanes' reserves: a barricade nearer one of them shelters that lane's men.
    private List<Vec2> OtherReserves(SiegeLane lane)
    {
        return TeamAISiegeComponent.SiegeLanes
            .Where(other => other != lane && !other.HasGate && !other.IsBreach)
            .Select(other => ReserveSpot(other, other.DefenderOrigin.GetGroundVec3()))
            .Where(spot => spot != null)
            .Select(spot => spot!.Value.AsVec2)
            .ToList();
    }

    private bool IsFighting(Agent attacker)
    {
        return Mission.HasAnyAgentsOfSideInRange(attacker.Position, _wallCapSettings.FightRadius, BattleSideEnum.Defender);
    }

    // An attacker near him on his own level: counted from the ground, the attackers at the ladder feet
    // 12 m below sent Coventry's wall guards back down to the court (run 8).
    private bool IsThreatened(Agent agent)
    {
        return HasEnemyWithin(agent, ThreatRadius);
    }

    private bool HasEnemyWithin(Agent agent, float radius)
    {
        if (agent.Team == null)
        {
            return false;
        }

        return Mission.GetNearbyEnemyAgents(agent.Position.AsVec2, radius, agent.Team, _nearbyAgents)
            .Any(enemy => enemy.IsActive() && MathF.Abs(enemy.Position.z - agent.Position.z) <= _wallCapSettings.WallHeightBand);
    }

    private void LetGo(HashSet<Agent> held, List<Agent> agents)
    {
        foreach (var agent in agents)
        {
            _defenderReserve.Leave(agent);
            _takenOffTheWall.Remove(agent);

            if (agent.IsActive())
            {
                agent.DisableScriptedMovement();
            }

            held.Remove(agent);
        }
    }

    // The infantry of the formations the AI has defending this lane's wall: the men who fill its wall
    // formation and wait behind the barricades. Once vanilla gives the wall up, none is sent there; the
    // cap then only takes the men above it off the wall. Archers keep their wall places.
    private List<Agent> DefendingMenOf(SiegeLane lane)
    {
        return InfantryOf(formation => formation.IsAIControlled && formation.AI.Side == lane.LaneSide &&
                                       formation.AI.ActiveBehavior is BehaviorDefendCastleKeyPosition);
    }

    // The player's own infantry when he commands the defenders: the AI gives his formations no lane, so
    // they fill the wall formations of every lane, the nearest men first, but are never held back.
    private List<Agent> PlayerInfantry()
    {
        if (Mission.DefenderTeam is not { IsPlayerTeam: true })
        {
            return new List<Agent>();
        }

        return InfantryOf(formation => !formation.IsAIControlled).Where(agent => !agent.IsPlayerControlled).ToList();
    }

    private List<Agent> InfantryOf(Func<Formation, bool> isWanted)
    {
        var defenders = new List<Agent>();

        foreach (var formation in Mission.DefenderTeam?.FormationsIncludingEmpty.Where(formation =>
                     formation.CountOfUnits > 0 && !_wallFormations.IsWallFormation(formation) && isWanted(formation)) ?? Enumerable.Empty<Formation>())
        {
            formation.ApplyActionOnEachUnit(agent =>
            {
                if (CountsAgainstTheCap(agent))
                {
                    defenders.Add(agent);
                }
            });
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

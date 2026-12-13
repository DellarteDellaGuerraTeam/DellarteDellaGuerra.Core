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
/// Diagnostic for two things a playtest otherwise has to catch live. Which breach each attacking
/// formation goes in by: an attacker whose face turns inside is credited to the breached wall
/// nearest him, and the totals per formation are logged every ReportInterval. And where defenders
/// leave the walls: a defender whose height drops more than FallMetres within a sample is logged
/// with where he stood, where he landed, his face and his formation's behaviour.
/// </summary>
public class SiegeCrossingDiagnosticsMissionLogic : MissionLogic
{
    private const float SampleInterval = 1f;
    private const float ReportInterval = 10f;
    private const float FallMetres = 3f;
    private const float CrowdMetres = 1.5f;
    private const float WalkSlackMetres = 3f;

    private readonly LadderStormRule _ladderStormRule;
    private readonly ILogger _logger;
    private readonly Dictionary<Agent, bool> _wasInside = new();
    private readonly Dictionary<Agent, Vec3> _lastDefenderPosition = new();
    private readonly Dictionary<string, int> _crossings = new();
    private readonly Dictionary<Agent, Vec3> _secondLastDefenderPosition = new();
    private readonly Dictionary<Agent, string> _lastDefenderAction = new();
    private readonly Dictionary<Agent, string> _lastBlowOnDefender = new();
    private readonly Dictionary<Agent, int> _lastDefenderFace = new();
    private bool _hasLoggedCrenelGuards;

    private float _nextSampleTime;
    private float _nextReportTime;

    public SiegeCrossingDiagnosticsMissionLogic(LadderStormRule ladderStormRule, ILoggerFactory loggerFactory)
    {
        _ladderStormRule = ladderStormRule;
        _logger = loggerFactory.CreateLogger<SiegeCrossingDiagnosticsMissionLogic>();
    }

    public override void OnMissionTick(float dt)
    {
        var now = Mission.CurrentTime;

        if (now < _nextSampleTime || Mission.MissionTeamAIType != TaleWorlds.MountAndBlade.Mission.MissionTeamAITypeEnum.Siege ||
            !Mission.IsDeploymentFinished)
        {
            return;
        }

        _nextSampleTime = now + SampleInterval;
        LogCrenelGuardsOnce();

        var waysIn = WaysIn();

        foreach (var agent in Mission.Agents.Where(agent => agent.IsActive() && agent.IsHuman).ToList())
        {
            if (agent.Team?.Side == BattleSideEnum.Attacker)
            {
                CountCrossing(agent, waysIn);
            }
            else if (agent.Team?.Side == BattleSideEnum.Defender)
            {
                LogFall(agent, now);
            }
        }

        if (now >= _nextReportTime && _crossings.Count > 0)
        {
            _nextReportTime = now + ReportInterval;
            _logger.Debug($"[siege-crossing t={now:F1}] " + string.Join(" ", _crossings.OrderBy(c => c.Key).Select(c => $"{c.Key}={c.Value}")));
        }
    }

    // Every way an attacker can get in, so that each crossing names the one he took: a breach, a gate
    // (open or not: men walk through a destroyed one) or a ladder.
    private List<(string Name, Vec2 Position)> WaysIn()
    {
        return Mission.ActiveMissionObjects.OfType<WallSegment>().Where(wall => wall.IsBreachedWall)
            .Select(wall => ($"Breach{wall.DefenseSide}", wall.MiddleFrame.Origin.AsVec2))
            .Concat(Mission.ActiveMissionObjects.OfType<CastleGate>().Select(gate => ("Gate", gate.GameEntity.GlobalPosition.AsVec2)))
            .Concat(Mission.ActiveMissionObjects.OfType<SiegeLadder>()
                .Select(ladder => ($"Ladder{ladder.WeaponSide}", ladder.GameEntity.GlobalPosition.AsVec2)))
            .ToList();
    }

    private void CountCrossing(Agent agent, List<(string Name, Vec2 Position)> waysIn)
    {
        var isInside = _ladderStormRule.IsInside(agent.GetCurrentNavigationFaceId());
        var wasSeen = _wasInside.TryGetValue(agent, out var wasInside);
        _wasInside[agent] = isInside;

        if (!isInside || wasInside || !wasSeen)
        {
            return;
        }

        var way = waysIn.Count == 0
            ? "unknown"
            : waysIn.OrderBy(wayIn => wayIn.Position.Distance(agent.Position.AsVec2)).First().Name;
        var key = $"{agent.Formation?.FormationIndex.ToString() ?? "none"}>{way}";
        _crossings[key] = _crossings.TryGetValue(key, out var count) ? count + 1 : 1;
    }

    private void LogFall(Agent agent, float now)
    {
        var position = agent.Position;
        var hadPosition = _lastDefenderPosition.TryGetValue(agent, out var last);
        var hadSecondLast = _secondLastDefenderPosition.TryGetValue(agent, out var secondLast);
        var face = agent.GetCurrentNavigationFaceId();
        var hadFace = _lastDefenderFace.TryGetValue(agent, out var lastFace);
        _lastDefenderFace[agent] = face;
        _lastDefenderAction.TryGetValue(agent, out var lastAction);
        _secondLastDefenderPosition[agent] = last;
        _lastDefenderPosition[agent] = position;
        _lastDefenderAction[agent] = agent.GetCurrentAction(0).GetName() + "/" + agent.GetCurrentAction(1).GetName();

        if (!hadPosition || last.z - position.z <= FallMetres || hadFace && IsWalkDown(lastFace, face, last, position))
        {
            return;
        }

        _lastBlowOnDefender.TryGetValue(agent, out var lastBlow);
        _logger.Info($"[siege-fall-why t={now:F1}] defender {agent.Index} before=" +
                     (hadSecondLast ? $"({secondLast.x:F1},{secondLast.y:F1},{secondLast.z:F1})" : "-") +
                     $" actionBefore={lastAction ?? "-"} lastBlow={lastBlow ?? "-"}");

        _logger.Info($"[siege-fall t={now:F1}] defender {agent.Index} from ({last.x:F1},{last.y:F1},{last.z:F1}) to " +
                     $"({position.x:F1},{position.y:F1},{position.z:F1}) face={agent.GetCurrentNavigationFaceId()} " +
                     $"formation={agent.Formation?.FormationIndex.ToString() ?? "none"} " +
                     $"behavior={agent.Formation?.AI.ActiveBehavior?.GetType().Name ?? "-"} {Surroundings(last)}");
    }

    // Who stood around the spot he fell from: the nearest attacker (distance, height difference,
    // whether our ladder code scripts him) and the defenders crowding within CrowdMetres.
    private string Surroundings(Vec3 spot)
    {
        var nearest = Mission.Agents
            .Where(other => other.IsActive() && other.IsHuman && other.Team?.Side == BattleSideEnum.Attacker)
            .OrderBy(other => other.Position.DistanceSquared(spot))
            .FirstOrDefault();
        var crowd = Mission.Agents.Count(other => other.IsActive() && other.IsHuman && other.Team?.Side == BattleSideEnum.Defender &&
                                                  other.Position.Distance(spot) <= CrowdMetres);
        var attacker = nearest == null
            ? "nearestAttacker=-"
            : $"nearestAttacker d={nearest.Position.Distance(spot):F1} dz={nearest.Position.z - spot.z:F1} " +
              $"scripted={nearest.GetScriptedFlags() != Agent.AIScriptedFrameFlags.None}";

        return $"{attacker} defendersWithin{CrowdMetres:F1}m={crowd}";
    }

    // The last blow each defender took: when, from which side, and its blow flags (KnockBack,
    // KnockDown...). A fall right after a knock-back blow is a push, not a walk.
    public override void OnAgentHit(Agent affectedAgent, Agent affectorAgent, in MissionWeapon affectorWeapon, in Blow blow,
        in AttackCollisionData attackCollisionData)
    {
        if (affectedAgent?.Team?.Side != BattleSideEnum.Defender || !affectedAgent.IsHuman)
        {
            return;
        }

        _lastBlowOnDefender[affectedAgent] = $"t{Mission.CurrentTime:F1} by={affectorAgent?.Team?.Side.ToString() ?? "-"} " +
                                             $"flags={blow.BlowFlag} damage={blow.InflictedDamage}";
    }

    // Once per mission: whether the crenel guards exist at runtime and which body flags they carry.
    private void LogCrenelGuardsOnce()
    {
        if (_hasLoggedCrenelGuards)
        {
            return;
        }

        _hasLoggedCrenelGuards = true;
        var guards = Mission.Scene.FindEntitiesWithTag("dadg_crenel_guard").ToList();
        var first = guards.FirstOrDefault();
        _logger.Info($"[siege-crenel-guards] count={guards.Count}" +
                     (first == null ? "" : $" firstFlags={first.BodyFlag} firstBox={first.GlobalBoxMin}..{first.GlobalBoxMax}"));
        LogParapets();
    }

    // Where the parapet pieces really stand at runtime, to check them against the wall edge.
    private void LogParapets()
    {
        foreach (var piece in Mission.Scene.FindEntitiesWithTag("dadg_parapet"))
        {
            _logger.Info($"[siege-parapet] {piece.Name} globalBox={piece.GlobalBoxMin}..{piece.GlobalBoxMax} flags={piece.BodyFlag}");
        }
    }

    // A man running down stairs drops 3 m a second as well. He walked if the navmesh leads from
    // where he stood to where he is now about as far as he moved: Stokesay's wall stairs and
    // Coventry's courtyard stairs were logged as falls.
    private bool IsWalkDown(int fromFace, int toFace, Vec3 from, Vec3 to)
    {
        var moved = from.AsVec2.Distance(to.AsVec2);

        return Mission.Scene.GetPathDistanceBetweenAIFaces(fromFace, toFace, from.AsVec2, to.AsVec2, 0.3f, moved + WalkSlackMetres,
            out _, null, 0, 0);
    }
}

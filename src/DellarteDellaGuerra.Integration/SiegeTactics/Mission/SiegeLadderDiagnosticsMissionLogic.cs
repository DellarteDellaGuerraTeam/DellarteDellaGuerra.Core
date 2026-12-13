using System.Collections.Generic;
using System.Linq;
using DellarteDellaGuerra.Domain.Common.Logging.Port;
using DellarteDellaGuerra.Domain.SiegeTactics;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.Integration.SiegeTactics.Mission;

/// <summary>
/// Diagnostic for ladder flow in a siege assault. Every few seconds it logs, per ladder, what a
/// player watching would judge "fluid": attackers climbing without pause, nobody stuck or milling
/// at the foot, nobody held at the top by the merlons, no defender using the ladder to go down.
///
/// An agent is "on" a ladder when its navigation face carries the ladder's OnWallNavMeshId. It is
/// "near" the nearest ladder within NearDistance of its entity. It is stuck when it has not moved
/// StuckMove metres for StuckSeconds, and milling when it has stayed near the ladder MillSeconds
/// without ever stepping onto it. A stuck attacker is blocked when he is still outside the walls
/// and his movement target lies more than BlockedTargetMetres away: "stuck" also counts men
/// waiting in their place, archers standing to shoot and men fighting on the wall walk.
/// </summary>
public class SiegeLadderDiagnosticsMissionLogic : MissionLogic
{
    private const float SampleInterval = 1f;
    private const float ReportInterval = 5f;
    private const float NearDistance = 8f;
    private const float StuckMove = 0.5f;
    private const float StuckSeconds = 10f;
    private const float MillSeconds = 20f;
    private const float BlockedTargetMetres = 2f;

    private readonly ILogger _logger;
    private readonly LadderStormRule _ladderStormRule;
    private readonly Dictionary<Agent, AgentTrack> _tracks = new();
    private readonly Dictionary<SiegeLadder, int> _climbsSinceReport = new();

    private float _nextSampleTime;
    private float _nextReportTime;

    public SiegeLadderDiagnosticsMissionLogic(ILoggerFactory loggerFactory, LadderStormRule ladderStormRule)
    {
        _logger = loggerFactory.CreateLogger<SiegeLadderDiagnosticsMissionLogic>();
        _ladderStormRule = ladderStormRule;
    }

    public override void OnMissionTick(float dt)
    {
        base.OnMissionTick(dt);

        var now = Mission.CurrentTime;

        if (now < _nextSampleTime || Mission.MissionTeamAIType != TaleWorlds.MountAndBlade.Mission.MissionTeamAITypeEnum.Siege)
        {
            return;
        }

        _nextSampleTime = now + SampleInterval;

        var ladders = Mission.ActiveMissionObjects.OfType<SiegeLadder>().ToList();

        if (ladders.Count == 0)
        {
            return;
        }

        Sample(ladders, now);

        if (now >= _nextReportTime)
        {
            _nextReportTime = now + ReportInterval;
            _logger.Debug($"[siege-ladder t={now:F1}] " + string.Join(" ; ", ladders.Select(l => Report(l, now))));
            _climbsSinceReport.Clear();
        }
    }

    // Updates each agent near a ladder: where it was, when it last moved, since when it has been
    // near, whether it ever climbed, and counts a climb when an attacker steps onto a ladder face.
    private void Sample(List<SiegeLadder> ladders, float now)
    {
        // The dead stay put: tracked, they counted as stuck at Dartmouth (106 "stuck" with 25 alive).
        foreach (var gone in _tracks.Keys.Where(agent => !agent.IsActive()).ToList())
        {
            _tracks.Remove(gone);
        }

        foreach (var agent in Mission.Agents.Where(a => a.IsActive() && a.IsHuman))
        {
            var faceId = agent.GetCurrentNavigationFaceId();
            var ladder = LadderOf(agent, faceId, ladders);

            if (ladder == null)
            {
                _tracks.Remove(agent);
                continue;
            }

            var position = agent.Position;
            var onLadder = IsOn(faceId, ladder);

            if (!_tracks.TryGetValue(agent, out var track) || track.Ladder != ladder)
            {
                track = new AgentTrack(ladder, position, now);
            }

            if (track.LastPosition.Distance(position) > StuckMove)
            {
                track.LastPosition = position;
                track.LastMoveTime = now;
            }

            if (onLadder && !track.Climbed && agent.Team?.Side == BattleSideEnum.Attacker)
            {
                _climbsSinceReport[ladder] = _climbsSinceReport.TryGetValue(ladder, out var climbs) ? climbs + 1 : 1;
            }

            track.Climbed |= onLadder;
            _tracks[agent] = track;
        }
    }

    private string Report(SiegeLadder ladder, float now)
    {
        var tracked = _tracks.Where(t => t.Value.Ladder == ladder).ToList();
        var position = ladder.GameEntity.GlobalPosition;

        var attackersOn = tracked.Count(t => IsOn(t.Key.GetCurrentNavigationFaceId(), ladder) && t.Key.Team?.Side == BattleSideEnum.Attacker);
        var defendersOn = tracked.Count(t => IsOn(t.Key.GetCurrentNavigationFaceId(), ladder) && t.Key.Team?.Side == BattleSideEnum.Defender);
        var stuck = tracked.Count(t => now - t.Value.LastMoveTime >= StuckSeconds
                                       && t.Key.Team?.Side == BattleSideEnum.Attacker);
        var blocked = tracked.Count(t => now - t.Value.LastMoveTime >= StuckSeconds
                                         && t.Key.Team?.Side == BattleSideEnum.Attacker
                                         && !_ladderStormRule.IsInside(t.Key.GetCurrentNavigationFaceId())
                                         && IsHeadingElsewhere(t.Key));
        var milling = tracked.Count(t => !t.Value.Climbed && now - t.Value.NearSince >= MillSeconds
                                         && t.Key.Team?.Side == BattleSideEnum.Attacker);
        _climbsSinceReport.TryGetValue(ladder, out var climbs);

        return $"{ladder.WeaponSide}#{ladder.OnWallNavMeshId}({position.x:F0},{position.y:F0})[state={ladder.State} " +
               $"climbs={climbs} on={attackersOn} defOn={defendersOn} near={tracked.Count} stuck={stuck} blocked={blocked} milling={milling}]";
    }

    // An agent with no movement target reports (0,0): at Eilan's R303 that counted 20 men queued at
    // the foot as blocked, their distance measured to the map's origin.
    private static bool IsHeadingElsewhere(Agent agent)
    {
        var target = agent.GetTargetPosition();

        return target.LengthSquared > 1f && target.Distance(agent.Position.AsVec2) > BlockedTargetMetres;
    }

    // The ladder the agent stands on, else the nearest one in range. Ladders can stand closer
    // together than NearDistance (Brough's right pair: 6.8 m), so taking the first ladder in range
    // credited one ladder's climbers to its neighbour.
    private static SiegeLadder? LadderOf(Agent agent, int faceId, List<SiegeLadder> ladders)
    {
        var onLadder = ladders.FirstOrDefault(l => IsOn(faceId, l));

        if (onLadder != null)
        {
            return onLadder;
        }

        return ladders
            .Where(l => IsNear(agent, l))
            .OrderBy(l => agent.Position.AsVec2.Distance(l.GameEntity.GlobalPosition.AsVec2))
            .FirstOrDefault();
    }

    private static bool IsOn(int faceId, SiegeLadder ladder)
    {
        return ladder.OnWallNavMeshId > 0 && faceId == ladder.OnWallNavMeshId;
    }

    private static bool IsNear(Agent agent, SiegeLadder ladder)
    {
        return agent.Position.AsVec2.Distance(ladder.GameEntity.GlobalPosition.AsVec2) <= NearDistance;
    }

    private sealed class AgentTrack
    {
        public AgentTrack(SiegeLadder ladder, Vec3 position, float now)
        {
            Ladder = ladder;
            LastPosition = position;
            LastMoveTime = now;
            NearSince = now;
        }

        public SiegeLadder Ladder { get; }

        public Vec3 LastPosition { get; set; }

        public float LastMoveTime { get; set; }

        public float NearSince { get; }

        public bool Climbed { get; set; }
    }
}

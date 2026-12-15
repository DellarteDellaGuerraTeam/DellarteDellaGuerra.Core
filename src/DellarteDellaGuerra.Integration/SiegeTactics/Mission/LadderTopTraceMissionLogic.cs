using System.Collections.Generic;
using System.Linq;
using DellarteDellaGuerra.Domain.Common.Logging.Port;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.Integration.SiegeTactics.Mission;

/// <summary>
/// Diagnostic for men falling off a ladder's last metres: every TraceSeconds, each man on a ladder
/// below its top (within TraceMetres across and TraceDepth below) is logged with where he is, how he
/// moves, his two action channels, the navmesh face he stands on and the man nearest him. The fall
/// log samples once a second and could not tell a push from a jump at Framlingham's L203.
/// </summary>
public class LadderTopTraceMissionLogic : MissionLogic
{
    private const float TraceSeconds = 0.1f;
    private const float TraceMetres = 2.5f;
    private const float TraceDepth = 4f;

    private readonly LadderTops _ladderTops;
    private readonly ILogger _logger;
    private Dictionary<string, Vec3>? _tops;
    private float _nextTrace;

    public LadderTopTraceMissionLogic(LadderTops ladderTops, ILoggerFactory loggerFactory)
    {
        _ladderTops = ladderTops;
        _logger = loggerFactory.CreateLogger<LadderTopTraceMissionLogic>();
    }

    public override void OnMissionTick(float dt)
    {
        var now = Mission.CurrentTime;

        if (now < _nextTrace || !Mission.IsDeploymentFinished || Mission.MissionTeamAIType != TaleWorlds.MountAndBlade.Mission.MissionTeamAITypeEnum.Siege)
        {
            return;
        }

        _nextTrace = now + TraceSeconds;
        _tops ??= _ladderTops.Of(Mission);

        foreach (var top in _tops)
        {
            Trace(top.Key, top.Value, now);
        }
    }

    private void Trace(string ladder, Vec3 top, float now)
    {
        var men = Mission.Agents.Where(agent => agent.IsHuman && agent.IsActive() &&
                                                agent.Position.AsVec2.Distance(top.AsVec2) <= TraceMetres &&
                                                agent.Position.z < top.z && agent.Position.z > top.z - TraceDepth)
            .ToList();

        foreach (var man in men)
        {
            var position = man.Position;
            var velocity = man.Velocity;
            var nearest = Mission.Agents.Where(other => other != man && other.IsHuman && other.IsActive())
                .OrderBy(other => other.Position.DistanceSquared(position))
                .FirstOrDefault();
            var nearestText = nearest == null
                ? "nearest=-"
                : $"nearest={nearest.Index}{(nearest.Team?.Side == man.Team?.Side ? "f" : "e")} d={nearest.Position.Distance(position):F2} dz={nearest.Position.z - position.z:F2}";

            _logger.Info($"[siege-ltrace t={now:F1}] {ladder} {man.Team?.Side} {man.Index} " +
                         $"at=({position.x:F2},{position.y:F2},{position.z:F2}) belowTop={top.z - position.z:F2} " +
                         $"v=({velocity.x:F1},{velocity.y:F1},{velocity.z:F1}) a0={man.GetCurrentAction(0).GetName()} a1={man.GetCurrentAction(1).GetName()} " +
                         $"face={man.GetCurrentNavigationFaceId()} {nearestText}");
        }
    }
}

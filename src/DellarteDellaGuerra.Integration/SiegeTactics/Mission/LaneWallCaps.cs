using System.Collections.Generic;
using System.Linq;
using DellarteDellaGuerra.Domain.Common.Logging.Port;
using DellarteDellaGuerra.Domain.SiegeTactics;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.Integration.SiegeTactics.Mission;

/// <summary>
/// Each ladder lane's wall caps, from the wall walk where its men are counted (see
/// WallCapRule.CapForTheSpace), measured once a mission.
/// </summary>
public class LaneWallCaps
{
    private readonly WallCapSettings _wallCapSettings;
    private readonly WallSpace _wallSpace;
    private readonly WallCapRule _wallCapRule;
    private readonly ILogger _logger;
    private readonly Dictionary<FormationAI.BehaviorSide, (int Attackers, int Defenders)> _caps = new();

    public LaneWallCaps(WallCapSettings wallCapSettings, WallSpace wallSpace, WallCapRule wallCapRule, ILoggerFactory loggerFactory)
    {
        _wallCapSettings = wallCapSettings;
        _wallSpace = wallSpace;
        _wallCapRule = wallCapRule;
        _logger = loggerFactory.CreateLogger<LaneWallCaps>();
    }

    public int AttackerCapOf(FormationAI.BehaviorSide side)
    {
        return _caps.TryGetValue(side, out var caps) ? caps.Attackers : _wallCapSettings.AttackerCap;
    }

    public (int Attackers, int Defenders) Of(SiegeLane lane, Vec3 wall, float radius, float drop)
    {
        if (_caps.TryGetValue(lane.LaneSide, out var caps))
        {
            return caps;
        }

        var mission = TaleWorlds.MountAndBlade.Mission.Current;
        var ladderFaces = new HashSet<int>(mission.ActiveMissionObjects.OfType<SiegeLadder>().Select(ladder => ladder.OnWallNavMeshId));
        var squareMetres = _wallSpace.SquareMetresAround(mission.Scene, wall, radius, drop, ladderFaces);
        var perMan = _wallCapSettings.SquareMetresPerMan;
        caps = (_wallCapRule.CapForTheSpace(squareMetres, _wallCapSettings.AttackerCap, perMan),
            _wallCapRule.CapForTheSpace(squareMetres, _wallCapSettings.DefenderCap, _wallCapSettings.DefenderSquareMetresPerMan));
        _caps[lane.LaneSide] = caps;
        _logger.Info($"[siege-cap] side={lane.LaneSide} wall={squareMetres:F0}m2 at ({wall.x:F1},{wall.y:F1},{wall.z:F1}) perMan={perMan:F1}/{_wallCapSettings.DefenderSquareMetresPerMan:F1}m2 caps={caps.Attackers}/{caps.Defenders}");

        return caps;
    }

    public void Forget()
    {
        _caps.Clear();
    }
}

using System.Collections.Generic;
using System.Linq;
using DellarteDellaGuerra.Domain.Common.Logging.Port;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.Integration.SiegeTactics.Mission;

/// <summary>
/// Diagnostic for a ladder that lies on the ground while its lane storms. Newcastle's L203 was
/// pushed back at t25 and lay there until t182 with 50 to 74 attackers near it; London's R313,
/// Stokesay's R312 and Brougham's R302 rose late the same way. Once a ladder has lain down
/// FallenSeconds after being raised, or since LateRaiseSeconds into the battle if it never rose,
/// this logs who claims it and what its attacker standing points are doing, every RepeatSeconds.
/// </summary>
public class FallenLadderDiagnosticsMissionLogic : MissionLogic
{
    private const float CheckInterval = 1f;
    private const float FallenSeconds = 15f;
    private const float LateRaiseSeconds = 60f;
    private const float RepeatSeconds = 30f;

    private readonly ILogger _logger;
    private readonly Dictionary<SiegeLadder, float> _downSince = new();
    private readonly Dictionary<SiegeLadder, float> _nextLogTime = new();
    private readonly HashSet<SiegeLadder> _everRaised = new();

    private float _nextCheckTime;

    public FallenLadderDiagnosticsMissionLogic(ILoggerFactory loggerFactory)
    {
        _logger = loggerFactory.CreateLogger<FallenLadderDiagnosticsMissionLogic>();
    }

    public override void OnMissionTick(float dt)
    {
        base.OnMissionTick(dt);
        var now = Mission.CurrentTime;

        if (now < _nextCheckTime || Mission.MissionTeamAIType != TaleWorlds.MountAndBlade.Mission.MissionTeamAITypeEnum.Siege ||
            !Mission.IsDeploymentFinished)
        {
            return;
        }

        _nextCheckTime = now + CheckInterval;

        foreach (var ladder in Mission.ActiveMissionObjects.OfType<SiegeLadder>())
        {
            Check(ladder, now);
        }
    }

    private void Check(SiegeLadder ladder, float now)
    {
        if (ladder.State != SiegeLadder.LadderState.OnLand)
        {
            _downSince.Remove(ladder);
            _everRaised.Add(ladder);
            return;
        }

        if (!_downSince.ContainsKey(ladder))
        {
            _downSince[ladder] = now;
        }

        var downFor = now - _downSince[ladder];
        var isFallen = _everRaised.Contains(ladder) ? downFor >= FallenSeconds : now >= LateRaiseSeconds;

        if (!isFallen || (_nextLogTime.TryGetValue(ladder, out var nextLogTime) && now < nextLogTime))
        {
            return;
        }

        _nextLogTime[ladder] = now + RepeatSeconds;
        _logger.Info($"[siege-fallen-ladder t={now:F1}] {Describe(ladder)} down {downFor:F0}s raisedBefore={_everRaised.Contains(ladder)}");
    }

    private string Describe(SiegeLadder ladder)
    {
        var position = ladder.GameEntity.GlobalPosition;
        var users = string.Join(",", ladder.UserFormations.Select(formation => $"{formation.FormationIndex}[{formation.AI?.ActiveBehavior?.GetType().Name}]"));
        var points = string.Join(" ", ladder.StandingPoints
            .Select(point => $"{string.Join("/", point.GameEntity.Tags)}({point.GameEntity.GlobalPosition.x:F0},{point.GameEntity.GlobalPosition.y:F0},{point.GameEntity.GlobalPosition.z:F1})" +
                             $"{(point.IsDeactivated ? "off" : "")}{(point.HasUser ? "U" : "")}{(point.HasAIMovingTo ? "M" : "")}" +
                             $"d{NearestAttackerMetres(point):F0}"));
        var movingTo = Mission.Agents.Count(agent => agent.IsActive() && agent.Team?.Side == BattleSideEnum.Attacker &&
                                                     agent.AIMoveToGameObjectIsEnabled() &&
                                                     ladder.StandingPoints.Any(point => point.MovingAgent == agent));

        return $"{ladder.WeaponSide}#{ladder.OnWallNavMeshId}({position.x:F0},{position.y:F0}) deactivated={ladder.IsDeactivated} " +
               $"disabledForAttackers={ladder.IsDisabledForBattleSide(BattleSideEnum.Attacker)} users=[{users}] movingTo={movingTo} points: {points}";
    }

    private float NearestAttackerMetres(StandingPoint point)
    {
        var at = point.GameEntity.GlobalPosition;

        return Mission.Agents
            .Where(agent => agent.IsActive() && agent.Team?.Side == BattleSideEnum.Attacker)
            .Select(agent => agent.Position.Distance(at))
            .DefaultIfEmpty(float.MaxValue)
            .Min();
    }
}

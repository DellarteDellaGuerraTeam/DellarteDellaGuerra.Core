using System.Collections.Generic;
using System.Linq;
using DellarteDellaGuerra.Domain.Common.Logging.Port;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.Integration.SiegeTactics.Mission;

/// <summary>
/// Diagnostic for how well a siege's melee fights: per side, every ReportSeconds, how many melee
/// swings met something and how they ended (landed on an enemy, struck a friend, blocked, parried,
/// hit the wall), and how fast the men in contact with an enemy move. Big wall blobs looked like
/// men swinging into each other and the masonry without fighting; a wall cap should raise the
/// landed share and the movement.
/// </summary>
public class MeleeOutcomeDiagnosticsMissionLogic : MissionLogic
{
    private const float ReportSeconds = 10f;
    private const float ContactMetres = 3f;

    private readonly ILogger _logger;
    private readonly Dictionary<BattleSideEnum, Dictionary<string, int>> _outcomes = new();
    private float _nextReport;

    public MeleeOutcomeDiagnosticsMissionLogic(ILoggerFactory loggerFactory)
    {
        _logger = loggerFactory.CreateLogger<MeleeOutcomeDiagnosticsMissionLogic>();
    }

    public override void OnMeleeHit(Agent attacker, Agent victim, bool isCanceled, AttackCollisionData collisionData)
    {
        if (attacker?.Team == null || !attacker.IsHuman || Mission.MissionTeamAIType != TaleWorlds.MountAndBlade.Mission.MissionTeamAITypeEnum.Siege)
        {
            return;
        }

        Count(attacker.Team.Side, OutcomeOf(attacker, victim, collisionData));
    }

    public override void OnMissionTick(float dt)
    {
        var now = Mission.CurrentTime;

        if (now < _nextReport || !Mission.IsDeploymentFinished || Mission.MissionTeamAIType != TaleWorlds.MountAndBlade.Mission.MissionTeamAITypeEnum.Siege)
        {
            return;
        }

        _nextReport = now + ReportSeconds;

        foreach (var side in new[] { BattleSideEnum.Attacker, BattleSideEnum.Defender })
        {
            _outcomes.TryGetValue(side, out var outcomes);
            outcomes ??= new Dictionary<string, int>();
            var swings = outcomes.Values.Sum();
            outcomes.TryGetValue("landed", out var landed);
            _logger.Info($"[siege-melee t={now:F1}] side={side} swings={swings} landedShare={(swings == 0 ? 0f : (float)landed / swings):F2} " +
                         string.Join(" ", outcomes.OrderBy(outcome => outcome.Key).Select(outcome => $"{outcome.Key}={outcome.Value}")) +
                         $" {ContactSpeed(side)}");
        }

        _outcomes.Clear();
    }

    private static string OutcomeOf(Agent attacker, Agent victim, AttackCollisionData collisionData)
    {
        switch (collisionData.CollisionResult)
        {
            case CombatCollisionResult.StrikeAgent when collisionData.AttackBlockedWithShield:
                return "shieldBlocked";
            case CombatCollisionResult.StrikeAgent when victim?.Team != null && victim.Team.Side == attacker.Team.Side:
                return "friend";
            case CombatCollisionResult.StrikeAgent:
                return "landed";
            case CombatCollisionResult.Blocked:
            case CombatCollisionResult.ChamberBlocked:
                return "blocked";
            case CombatCollisionResult.Parried:
                return "parried";
            case CombatCollisionResult.HitWorld:
                return "world";
            default:
                return "other";
        }
    }

    // The mean speed of the side's men with an enemy within ContactMetres, and how many there are.
    private string ContactSpeed(BattleSideEnum side)
    {
        var enemy = side == BattleSideEnum.Attacker ? BattleSideEnum.Defender : BattleSideEnum.Attacker;
        var speeds = Mission.Agents
            .Where(agent => agent.IsActive() && agent.IsHuman && agent.Team?.Side == side &&
                            Mission.HasAnyAgentsOfSideInRange(agent.Position, ContactMetres, enemy))
            .Select(agent => agent.Velocity.Length)
            .ToList();

        return $"inContact={speeds.Count} contactSpeed={(speeds.Count == 0 ? 0f : speeds.Average()):F2}";
    }

    private void Count(BattleSideEnum side, string outcome)
    {
        if (!_outcomes.TryGetValue(side, out var outcomes))
        {
            outcomes = new Dictionary<string, int>();
            _outcomes[side] = outcomes;
        }

        outcomes[outcome] = outcomes.TryGetValue(outcome, out var count) ? count + 1 : 1;
    }
}

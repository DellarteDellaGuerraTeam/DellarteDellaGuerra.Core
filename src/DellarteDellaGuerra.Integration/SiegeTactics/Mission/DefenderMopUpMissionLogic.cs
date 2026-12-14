using System.Linq;
using DellarteDellaGuerra.Domain.Common.Logging.Port;
using DellarteDellaGuerra.Domain.SiegeTactics;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.Integration.SiegeTactics.Mission;

/// <summary>
/// Kills off the last defenders of a lost siege so that the battle can end (see
/// DefenderMopUpRule). The blow is credited to the nearest attacker. The player is never killed:
/// while he stands among the defenders, the defenders are left alone.
/// </summary>
public class DefenderMopUpMissionLogic : MissionLogic
{
    private const float CheckInterval = 2f;

    private readonly DefenderMopUpRule _defenderMopUpRule;
    private readonly ILogger _logger;

    private float _nextCheckTime;
    private float _lostSince = -1f;

    public DefenderMopUpMissionLogic(DefenderMopUpRule defenderMopUpRule, ILoggerFactory loggerFactory)
    {
        _defenderMopUpRule = defenderMopUpRule;
        _logger = loggerFactory.CreateLogger<DefenderMopUpMissionLogic>();
    }

    public override void OnMissionTick(float dt)
    {
        base.OnMissionTick(dt);
        var now = Mission.CurrentTime;

        if (now < _nextCheckTime || Mission.IsMissionEnding ||
            Mission.MissionTeamAIType != TaleWorlds.MountAndBlade.Mission.MissionTeamAITypeEnum.Siege)
        {
            return;
        }

        _nextCheckTime = now + CheckInterval;
        var defenders = Mission.Agents.Where(agent => agent.IsActive() && agent.IsHuman && agent.Team?.Side == BattleSideEnum.Defender).ToList();
        var attackers = Mission.Agents.Count(agent => agent.IsActive() && agent.IsHuman && agent.Team?.Side == BattleSideEnum.Attacker);
        var toSpawn = Mission.GetMissionBehavior<DefaultBattleMissionAgentSpawnLogic>()?.NumberOfRemainingDefenderTroops ?? int.MaxValue;
        var fleeing = defenders.Count(agent => agent.IsRunningAway);

        if (defenders.Any(agent => agent.IsPlayerControlled) ||
            !_defenderMopUpRule.IsLost(defenders.Count, toSpawn, fleeing, attackers))
        {
            _lostSince = -1f;
            return;
        }

        if (_lostSince < 0f)
        {
            _lostSince = now;
            _logger.Info($"[siege-ai] defenders lost: {defenders.Count} left ({fleeing} fleeing) against {attackers}; " +
                         $"killed off unless the battle ends first");
        }

        if (!_defenderMopUpRule.ShouldMopUp(now - _lostSince))
        {
            return;
        }

        foreach (var defender in defenders)
        {
            KillOff(defender);
        }

        _lostSince = -1f;
    }

    private void KillOff(Agent defender)
    {
        var killer = Mission.GetClosestEnemyAgent(defender.Team, defender.Position, 1000f);
        var blow = new Blow(killer?.Index ?? -1)
        {
            DamageType = DamageTypes.Blunt,
            BaseMagnitude = 2000f,
            InflictedDamage = 2000,
            GlobalPosition = defender.Position
        };
        blow.WeaponRecord.FillAsMeleeBlow(null, null, -1, -1);

        _logger.Info($"[siege-ai] defender killed off: {defender.Name} at ({defender.Position.x:F1},{defender.Position.y:F1},{defender.Position.z:F1}) " +
                     $"fleeing={defender.IsRunningAway} formation={defender.Formation?.FormationIndex}");
        defender.Die(blow);
    }
}

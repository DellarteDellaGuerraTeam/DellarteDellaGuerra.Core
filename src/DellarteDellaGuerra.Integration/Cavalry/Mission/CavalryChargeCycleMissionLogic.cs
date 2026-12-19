using DellarteDellaGuerra.Domain.Cavalry;
using DellarteDellaGuerra.Domain.Common.Logging.Port;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.Integration.Cavalry.Mission;

/// <summary>
/// Gives every field-battle formation a <see cref="CavalryChargeCycleBehavior"/> ahead of vanilla's own
/// behaviours. TeamAIGeneral adds its set when a formation gets its first unit, and only if the formation
/// has no BehaviorCharge yet. Adding just this one behaviour beforehand leaves that check passing, so
/// vanilla still adds everything, and this behaviour stays first in the list. That is the instance that
/// SetBehaviorWeight&lt;BehaviorTacticalCharge&gt; finds, so the vanilla copy is never weighted. No Harmony.
///
/// MissionCombatantsLogic.EarlyStart has added the team AIs by AfterStart, and no agent has spawned yet.
/// Siege and sally-out team AIs are left alone.
/// </summary>
public class CavalryChargeCycleMissionLogic : MissionLogic
{
    private readonly ILoggerFactory _loggerFactory;
    private readonly ILogger _logger;

    public CavalryChargeCycleMissionLogic(ILoggerFactory loggerFactory)
    {
        _loggerFactory = loggerFactory;
        _logger = loggerFactory.CreateLogger<CavalryChargeCycleMissionLogic>();
    }

    public override void AfterStart()
    {
        base.AfterStart();

        var installed = 0;
        var skipped = 0;

        foreach (var team in Mission.Teams)
        {
            if (team.TeamAI is not TeamAIGeneral)
            {
                continue;
            }

            foreach (var formation in team.FormationsIncludingSpecialAndEmpty)
            {
                if (TryInstall(formation))
                {
                    installed++;
                }
                else
                {
                    skipped++;
                }
            }
        }

        _logger.Info($"[cavalry-ai] charge cycle installed on {installed} formations, " +
                     $"{skipped} already had vanilla behaviours");
    }

    // A formation that already has vanilla's set would keep weighting the vanilla instance, so it is
    // left as it is rather than given a second, dead copy.
    private bool TryInstall(Formation formation)
    {
        if (formation.AI.GetBehavior<BehaviorCharge>() != null)
        {
            return false;
        }

        formation.AI.AddAiBehavior(new CavalryChargeCycleBehavior(formation, new CavalryChargeCycle(), new CavalryRideOut(),
            _loggerFactory.CreateLogger<CavalryChargeCycleBehavior>()));
        return true;
    }
}

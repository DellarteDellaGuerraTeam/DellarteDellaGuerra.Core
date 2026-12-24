using DellarteDellaGuerra.Domain.Cavalry;
using DellarteDellaGuerra.Domain.Common.Logging.Port;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.Integration.Cavalry.Mission;

/// <summary>
/// Gives every field-battle formation a <see cref="CavalryChargeCycleBehavior"/> ahead of vanilla's own
/// behaviours. TeamAIGeneral adds its set when a formation gets its first unit, and only if the formation
/// has no BehaviorCharge yet. Adding just this one behaviour beforehand leaves that check passing, so
/// vanilla still adds everything, and this behaviour stays first in the list. That is the instance that
/// SetBehaviorWeight&lt;BehaviorTacticalCharge&gt; finds, so the vanilla copy is never weighted. No Harmony.
///
/// Vanilla's TacticCharge is swapped for <see cref="CavalryCycleTacticCharge"/>, or cavalry under the
/// all-out charge would never use this behaviour.
///
/// MissionCombatantsLogic.EarlyStart has added the team AIs by AfterStart, and no agent has spawned yet.
/// Siege and sally-out team AIs are left alone.
///
/// It also runs the cycle for cavalry the player orders to charge, which vanilla takes off AI control.
/// </summary>
public class CavalryChargeCycleMissionLogic : MissionLogic
{
    private const float PlayerChargeTickSeconds = 0.5f;

    private readonly ILoggerFactory _loggerFactory;
    private readonly ILogger _logger;

    private float _nextPlayerChargeTick;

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

            team.OnOrderIssued += OnOrderIssued;
            // MissionCombatantsLogic gives every field-battle team AI a TacticCharge.
            team.RemoveTacticOption(typeof(TacticCharge));
            team.AddTacticOption(new CavalryCycleTacticCharge(team));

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

    public override void OnMissionTick(float dt)
    {
        if (Mission.CurrentTime < _nextPlayerChargeTick)
        {
            return;
        }

        _nextPlayerChargeTick = Mission.CurrentTime + PlayerChargeTickSeconds;

        foreach (var team in Mission.Teams)
        {
            foreach (var formation in team.FormationsIncludingEmpty)
            {
                formation.AI.GetBehavior<CavalryChargeCycleBehavior>()?.TickUnderPlayerCharge();
            }
        }
    }

    private void OnOrderIssued(OrderType orderType, MBReadOnlyList<Formation> appliedFormations,
        OrderController orderController, params object[] delegateParams)
    {
        var charges = orderType is OrderType.Charge or OrderType.ChargeWithTarget;

        if (!charges && !EndsCharge(orderType))
        {
            return;
        }

        foreach (var formation in appliedFormations)
        {
            var behavior = formation.AI.GetBehavior<CavalryChargeCycleBehavior>();

            if (behavior == null)
            {
                continue;
            }

            behavior.FollowPlayerCharge(charges && formation.QuerySystem.IsCavalryFormation);
            _logger.Info($"[cavalry-ai t={Mission.CurrentTime:F1}] {formation.Team.Side} {formation.FormationIndex} " +
                         $"player order {orderType}, follows charge cycle={charges}");
        }
    }

    // Every order that moves the formation somewhere else replaces the charge.
    private static bool EndsCharge(OrderType orderType) =>
        orderType is >= OrderType.Move and <= OrderType.FallBack
            or OrderType.AttackEntity or OrderType.PointDefence or OrderType.Use;

    // A formation that already has vanilla's set would keep weighting the vanilla instance, so it is
    // left as it is rather than given a second, dead copy.
    private bool TryInstall(Formation formation)
    {
        if (formation.AI.GetBehavior<BehaviorCharge>() != null)
        {
            return false;
        }

        formation.AI.AddAiBehavior(new CavalryChargeCycleBehavior(formation, new CavalryChargeCycle(), new CavalryRideOut(), new EnemyStrength(),
            _loggerFactory.CreateLogger<CavalryChargeCycleBehavior>()));
        return true;
    }
}

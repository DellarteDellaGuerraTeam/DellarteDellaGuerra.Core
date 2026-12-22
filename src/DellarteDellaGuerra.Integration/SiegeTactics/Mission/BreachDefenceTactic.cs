using System.Linq;
using DellarteDellaGuerra.Domain.SiegeTactics;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.Integration.SiegeTactics.Mission;

/// <summary>
/// Vanilla's castle defence, with a breach's defenders kept from charging out of the castle (see
/// BreachDefenceRule). Vanilla's tick resets every formation's behaviour weights, so the charge is
/// turned off again straight after it, before the formations pick their behaviour.
/// </summary>
public class BreachDefenceTactic : TacticDefendCastle
{
    private readonly BreachDefenceRule _breachDefenceRule;

    public BreachDefenceTactic(Team team, BreachDefenceRule breachDefenceRule)
        : base(team)
    {
        _breachDefenceRule = breachDefenceRule;
    }

    public override void TickOccasionally()
    {
        base.TickOccasionally();

        if (TeamAISiegeComponent.SiegeLanes == null)
        {
            return;
        }

        foreach (var formation in FormationsIncludingEmpty.Where(formation => formation.CountOfUnits > 0 && formation.IsAIControlled))
        {
            KeepInside(formation);
        }
    }

    private void KeepInside(Formation formation)
    {
        var charge = formation.AI.GetBehavior<BehaviorCharge>();
        var enemy = formation.CachedClosestEnemyFormation;

        if (charge == null || enemy == null)
        {
            return;
        }

        var defendsOpenBreach = TeamAISiegeComponent.SiegeLanes.Any(lane => lane.LaneSide == formation.AI.Side && lane.IsBreach && lane.IsOpen);
        var isInside = TeamAISiegeComponent.IsFormationInsideCastle(formation, includeOnlyPositionedUnits: true);
        var enemyIsInside = TeamAISiegeComponent.IsFormationInsideCastle(enemy.Formation, includeOnlyPositionedUnits: true);

        if (!_breachDefenceRule.MayCharge(defendsOpenBreach, isInside, enemyIsInside))
        {
            charge.WeightFactor = 0f;
        }
    }
}

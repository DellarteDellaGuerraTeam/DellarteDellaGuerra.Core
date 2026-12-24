using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.Integration.Cavalry.Mission;

/// <summary>
/// Vanilla's all-out charge with cavalry sent through <see cref="CavalryChargeCycleBehavior"/>: TacticCharge is
/// the only tactic below 20 Tactics, so without this the cycle rarely ran. A subclass, so the team AI's
/// "is TacticCharge" fallback still picks it. Once the enemy is broken, the plain charge runs down the survivors.
/// </summary>
public class CavalryCycleTacticCharge : TacticCharge
{
    private const float ChargeWeight = 10000f;

    public CavalryCycleTacticCharge(Team team)
        : base(team)
    {
    }

    public override void TickOccasionally()
    {
        base.TickOccasionally();

        foreach (var formation in FormationsIncludingEmpty)
        {
            if (formation.CountOfUnits > 0 && formation.QuerySystem.IsCavalryFormation &&
                formation.AI.GetBehavior<BehaviorTacticalCharge>() is CavalryChargeCycleBehavior { IsMoppingUp: false })
            {
                formation.AI.SetBehaviorWeight<BehaviorCharge>(0f);
                formation.AI.SetBehaviorWeight<BehaviorTacticalCharge>(ChargeWeight);
            }
        }
    }
}

using DellarteDellaGuerra.Domain.SiegeTactics;

namespace DellarteDellaGuerra.Domain.Tests.SiegeTactics;

public class BreachDefenceRuleShould
{
    private readonly BreachDefenceRule _breachDefenceRule = new();

    [Fact]
    public void KeepABreachsDefendersFromChargingOutAtEnemiesOutside()
    {
        Assert.False(_breachDefenceRule.MayCharge(defendsOpenBreach: true, isInside: true, nearestEnemyIsInside: false));
    }

    [Fact]
    public void LetABreachsDefendersChargeEnemiesInside()
    {
        Assert.True(_breachDefenceRule.MayCharge(defendsOpenBreach: true, isInside: true, nearestEnemyIsInside: true));
    }

    [Fact]
    public void LeaveOtherDefendersToVanilla()
    {
        Assert.True(_breachDefenceRule.MayCharge(defendsOpenBreach: false, isInside: true, nearestEnemyIsInside: false));
        Assert.True(_breachDefenceRule.MayCharge(defendsOpenBreach: true, isInside: false, nearestEnemyIsInside: false));
    }
}

namespace DellarteDellaGuerra.Domain.SiegeTactics
{
    /// <summary>
    /// Vanilla lets a defender formation charge past the walls whenever its side's lane is an open
    /// breach (TeamAISiegeComponent.CalculateIsChargePastWallsApplicable, meant for the attackers),
    /// so a breach's defenders charge out after the attackers waiting below the rubble: at Lincoln,
    /// walls down, up to 56 defenders fought on the slope outside the left breach for 90 s. This
    /// rule keeps a breach's defenders from charging while they are inside and their nearest enemy
    /// is still outside; once the attackers are in, they may charge them.
    /// </summary>
    public sealed class BreachDefenceRule
    {
        public bool MayCharge(bool defendsOpenBreach, bool isInside, bool nearestEnemyIsInside)
        {
            return !defendsOpenBreach || !isInside || nearestEnemyIsInside;
        }
    }
}

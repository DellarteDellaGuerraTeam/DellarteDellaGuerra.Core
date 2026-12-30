namespace DellarteDellaGuerra.Domain.SiegeEngines
{
    // Vanilla's AI assault decision and auto-resolve count only vanilla engine types. DADG attackers build
    // cannons in place of trebuchets, so each built cannon counts as one built trebuchet would.
    public sealed class CannonSiegeEquipmentRule
    {
        private const float RangedEngineAdvantageCut = 0.08f;

        public int CountEquipmentBuilt(int vanillaCount, BuiltSiegeEngines engines) => vanillaCount + engines.Cannons;

        // Vanilla divides the wall's advantage by 1 + a share per built engine; a cannon adds a trebuchet's share.
        public float AdjustSettlementAdvantage(float vanillaAdvantage, BuiltSiegeEngines engines)
        {
            if (engines.Cannons == 0)
            {
                return vanillaAdvantage;
            }

            float vanillaDivisor = VanillaDivisor(engines);
            float divisorWithCannons = vanillaDivisor + engines.Cannons * RangedEngineAdvantageCut;

            return vanillaAdvantage * vanillaDivisor / divisorWithCannons;
        }

        // Vanilla's divisor without the tower and fire-engine shares, as DADG attackers cannot build those.
        private static float VanillaDivisor(BuiltSiegeEngines engines)
        {
            float breachShare = engines.HasRam ? 0.25f : 0f;
            float ramShare = engines.HasImprovedRam ? 0.24f : engines.HasRam ? 0.16f : 0f;

            return 1f + breachShare + ramShare + engines.Trebuchets * RangedEngineAdvantageCut;
        }
    }
}

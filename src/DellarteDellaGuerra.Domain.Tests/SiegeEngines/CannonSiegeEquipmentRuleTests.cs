using DellarteDellaGuerra.Domain.SiegeEngines;

namespace DellarteDellaGuerra.Domain.Tests.SiegeEngines
{
    public class CannonSiegeEquipmentRuleTests
    {
        private readonly CannonSiegeEquipmentRule _cannonSiegeEquipmentRule = new CannonSiegeEquipmentRule();

        [Fact]
        public void CountEquipmentBuilt_RamAndFourCannons_Five()
        {
            var engines = new BuiltSiegeEngines(true, false, 0, 4);

            Assert.Equal(5, _cannonSiegeEquipmentRule.CountEquipmentBuilt(1, engines));
        }

        [Fact]
        public void CountEquipmentBuilt_NoCannons_VanillaCount()
        {
            var engines = new BuiltSiegeEngines(true, false, 2, 0);

            Assert.Equal(4, _cannonSiegeEquipmentRule.CountEquipmentBuilt(4, engines));
        }

        [Fact]
        public void AdjustSettlementAdvantage_NoCannons_Unchanged()
        {
            var engines = new BuiltSiegeEngines(true, false, 0, 0);

            Assert.Equal(4.2553f, _cannonSiegeEquipmentRule.AdjustSettlementAdvantage(4.2553f, engines), 3);
        }

        [Fact]
        public void AdjustSettlementAdvantage_RamAndFourCannons_SameAsRamAndFourTrebuchets()
        {
            // Wall level 2: vanilla gives 6 / 1.41 with only the ram counted, and 6 / 1.73 with four trebuchets.
            var engines = new BuiltSiegeEngines(true, false, 0, 4);

            float advantage = _cannonSiegeEquipmentRule.AdjustSettlementAdvantage(6f / 1.41f, engines);

            Assert.Equal(6f / 1.73f, advantage, 3);
        }

        [Fact]
        public void AdjustSettlementAdvantage_KeepsPerkEffectsAsAFactor()
        {
            var engines = new BuiltSiegeEngines(true, false, 0, 2);

            float advantage = _cannonSiegeEquipmentRule.AdjustSettlementAdvantage(2f * 6f / 1.41f, engines);

            Assert.Equal(2f * 6f / 1.57f, advantage, 3);
        }
    }
}

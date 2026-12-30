using System.Collections.Generic;
using System.Linq;
using DellarteDellaGuerra.Domain.SiegeEngines;
using DellarteDellaGuerra.Infrastructure.SiegeEngines;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Siege;
using TaleWorlds.Core;

namespace DellarteDellaGuerra.Integration.SiegeEngines.Campaign
{
    // Counts the attacker's built cannons where vanilla counts only its own engines: in the AI's decision to
    // assault (BesiegerCamp.StartingAssaultOnBesiegedSettlementIsLogical) and in the settlement's advantage.
    public class DadgCombatSimulationModel : CombatSimulationModel
    {
        private readonly CombatSimulationModel _combatSimulationModel;
        private readonly ICannonRepository _cannonRepository;
        private readonly CannonSiegeEquipmentRule _cannonSiegeEquipmentRule;
        private HashSet<string>? _cannonIds;

        public DadgCombatSimulationModel(
            CombatSimulationModel combatSimulationModel,
            ICannonRepository cannonRepository,
            CannonSiegeEquipmentRule cannonSiegeEquipmentRule)
        {
            _combatSimulationModel = combatSimulationModel;
            _cannonRepository = cannonRepository;
            _cannonSiegeEquipmentRule = cannonSiegeEquipmentRule;
        }

        public override int GetNumberOfEquipmentsBuilt(Settlement settlement)
        {
            int vanillaCount = _combatSimulationModel.GetNumberOfEquipmentsBuilt(settlement);

            if (settlement.SiegeEvent == null || !settlement.IsFortification)
            {
                return vanillaCount;
            }

            return _cannonSiegeEquipmentRule.CountEquipmentBuilt(vanillaCount, ReadBuiltEngines(settlement.SiegeEvent));
        }

        public override float GetSettlementAdvantage(Settlement settlement)
        {
            float vanillaAdvantage = _combatSimulationModel.GetSettlementAdvantage(settlement);

            if (settlement.SiegeEvent == null || !settlement.IsFortification)
            {
                return vanillaAdvantage;
            }

            return _cannonSiegeEquipmentRule.AdjustSettlementAdvantage(vanillaAdvantage, ReadBuiltEngines(settlement.SiegeEvent));
        }

        private BuiltSiegeEngines ReadBuiltEngines(SiegeEvent siegeEvent)
        {
            _cannonIds ??= new HashSet<string>(_cannonRepository.GetAllCannons().Select(cannon => cannon.Id));

            List<SiegeEngineType> built = siegeEvent.GetSiegeEventSide(BattleSideEnum.Attacker).SiegeEngines
                .AllSiegeEngines()
                .Where(engine => engine.IsConstructed)
                .Select(engine => engine.SiegeEngine)
                .ToList();

            return new BuiltSiegeEngines(
                built.Any(type => type == DefaultSiegeEngineTypes.Ram || type == DefaultSiegeEngineTypes.ImprovedRam),
                built.Contains(DefaultSiegeEngineTypes.ImprovedRam),
                built.Count(type => type == DefaultSiegeEngineTypes.Trebuchet),
                built.Count(type => _cannonIds.Contains(type.StringId)));
        }

        public override ExplainedNumber SimulateHit(CharacterObject strikerTroop, CharacterObject struckTroop,
            PartyBase strikerParty, PartyBase struckParty, float strikerAdvantage, MapEvent battle,
            BattleEnvironment battleEnvironment, float strikerSideMorale, float struckSideMorale) =>
            _combatSimulationModel.SimulateHit(strikerTroop, struckTroop, strikerParty, struckParty, strikerAdvantage,
                battle, battleEnvironment, strikerSideMorale, struckSideMorale);

        public override ExplainedNumber SimulateHit(Ship strikerShip, Ship struckShip, PartyBase strikerParty,
            PartyBase struckParty, SiegeEngineType siegeEngine, float strikerAdvantage, MapEvent battle,
            out int troopCasualties) =>
            _combatSimulationModel.SimulateHit(strikerShip, struckShip, strikerParty, struckParty, siegeEngine,
                strikerAdvantage, battle, out troopCasualties);

        public override (int defenderRounds, int attackerRounds) GetSimulationTicksForBattleRound(MapEvent mapEvent) =>
            _combatSimulationModel.GetSimulationTicksForBattleRound(mapEvent);

        public override float GetMaximumSiegeEquipmentProgress(Settlement settlement) =>
            _combatSimulationModel.GetMaximumSiegeEquipmentProgress(settlement);

        public override void GetBattleAdvantage(MapEvent mapEvent, out ExplainedNumber defenderAdvantage,
            out ExplainedNumber attackerAdvantage) =>
            _combatSimulationModel.GetBattleAdvantage(mapEvent, out defenderAdvantage, out attackerAdvantage);

        public override float GetShipSiegeEngineHitChance(Ship ship, SiegeEngineType siegeEngineType, BattleSideEnum battleSide) =>
            _combatSimulationModel.GetShipSiegeEngineHitChance(ship, siegeEngineType, battleSide);

        public override int GetPursuitRoundCount(MapEvent mapEvent) =>
            _combatSimulationModel.GetPursuitRoundCount(mapEvent);

        public override float GetBluntDamageChance(CharacterObject strikerTroop, CharacterObject strikedTroop,
            PartyBase strikerParty, PartyBase strikedParty, MapEvent battle) =>
            _combatSimulationModel.GetBluntDamageChance(strikerTroop, strikedTroop, strikerParty, strikedParty, battle);

        public override TaleWorlds.CampaignSystem.CampaignTime GetSimulationTickInterval(MapEvent mapEvent) =>
            _combatSimulationModel.GetSimulationTickInterval(mapEvent);

        public override int GetParticipatingTroopCount(MapEventSide side) =>
            _combatSimulationModel.GetParticipatingTroopCount(side);

        public override float GetShipCombatImportance(Ship ship) =>
            _combatSimulationModel.GetShipCombatImportance(ship);

        public override float GetShipCombatScore(Ship ship) =>
            _combatSimulationModel.GetShipCombatScore(ship);
    }
}

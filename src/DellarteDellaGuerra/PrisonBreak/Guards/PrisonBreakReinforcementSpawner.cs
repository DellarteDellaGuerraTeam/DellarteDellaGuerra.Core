using System.Collections.Generic;
using System.Linq;
using DellarteDellaGuerra.Domain.PrisonBreak.Guards;
using Helpers;
using SandBox;
using SandBox.Missions.AgentBehaviors;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Engine;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Objects;

namespace DellarteDellaGuerra.PrisonBreak.Guards
{
    /// <summary>
    /// Sends one soldier down to the dungeon once the player has put every guard down, picked by the settlement's
    /// security (<see cref="PrisonBreakReinforcement"/>). The soldier appears where the player came in and patrols
    /// back and forth through the dungeon's area markers, nearest first (<see cref="PrisonBreakPatrolBehavior"/>).
    /// The player spawn is not a usable point, so the soldier is spawned on any free point and then moved there.
    /// </summary>
    public sealed class PrisonBreakReinforcementSpawner
    {
        private const string PrisonLocationId = "prison";
        private const string EntranceSpawnTag = "sp_prison_break";
        private const string RegularGuardWeaponId = "battania_mace_1_t2";

        private readonly PrisonBreakReinforcement _prisonBreakReinforcement;

        public PrisonBreakReinforcementSpawner(PrisonBreakReinforcement prisonBreakReinforcement)
        {
            _prisonBreakReinforcement = prisonBreakReinforcement;
        }

        public Agent? Send(Mission mission, MatrixFrame playerSpawnFrame)
        {
            Settlement settlement = Settlement.CurrentSettlement;
            ReinforcementTier tier = _prisonBreakReinforcement.For(settlement.Town.Security);
            CharacterObject? troop = tier == ReinforcementTier.None ? null : PickTroop(settlement.Culture, tier);
            if (troop == null)
            {
                return null;
            }

            LocationCharacter locationCharacter = CreateLocationCharacter(troop, tier);
            LocationComplex.Current.ChangeLocation(locationCharacter, null, LocationComplex.Current.GetLocationWithId(PrisonLocationId));

            Agent? soldier = mission.Agents.LastOrDefault(agent => agent.Character == troop);
            if (soldier != null)
            {
                SetUp(mission, soldier, playerSpawnFrame);
            }

            return soldier;
        }

        // As vanilla picks a prison guard: a melee troop of the settlement culture's line, of the tier's rank.
        private static CharacterObject? PickTroop(CultureObject culture, ReinforcementTier tier)
        {
            List<CharacterObject> troops = tier == ReinforcementTier.Veteran
                ? CharacterHelper.GetTroopTree(culture.BasicTroop, 5f, 6f).ToList()
                : CharacterHelper.GetTroopTree(culture.BasicTroop, 2f, 3f).ToList();
            if (troops.Count == 0 && tier == ReinforcementTier.Veteran && culture.EliteBasicTroop != null)
            {
                troops = CharacterHelper.GetTroopTree(culture.EliteBasicTroop, 5f, 6f).ToList();
            }

            List<CharacterObject> meleeTroops = troops.Where(troop => !troop.IsRanged).ToList();
            List<CharacterObject> candidates = meleeTroops.Count > 0 ? meleeTroops : troops;
            return candidates.Count > 0 ? candidates.GetRandomElement() : null;
        }

        private static LocationCharacter CreateLocationCharacter(CharacterObject troop, ReinforcementTier tier)
        {
            // A regular guard gets vanilla's prison guard mace; a veteran keeps their own weapons.
            Equipment equipment = troop.Equipment.Clone(tier == ReinforcementTier.Regular);
            if (tier == ReinforcementTier.Regular)
            {
                equipment.AddEquipmentToSlotWithoutAgent(EquipmentIndex.WeaponItemBeginSlot,
                    new EquipmentElement(Game.Current.ObjectManager.GetObject<ItemObject>(RegularGuardWeaponId)));
            }

            AgentData agentData = new AgentData(new SimpleAgentOrigin(troop)).Equipment(equipment);
            IAgentBehaviorManager agentBehaviorManager = SandBoxManager.Instance.AgentBehaviorManager;
            return new LocationCharacter(agentData, agentBehaviorManager.AddStandGuardBehaviors, EntranceSpawnTag, true,
                LocationCharacter.CharacterRelations.Enemy,
                ActionSetCode.GenerateActionSetNameWithSuffix(agentData.AgentMonster, agentData.AgentIsFemale, "_guard"), false);
        }

        private static void SetUp(Mission mission, Agent soldier, MatrixFrame playerSpawnFrame)
        {
            soldier.SetTeam(mission.PlayerEnemyTeam, true);
            soldier.SetAgentFlags((soldier.GetAgentFlags() | AgentFlag.CanGetAlarmed) & ~AgentFlag.CanRetreat);
            soldier.TeleportToPosition(playerSpawnFrame.origin);
            Vec2 facing = playerSpawnFrame.rotation.f.AsVec2.Normalized();
            soldier.SetMovementDirection(in facing);

            List<WorldPosition> route = mission.ActiveMissionObjects.OfType<AreaMarker>()
                .Select(marker => marker.GameEntity.GlobalPosition)
                .OrderBy(position => position.DistanceSquared(playerSpawnFrame.origin))
                .Select(position => new WorldPosition(mission.Scene, position))
                .ToList();

            DailyBehaviorGroup dailyBehaviorGroup = soldier.GetComponent<CampaignAgentComponent>().AgentNavigator
                .GetBehaviorGroup<DailyBehaviorGroup>();
            dailyBehaviorGroup.RemoveBehavior<StandGuardBehavior>();
            PrisonBreakPatrolBehavior patrol = dailyBehaviorGroup.AddBehavior<PrisonBreakPatrolBehavior>();
            dailyBehaviorGroup.SetScriptedBehavior<PrisonBreakPatrolBehavior>();
            patrol.SetRoute(route);
        }
    }
}

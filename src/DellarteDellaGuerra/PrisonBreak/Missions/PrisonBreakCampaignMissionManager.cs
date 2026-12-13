using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace DellarteDellaGuerra.PrisonBreak.Missions
{
    /// <summary>
    /// Wraps the campaign's mission manager so that the prison break opens DADG's pre-stealth mission.
    /// Every other mission is passed to the wrapped manager unchanged.
    /// </summary>
    public sealed class PrisonBreakCampaignMissionManager : CampaignMission.ICampaignMissionManager
    {
        private readonly CampaignMission.ICampaignMissionManager _campaignMissionManager;
        private readonly PrisonBreakMissionOpener _prisonBreakMissionOpener;

        public PrisonBreakCampaignMissionManager(CampaignMission.ICampaignMissionManager campaignMissionManager,
            PrisonBreakMissionOpener prisonBreakMissionOpener)
        {
            _campaignMissionManager = campaignMissionManager;
            _prisonBreakMissionOpener = prisonBreakMissionOpener;
        }

        public IMission OpenPrisonBreakMission(string scene, Location location, CharacterObject prisonerCharacter) =>
            _prisonBreakMissionOpener.Open(scene, location, prisonerCharacter);

        public IMission OpenSiegeMissionWithDeployment(string scene, float[] wallHitPointsPercentages, bool hasAnySiegeTower,
            List<MissionSiegeWeapon> siegeWeaponsOfAttackers, List<MissionSiegeWeapon> siegeWeaponsOfDefenders, bool isPlayerAttacker,
            int upgradeLevel, bool isSallyOut, bool isReliefForceAttack) =>
            _campaignMissionManager.OpenSiegeMissionWithDeployment(scene, wallHitPointsPercentages, hasAnySiegeTower,
                siegeWeaponsOfAttackers, siegeWeaponsOfDefenders, isPlayerAttacker, upgradeLevel, isSallyOut, isReliefForceAttack);

        public IMission OpenSiegeMissionNoDeployment(string scene, bool isSallyOut, bool isReliefForceAttack) =>
            _campaignMissionManager.OpenSiegeMissionNoDeployment(scene, isSallyOut, isReliefForceAttack);

        public IMission OpenSiegeLordsHallFightMission(string scene, FlattenedTroopRoster attackerPriorityList) =>
            _campaignMissionManager.OpenSiegeLordsHallFightMission(scene, attackerPriorityList);

        public IMission OpenBattleMission(MissionInitializerRecord rec) =>
            _campaignMissionManager.OpenBattleMission(rec);

        public IMission OpenCaravanBattleMission(MissionInitializerRecord rec, bool isCaravan) =>
            _campaignMissionManager.OpenCaravanBattleMission(rec, isCaravan);

        public IMission OpenBattleMission(string scene, bool usesTownDecalAtlas, string sceneLevels) =>
            _campaignMissionManager.OpenBattleMission(scene, usesTownDecalAtlas, sceneLevels);

        public IMission OpenNavalRaidMission(TroopRoster navalRaidTroops, BattleSideEnum navalSide, List<Ship> allShips) =>
            _campaignMissionManager.OpenNavalRaidMission(navalRaidTroops, navalSide, allShips);

        public IMission OpenNavalBattleMission(MissionInitializerRecord rec) =>
            _campaignMissionManager.OpenNavalBattleMission(rec);

        public IMission OpenNavalSetPieceBattleMission(MissionInitializerRecord rec, MBList<IShipOrigin> playerShips,
            MBList<IShipOrigin> playerAllyShips, MBList<IShipOrigin> enemyShips) =>
            _campaignMissionManager.OpenNavalSetPieceBattleMission(rec, playerShips, playerAllyShips, enemyShips);

        public IMission OpenHideoutBattleMission(string scene, FlattenedTroopRoster playerTroops, bool isTutorial) =>
            _campaignMissionManager.OpenHideoutBattleMission(scene, playerTroops, isTutorial);

        public IMission OpenTownCenterMission(string scene, int townUpgradeLevel, Location location, CharacterObject talkToChar,
            string playerSpawnTag) =>
            _campaignMissionManager.OpenTownCenterMission(scene, townUpgradeLevel, location, talkToChar, playerSpawnTag);

        public IMission OpenCastleCourtyardMission(string scene, int castleUpgradeLevel, Location location, CharacterObject talkToChar) =>
            _campaignMissionManager.OpenCastleCourtyardMission(scene, castleUpgradeLevel, location, talkToChar);

        public IMission OpenVillageMission(string scene, Location location, CharacterObject talkToChar) =>
            _campaignMissionManager.OpenVillageMission(scene, location, talkToChar);

        public IMission OpenIndoorMission(string scene, int upgradeLevel, Location location, CharacterObject talkToChar) =>
            _campaignMissionManager.OpenIndoorMission(scene, upgradeLevel, location, talkToChar);

        public IMission OpenArenaStartMission(string scene, Location location, CharacterObject talkToChar) =>
            _campaignMissionManager.OpenArenaStartMission(scene, location, talkToChar);

        public IMission OpenArenaDuelMission(string scene, Location location, CharacterObject duelCharacter, bool requireCivilianEquipment,
            bool spawnBOthSidesWithHorse, Action<CharacterObject> onDuelEndAction, float customAgentHealth) =>
            _campaignMissionManager.OpenArenaDuelMission(scene, location, duelCharacter, requireCivilianEquipment,
                spawnBOthSidesWithHorse, onDuelEndAction, customAgentHealth);

        public IMission OpenConversationMission(ConversationCharacterData playerCharacterData, ConversationCharacterData conversationPartnerData,
            string specialScene, string sceneLevels, bool isMultiAgentConversation) =>
            _campaignMissionManager.OpenConversationMission(playerCharacterData, conversationPartnerData, specialScene, sceneLevels,
                isMultiAgentConversation);

        public IMission OpenMeetingMission(string scene, CharacterObject character) =>
            _campaignMissionManager.OpenMeetingMission(scene, character);

        public IMission OpenAlleyFightMission(string scene, int upgradeLevel, Location location, TroopRoster playerSideTroops,
            TroopRoster rivalSideTroops) =>
            _campaignMissionManager.OpenAlleyFightMission(scene, upgradeLevel, location, playerSideTroops, rivalSideTroops);

        public IMission OpenCombatMissionWithDialogue(string scene, CharacterObject characterToTalkTo, int upgradeLevel) =>
            _campaignMissionManager.OpenCombatMissionWithDialogue(scene, characterToTalkTo, upgradeLevel);

        public IMission OpenBattleMissionWhileEnteringSettlement(string scene, int upgradeLevel, int numberOfMaxTroopToBeSpawnedForPlayer,
            int numberOfMaxTroopToBeSpawnedForOpponent) =>
            _campaignMissionManager.OpenBattleMissionWhileEnteringSettlement(scene, upgradeLevel, numberOfMaxTroopToBeSpawnedForPlayer,
                numberOfMaxTroopToBeSpawnedForOpponent);

        public IMission OpenRetirementMission(string scene, Location location, CharacterObject talkToChar, string sceneLevels,
            string unconsciousMenuId) =>
            _campaignMissionManager.OpenRetirementMission(scene, location, talkToChar, sceneLevels, unconsciousMenuId);

        public IMission OpenHideoutAmbushMission(string sceneName, FlattenedTroopRoster playerTroops, Location location) =>
            _campaignMissionManager.OpenHideoutAmbushMission(sceneName, playerTroops, location);

        public IMission OpenDisguiseMission(string scene, bool willSetUpContact, string sceneLevels, Location fromLocation) =>
            _campaignMissionManager.OpenDisguiseMission(scene, willSetUpContact, sceneLevels, fromLocation);
    }
}

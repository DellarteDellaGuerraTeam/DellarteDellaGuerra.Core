using System.Collections.Generic;
using DellarteDellaGuerra.Domain.Diplomacy;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.BarterSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.LogEntries;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace DellarteDellaGuerra.Diplomacy
{
    /// <summary>
    /// Holds the kingdoms of <see cref="ConstantWarPolicy"/> at war for as long as both exist. The game
    /// reads a constant war before the stored stance, skips such a pair when a kingdom looks for a peace
    /// to propose, and refuses a peace decision between them. Everything else stays with the wrapped
    /// model.
    /// </summary>
    public class DadgDiplomacyModel : DiplomacyModel
    {
        private readonly ConstantWarPolicy _constantWarPolicy;

        public DadgDiplomacyModel(ConstantWarPolicy constantWarPolicy)
        {
            _constantWarPolicy = constantWarPolicy;
        }

        public override bool IsAtConstantWar(IFaction faction1, IFaction faction2) =>
            AreKingdomsAtConstantWar(faction1, faction2) || BaseModel.IsAtConstantWar(faction1, faction2);

        public override DiplomacyStance GetDefaultDiplomaticStance(IFaction faction1, IFaction faction2) =>
            AreKingdomsAtConstantWar(faction1, faction2)
                ? DiplomacyStance.War
                : BaseModel.GetDefaultDiplomaticStance(faction1, faction2);

        // Only the two kingdoms themselves are bound. The game also asks this of a clan and a kingdom,
        // and expels a clan that is at constant war with its own realm, so a lord of either house must
        // answer no: he stays free to leave, and to cross over to the other side.
        private bool AreKingdomsAtConstantWar(IFaction faction1, IFaction faction2) =>
            faction1 is Kingdom kingdom && faction2 is Kingdom otherKingdom
            && !kingdom.IsEliminated && !otherKingdom.IsEliminated
            && _constantWarPolicy.AreAtConstantWar(kingdom.StringId, otherKingdom.StringId);

        public override int MaxRelationLimit => BaseModel.MaxRelationLimit;

        public override int MinRelationLimit => BaseModel.MinRelationLimit;

        public override int MaxNeutralRelationLimit => BaseModel.MaxNeutralRelationLimit;

        public override int MinNeutralRelationLimit => BaseModel.MinNeutralRelationLimit;

        public override int MinimumRelationWithConversationCharacterToJoinKingdom =>
            BaseModel.MinimumRelationWithConversationCharacterToJoinKingdom;

        public override int GiftingTownRelationshipBonus => BaseModel.GiftingTownRelationshipBonus;

        public override int GiftingCastleRelationshipBonus => BaseModel.GiftingCastleRelationshipBonus;

        public override float WarDeclarationScorePenaltyAgainstTradePartners =>
            BaseModel.WarDeclarationScorePenaltyAgainstTradePartners;

        public override float GetStrengthThresholdForNonMutualWarsToBeIgnoredToJoinKingdom(Kingdom kingdomToJoin) =>
            BaseModel.GetStrengthThresholdForNonMutualWarsToBeIgnoredToJoinKingdom(kingdomToJoin);

        public override int GetEffectiveRelationChange(Hero originalHero, Hero originalGainedRelationWith,
            int relationChange) =>
            BaseModel.GetEffectiveRelationChange(originalHero, originalGainedRelationWith, relationChange);

        public override int GetInfluenceAwardForSettlementCapturer(Settlement settlement) =>
            BaseModel.GetInfluenceAwardForSettlementCapturer(settlement);

        public override float GetHourlyInfluenceAwardForRaidingEnemyVillage(MobileParty mobileParty) =>
            BaseModel.GetHourlyInfluenceAwardForRaidingEnemyVillage(mobileParty);

        public override float GetHourlyInfluenceAwardForBesiegingEnemyFortification(MobileParty mobileParty) =>
            BaseModel.GetHourlyInfluenceAwardForBesiegingEnemyFortification(mobileParty);

        public override float GetHourlyInfluenceAwardForBeingArmyMember(MobileParty mobileParty) =>
            BaseModel.GetHourlyInfluenceAwardForBeingArmyMember(mobileParty);

        public override float GetScoreOfClanToJoinKingdom(Clan clan, Kingdom kingdom) =>
            BaseModel.GetScoreOfClanToJoinKingdom(clan, kingdom);

        public override float GetScoreOfClanToLeaveKingdom(Clan clan, Kingdom kingdom) =>
            BaseModel.GetScoreOfClanToLeaveKingdom(clan, kingdom);

        public override float GetScoreOfKingdomToGetClan(Kingdom kingdom, Clan clan) =>
            BaseModel.GetScoreOfKingdomToGetClan(kingdom, clan);

        public override float GetScoreOfKingdomToSackClan(Kingdom kingdom, Clan clan) =>
            BaseModel.GetScoreOfKingdomToSackClan(kingdom, clan);

        public override float GetScoreOfMercenaryToJoinKingdom(Clan clan, Kingdom kingdom) =>
            BaseModel.GetScoreOfMercenaryToJoinKingdom(clan, kingdom);

        public override float GetScoreOfMercenaryToLeaveKingdom(Clan clan, Kingdom kingdom) =>
            BaseModel.GetScoreOfMercenaryToLeaveKingdom(clan, kingdom);

        public override float GetScoreOfKingdomToHireMercenary(Kingdom kingdom, Clan mercenaryClan) =>
            BaseModel.GetScoreOfKingdomToHireMercenary(kingdom, mercenaryClan);

        public override float GetScoreOfKingdomToSackMercenary(Kingdom kingdom, Clan mercenaryClan) =>
            BaseModel.GetScoreOfKingdomToSackMercenary(kingdom, mercenaryClan);

        public override float GetScoreOfDeclaringPeaceForClan(IFaction factionDeclaresPeace,
            IFaction factionDeclaredPeace, Clan evaluatingClan, out TextObject reason, bool includeReason = false) =>
            BaseModel.GetScoreOfDeclaringPeaceForClan(factionDeclaresPeace, factionDeclaredPeace, evaluatingClan,
                out reason, includeReason);

        public override float GetScoreOfDeclaringPeace(IFaction factionDeclaresPeace, IFaction factionDeclaredPeace) =>
            BaseModel.GetScoreOfDeclaringPeace(factionDeclaresPeace, factionDeclaredPeace);

        public override bool IsPeaceSuitable(IFaction factionDeclaresPeace, IFaction factionDeclaredPeace) =>
            BaseModel.IsPeaceSuitable(factionDeclaresPeace, factionDeclaredPeace);

        public override float GetScoreOfDeclaringWar(IFaction factionDeclaresWar, IFaction factionDeclaredWar,
            Clan evaluatingClan, out TextObject reason, bool includeReason = false) =>
            BaseModel.GetScoreOfDeclaringWar(factionDeclaresWar, factionDeclaredWar, evaluatingClan, out reason,
                includeReason);

        public override ExplainedNumber GetWarProgressScore(IFaction factionDeclaresWar, IFaction factionDeclaredWar,
            bool includeDescriptions = false) =>
            BaseModel.GetWarProgressScore(factionDeclaresWar, factionDeclaredWar, includeDescriptions);

        public override float GetScoreOfLettingPartyGo(MobileParty party, MobileParty partyToLetGo) =>
            BaseModel.GetScoreOfLettingPartyGo(party, partyToLetGo);

        public override float GetValueOfHeroForFaction(Hero examinedHero, IFaction targetFaction,
            bool forMarriage = false) =>
            BaseModel.GetValueOfHeroForFaction(examinedHero, targetFaction, forMarriage);

        public override int GetRelationCostOfExpellingClanFromKingdom() =>
            BaseModel.GetRelationCostOfExpellingClanFromKingdom();

        public override int GetInfluenceCostOfSupportingClan() => BaseModel.GetInfluenceCostOfSupportingClan();

        public override int GetInfluenceCostOfExpellingClan(Clan proposingClan) =>
            BaseModel.GetInfluenceCostOfExpellingClan(proposingClan);

        public override int GetInfluenceCostOfProposingPeace(Clan proposingClan) =>
            BaseModel.GetInfluenceCostOfProposingPeace(proposingClan);

        public override int GetInfluenceCostOfProposingWar(Clan proposingClan) =>
            BaseModel.GetInfluenceCostOfProposingWar(proposingClan);

        public override int GetInfluenceValueOfSupportingClan() => BaseModel.GetInfluenceValueOfSupportingClan();

        public override int GetRelationValueOfSupportingClan() => BaseModel.GetRelationValueOfSupportingClan();

        public override int GetInfluenceCostOfAnnexation(Clan proposingClan) =>
            BaseModel.GetInfluenceCostOfAnnexation(proposingClan);

        public override int GetInfluenceCostOfChangingLeaderOfArmy() =>
            BaseModel.GetInfluenceCostOfChangingLeaderOfArmy();

        public override int GetInfluenceCostOfDisbandingArmy() => BaseModel.GetInfluenceCostOfDisbandingArmy();

        public override int GetRelationCostOfDisbandingArmy(bool isLeaderParty) =>
            BaseModel.GetRelationCostOfDisbandingArmy(isLeaderParty);

        public override int GetInfluenceCostOfPolicyProposalAndDisavowal(Clan proposingClan) =>
            BaseModel.GetInfluenceCostOfPolicyProposalAndDisavowal(proposingClan);

        public override int GetInfluenceCostOfAbandoningArmy() => BaseModel.GetInfluenceCostOfAbandoningArmy();

        public override int GetEffectiveRelation(Hero hero, Hero hero1) => BaseModel.GetEffectiveRelation(hero, hero1);

        public override int GetBaseRelation(Hero hero, Hero hero1) => BaseModel.GetBaseRelation(hero, hero1);

        public override void GetHeroesForEffectiveRelation(Hero hero1, Hero hero2, out Hero effectiveHero1,
            out Hero effectiveHero2) =>
            BaseModel.GetHeroesForEffectiveRelation(hero1, hero2, out effectiveHero1, out effectiveHero2);

        public override int GetRelationChangeAfterClanLeaderIsDead(Hero deadLeader, Hero relationHero) =>
            BaseModel.GetRelationChangeAfterClanLeaderIsDead(deadLeader, relationHero);

        public override int GetRelationChangeAfterVotingInSettlementOwnerPreliminaryDecision(Hero supporter,
            bool hasHeroVotedAgainstOwner) =>
            BaseModel.GetRelationChangeAfterVotingInSettlementOwnerPreliminaryDecision(supporter,
                hasHeroVotedAgainstOwner);

        public override float GetClanStrength(Clan clan) => BaseModel.GetClanStrength(clan);

        public override float GetHeroCommandingStrengthForClan(Hero hero) =>
            BaseModel.GetHeroCommandingStrengthForClan(hero);

        public override float GetHeroGoverningStrengthForClan(Hero hero) =>
            BaseModel.GetHeroGoverningStrengthForClan(hero);

        public override uint GetNotificationColor(ChatNotificationType notificationType) =>
            BaseModel.GetNotificationColor(notificationType);

        public override int GetDailyTributeToPay(Clan factionToPay, Clan factionToReceive,
            out int tributeDurationInDays) =>
            BaseModel.GetDailyTributeToPay(factionToPay, factionToReceive, out tributeDurationInDays);

        public override float GetDecisionMakingThreshold(IFaction consideringFaction) =>
            BaseModel.GetDecisionMakingThreshold(consideringFaction);

        public override float GetValueOfSettlementsForFaction(IFaction faction) =>
            BaseModel.GetValueOfSettlementsForFaction(faction);

        public override bool CanSettlementBeGifted(Settlement settlement) =>
            BaseModel.CanSettlementBeGifted(settlement);

        public override bool IsClanEligibleToBecomeRuler(Clan clan) => BaseModel.IsClanEligibleToBecomeRuler(clan);

        public override IEnumerable<BarterGroup> GetBarterGroups() => BaseModel.GetBarterGroups();

        public override int GetCharmExperienceFromRelationGain(Hero hero, float relationChange,
            ChangeRelationAction.ChangeRelationDetail detail) =>
            BaseModel.GetCharmExperienceFromRelationGain(hero, relationChange, detail);

        public override float DenarsToInfluence() => BaseModel.DenarsToInfluence();

        public override DiplomacyStance? GetShallowDiplomaticStance(IFaction faction1, IFaction faction2) =>
            BaseModel.GetShallowDiplomaticStance(faction1, faction2);
    }
}

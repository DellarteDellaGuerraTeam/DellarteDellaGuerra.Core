using DellarteDellaGuerra.Domain.Recruitment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;

namespace DellarteDellaGuerra.Integration.Recruitment
{
    /// <summary>
    /// Wraps the volunteer model chain so castle villages offer their culture's elite troop only some
    /// of the time (<see cref="CastleVillageVolunteerPolicy"/>). Everything else is passed through.
    /// </summary>
    public sealed class DadgVolunteerModel : VolunteerModel
    {
        private readonly VolunteerModel _volunteerModel;
        private readonly CastleVillageVolunteerPolicy _castleVillageVolunteerPolicy;

        public DadgVolunteerModel(VolunteerModel volunteerModel, CastleVillageVolunteerPolicy castleVillageVolunteerPolicy)
        {
            _volunteerModel = volunteerModel;
            _castleVillageVolunteerPolicy = castleVillageVolunteerPolicy;
        }

        public override int MaxVolunteerTier => _volunteerModel.MaxVolunteerTier;

        public override CharacterObject GetBasicVolunteer(Hero hero)
        {
            var volunteer = _volunteerModel.GetBasicVolunteer(hero);

            if (!IsCastleVillageNotable(hero) || volunteer != hero.Culture.EliteBasicTroop)
            {
                return volunteer;
            }

            return _castleVillageVolunteerPolicy.KeepsEliteTroop(MBRandom.RandomFloat)
                ? volunteer
                : hero.Culture.BasicTroop;
        }

        public override int MaximumIndexHeroCanRecruitFromHero(Hero buyerHero, Hero sellerHero, int useValueAsRelation = -101) =>
            _volunteerModel.MaximumIndexHeroCanRecruitFromHero(buyerHero, sellerHero, useValueAsRelation);

        public override int MaximumIndexGarrisonCanRecruitFromHero(Settlement settlement, Hero sellerHero) =>
            _volunteerModel.MaximumIndexGarrisonCanRecruitFromHero(settlement, sellerHero);

        public override float GetDailyVolunteerProductionProbability(Hero hero, int index, Settlement settlement) =>
            _volunteerModel.GetDailyVolunteerProductionProbability(hero, index, settlement);

        public override bool CanHaveRecruits(Hero hero) => _volunteerModel.CanHaveRecruits(hero);

        private static bool IsCastleVillageNotable(Hero hero) =>
            hero.IsRuralNotable && hero.CurrentSettlement?.Village?.Bound?.IsCastle == true;
    }
}

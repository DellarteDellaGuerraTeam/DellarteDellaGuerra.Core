using System.Collections.Generic;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Domain.Standing;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace Bannerlord.Affinities.GameModels;

/// <summary>
/// Lets the head of a house lead his retinue on top of his usual company. The player's retinue
/// grows with his degree, manors and retainers; a lord's only with the houses he retains, since
/// his degree and lands are already in the company the game gives him.
/// </summary>
public sealed class AffinitiesPartySizeLimitModel : PartySizeLimitModel
{
    private static readonly TextObject DegreeLabel = new("{=!}Retinue of your degree");
    private static readonly TextObject ManorsLabel = new("{=!}Tenants of your manors");
    private static readonly TextObject RetainersLabel = new("{=!}Retained houses");

    private readonly Retinue _retinue;
    private readonly DignityRoll _dignityRoll;

    public AffinitiesPartySizeLimitModel(Retinue retinue, DignityRoll dignityRoll)
    {
        _retinue = retinue;
        _dignityRoll = dignityRoll;
    }

    public override int MinimumNumberOfVillagersAtVillagerParty => BaseModel.MinimumNumberOfVillagersAtVillagerParty;

    public override ExplainedNumber GetPartyMemberSizeLimit(PartyBase party, bool isCurrentlyAtSea, bool includeDescriptions = false)
    {
        ExplainedNumber limit = BaseModel.GetPartyMemberSizeLimit(party, isCurrentlyAtSea, includeDescriptions);
        Clan? clan = party.LeaderHero?.Clan;

        if (clan is null || clan.Leader != party.LeaderHero || party.MobileParty?.IsLordParty != true)
        {
            return limit;
        }

        if (clan == Clan.PlayerClan)
        {
            limit.Add(_retinue.MenForDegree(_dignityRoll.Of(clan.StringId)), DegreeLabel);
            limit.Add(_retinue.MenFromManors(clan.StringId), ManorsLabel);
        }

        limit.Add(_retinue.MenFromRetainers(clan.StringId), RetainersLabel);

        return limit;
    }

    public override ExplainedNumber GetPartyPrisonerSizeLimit(PartyBase party, bool includeDescriptions = false) =>
        BaseModel.GetPartyPrisonerSizeLimit(party, includeDescriptions);

    public override ExplainedNumber CalculateGarrisonPartySizeLimit(Settlement settlement, bool includeDescriptions = false) =>
        BaseModel.CalculateGarrisonPartySizeLimit(settlement, includeDescriptions);

    public override int GetClanTierPartySizeEffectForHero(Hero hero) => BaseModel.GetClanTierPartySizeEffectForHero(hero);

    public override int GetNextClanTierPartySizeEffectChangeForHero(Hero hero) =>
        BaseModel.GetNextClanTierPartySizeEffectChangeForHero(hero);

    public override int GetAssumedPartySizeForLordParty(Hero leaderHero, IFaction partyMapFaction, Clan actualClan) =>
        BaseModel.GetAssumedPartySizeForLordParty(leaderHero, partyMapFaction, actualClan);

    public override int GetIdealVillagerPartySize(Village village) => BaseModel.GetIdealVillagerPartySize(village);

    public override TroopRoster FindAppropriateInitialRosterForMobileParty(MobileParty party, PartyTemplateObject partyTemplate) =>
        BaseModel.FindAppropriateInitialRosterForMobileParty(party, partyTemplate);

    public override List<Ship> FindAppropriateInitialShipsForMobileParty(MobileParty party, PartyTemplateObject partyTemplate) =>
        BaseModel.FindAppropriateInitialShipsForMobileParty(party, partyTemplate);
}

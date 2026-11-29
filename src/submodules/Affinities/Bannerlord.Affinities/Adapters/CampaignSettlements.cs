using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Estates.Port;
using Bannerlord.Affinities.Domain.Jurisdiction.Port;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;

namespace Bannerlord.Affinities.Adapters;

/// <summary>Reads the game's settlements: who lords over them, their state and what they yield.</summary>
public sealed class CampaignSettlements : ISeats, IVillageState, ISettlementRevenue
{
    private readonly CampaignLookup _campaignLookup;

    public CampaignSettlements(CampaignLookup campaignLookup)
    {
        _campaignLookup = campaignLookup;
    }

    public string? LordClanOf(string settlementId) => _campaignLookup.Settlement(settlementId)?.OwnerClan?.StringId;

    public bool IsRavaged(string villageId)
    {
        Village? village = _campaignLookup.Settlement(villageId)?.Village;

        return village is not null
               && (village.VillageState == Village.VillageStates.BeingRaided
                   || village.VillageState == Village.VillageStates.Looted);
    }

    public int DailyTaxOf(string settlementId)
    {
        Settlement? settlement = _campaignLookup.Settlement(settlementId);

        if (settlement?.OwnerClan is null)
        {
            return 0;
        }

        if (settlement.IsTown)
        {
            return (int)Campaign.Current.Models.SettlementTaxModel.CalculateTownTax(settlement.Town).ResultNumber;
        }

        return settlement.IsVillage
            ? Campaign.Current.Models.ClanFinanceModel.CalculateVillageIncome(settlement.OwnerClan, settlement.Village)
            : 0;
    }
}

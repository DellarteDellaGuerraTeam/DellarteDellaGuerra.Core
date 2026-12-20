using Bannerlord.Affinities.Domain.Duties.Port;

namespace Bannerlord.Affinities.Adapters;

/// <summary>
/// Puts gold into a town's or castle's building reserve, the same reserve its owner fills from the
/// town management screen to speed the works in hand; the game spends it day by day.
/// </summary>
public sealed class CampaignWorks : ISettlementWorks
{
    private readonly CampaignLookup _campaignLookup;

    public CampaignWorks(CampaignLookup campaignLookup)
    {
        _campaignLookup = campaignLookup;
    }

    public void FundRepairs(string settlementId, int amount)
    {
        TaleWorlds.CampaignSystem.Settlements.Town? town = _campaignLookup.Settlement(settlementId)?.Town;

        if (town is null || amount <= 0)
        {
            return;
        }

        town.BoostBuildingProcess += amount;
    }
}

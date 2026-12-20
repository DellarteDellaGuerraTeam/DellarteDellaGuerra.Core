using Bannerlord.Affinities.Domain.Duties.Port;

namespace Bannerlord.Affinities.Adapters;

/// <summary>Whether a settlement is under siege, as the game says; a settlement it does not know is not.</summary>
public sealed class CampaignSieges : ISieges
{
    private readonly CampaignLookup _campaignLookup;

    public CampaignSieges(CampaignLookup campaignLookup)
    {
        _campaignLookup = campaignLookup;
    }

    public bool IsBesieged(string settlementId) => _campaignLookup.Settlement(settlementId)?.IsUnderSiege ?? false;
}

using Bannerlord.Affinities.Domain.Duties.Port;
using TaleWorlds.CampaignSystem.Settlements;

namespace Bannerlord.Affinities.Adapters;

/// <summary>
/// Whether a settlement is under siege, and whether a village is being raided or lies looted (a
/// looted village opens the game's own looted menu, where no duty can be done), as the game says.
/// A settlement it does not know is neither.
/// </summary>
public sealed class CampaignSieges : ISieges
{
    private readonly CampaignLookup _campaignLookup;

    public CampaignSieges(CampaignLookup campaignLookup)
    {
        _campaignLookup = campaignLookup;
    }

    public bool IsBesieged(string settlementId) => _campaignLookup.Settlement(settlementId)?.IsUnderSiege ?? false;

    public bool IsRaided(string settlementId) =>
        _campaignLookup.Settlement(settlementId)?.Village?.VillageState is Village.VillageStates.BeingRaided or Village.VillageStates.Looted;
}

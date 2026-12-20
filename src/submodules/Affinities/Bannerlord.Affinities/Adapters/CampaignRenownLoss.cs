using System;
using Bannerlord.Affinities.Domain.Quarrels.Port;
using TaleWorlds.CampaignSystem;

namespace Bannerlord.Affinities.Adapters;

/// <summary>
/// Takes renown from a house. The game's own way of changing renown only adds, so the house's
/// renown is set lower directly; it never goes below nothing, and the house keeps its tier, as the
/// game never lowers a tier.
/// </summary>
public sealed class CampaignRenownLoss : IRenownLoss
{
    private readonly CampaignLookup _campaignLookup;

    public CampaignRenownLoss(CampaignLookup campaignLookup)
    {
        _campaignLookup = campaignLookup;
    }

    public void Lose(string clanId, float renown)
    {
        Clan? clan = _campaignLookup.Clan(clanId);

        if (clan is null || renown <= 0f)
        {
            return;
        }

        clan.Renown = Math.Max(0f, clan.Renown - renown);
    }
}

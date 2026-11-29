using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Spi;
using TaleWorlds.CampaignSystem;

namespace Bannerlord.Affinities.Adapters;

/// <summary>
/// Two houses are hostile when their realms are at war, or when the host says they are enemies in
/// a private war. A patron that is no clan, such as a bishop's see, is at war with nobody.
/// </summary>
public sealed class CampaignHostilities : IHostilities
{
    private readonly CampaignLookup _campaignLookup;
    private readonly HostPrivateHostilities _hostPrivateHostilities;

    public CampaignHostilities(CampaignLookup campaignLookup, HostPrivateHostilities hostPrivateHostilities)
    {
        _campaignLookup = campaignLookup;
        _hostPrivateHostilities = hostPrivateHostilities;
    }

    public bool AreHostile(string clanId, string otherClanId)
    {
        Clan? clan = _campaignLookup.Clan(clanId);
        Clan? otherClan = _campaignLookup.Clan(otherClanId);

        if (clan is null || otherClan is null || clan == otherClan)
        {
            return false;
        }

        if (clan.MapFaction != otherClan.MapFaction && FactionManager.IsAtWarAgainstFaction(clan.MapFaction, otherClan.MapFaction))
        {
            return true;
        }

        return _hostPrivateHostilities.AreEnemies(clanId, otherClanId);
    }
}

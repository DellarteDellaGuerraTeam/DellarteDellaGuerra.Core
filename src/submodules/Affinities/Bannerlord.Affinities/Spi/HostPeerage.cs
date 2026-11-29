using System.Linq;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Common.Port;
using TaleWorlds.CampaignSystem;

namespace Bannerlord.Affinities.Spi;

/// <summary>
/// The peerage of each house, from the host's titles when it supplies them. Without a host a
/// ruling house is a king's, a house with a town an earl's, and a house with a castle a baron's.
/// </summary>
public sealed class HostPeerage : IPeerage
{
    private IPeerage? _peerage;

    public void Set(IPeerage peerage) => _peerage = peerage;

    public Dignity? PeerageOf(string clanId)
    {
        if (_peerage is not null)
        {
            return _peerage.PeerageOf(clanId);
        }

        Clan? clan = Campaign.Current?.CampaignObjectManager.Find<Clan>(clanId);

        if (clan is null)
        {
            return null;
        }

        if (clan.Kingdom?.RulingClan == clan)
        {
            return Dignity.King;
        }

        if (clan.Settlements.Any(settlement => settlement.IsTown))
        {
            return Dignity.Earl;
        }

        return clan.Settlements.Any(settlement => settlement.IsCastle) ? Dignity.Baron : null;
    }
}

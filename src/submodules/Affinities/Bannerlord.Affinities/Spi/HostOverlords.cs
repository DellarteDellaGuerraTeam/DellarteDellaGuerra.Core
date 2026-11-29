using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Retaining.Port;
using TaleWorlds.CampaignSystem;

namespace Bannerlord.Affinities.Spi;

/// <summary>
/// The house each house looks to, from the host's feudal map when it supplies one. Without a host
/// every house of a realm looks to its ruling house.
/// </summary>
public sealed class HostOverlords : IOverlords
{
    private IOverlords? _overlords;

    public void Set(IOverlords overlords) => _overlords = overlords;

    public IReadOnlyList<string> GetHouses()
    {
        if (_overlords is not null)
        {
            return _overlords.GetHouses();
        }

        return Clan.All
            .Where(clan => !clan.IsEliminated && clan.Kingdom is not null && !clan.IsUnderMercenaryService)
            .Select(clan => clan.StringId)
            .ToList();
    }

    public string? OverlordOf(string clanId)
    {
        if (_overlords is not null)
        {
            return _overlords.OverlordOf(clanId);
        }

        Clan? clan = Campaign.Current?.CampaignObjectManager.Find<Clan>(clanId);
        Clan? rulingClan = clan?.Kingdom?.RulingClan;

        return rulingClan is null || rulingClan == clan ? null : rulingClan.StringId;
    }
}

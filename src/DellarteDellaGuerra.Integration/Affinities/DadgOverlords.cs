using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Retaining.Port;
using Bannerlord.PrivateWars.Domain.Port;
using TaleWorlds.CampaignSystem;

namespace DellarteDellaGuerra.Integration.Affinities;

/// <summary>
/// The houses of the realms and the house each looks to by feudal allegiance. It reads the feudal
/// hierarchy alone, never the affinities laid over it, so the affinities are seeded from tenure
/// and not from themselves.
/// </summary>
public sealed class DadgOverlords : IOverlords
{
    private readonly ISuzerainProvider _feudalHierarchy;

    public DadgOverlords(ISuzerainProvider feudalHierarchy)
    {
        _feudalHierarchy = feudalHierarchy;
    }

    public IReadOnlyList<string> GetHouses() =>
        Clan.All
            .Where(clan => !clan.IsEliminated && clan.Kingdom is not null && !clan.IsUnderMercenaryService)
            .Select(clan => clan.StringId)
            .ToList();

    public string? OverlordOf(string clanId) => _feudalHierarchy.GetSuzerain(clanId);
}

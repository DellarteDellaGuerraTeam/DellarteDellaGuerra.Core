using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;

namespace DellarteDellaGuerra.Integration.Affinities;

/// <summary>Reads the houses of the realms and their towns and castles off the game's clans.</summary>
public sealed class CampaignHouseSeats : IHouseSeats
{
    public IReadOnlyList<string> GetHouses() =>
        Clan.All
            .Where(clan => !clan.IsEliminated && clan.Kingdom is not null && !clan.IsUnderMercenaryService)
            .Select(clan => clan.StringId)
            .ToList();

    public int SeatCountOf(string clanId) =>
        Clan.All.FirstOrDefault(clan => clan.StringId == clanId)?.Fiefs.Count ?? 0;
}

using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Standing.Port;
using DellarteDellaGuerra.Domain.Titles;

namespace DellarteDellaGuerra.Integration.Affinities;

/// <summary>
/// DADG's lesser gentry: the houses of the realms that hold no title and no town or castle. They
/// open a campaign as esquire's houses, below the knights and the peers. The affinities module
/// asks once, when a campaign begins, so a house that loses its lands later is not brought down.
/// </summary>
public sealed class DadgLesserGentry : ILesserGentry
{
    private readonly SuzeraintyPolicy _suzeraintyPolicy;
    private readonly IHouseSeats _houseSeats;

    public DadgLesserGentry(SuzeraintyPolicy suzeraintyPolicy, IHouseSeats houseSeats)
    {
        _suzeraintyPolicy = suzeraintyPolicy;
        _houseSeats = houseSeats;
    }

    public IReadOnlyList<string> GetEsquireHouses() =>
        _houseSeats.GetHouses()
            .Where(clanId => _suzeraintyPolicy.GetPrimaryTitle(clanId) is null && _houseSeats.SeatCountOf(clanId) == 0)
            .ToList();
}

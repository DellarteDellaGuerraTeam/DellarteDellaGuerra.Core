using System.Collections.Generic;

namespace DellarteDellaGuerra.Integration.Affinities;

/// <summary>What the campaign knows of the houses of the realms: which they are, and how many towns and castles each holds.</summary>
public interface IHouseSeats
{
    /// <summary>The houses that belong to a realm and are not hired swords.</summary>
    IReadOnlyList<string> GetHouses();

    /// <summary>The number of towns and castles the house holds today.</summary>
    int SeatCountOf(string clanId);
}

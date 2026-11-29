using System.Collections.Generic;

namespace Bannerlord.Affinities.Domain.Retaining.Port;

/// <summary>
/// The host's feudal map: the houses of the realm, and the house each one naturally looks to. It
/// seeds the affinities a campaign starts with.
/// </summary>
public interface IOverlords
{
    IReadOnlyList<string> GetHouses();
    string? OverlordOf(string clanId);
}

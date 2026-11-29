using System.Collections.Generic;

namespace Bannerlord.Affinities.Domain.Service.Port;

/// <summary>
/// The credit a hero has with each patron, from 0 to 100. It is earned by deeds and spent on
/// rewards: a dubbing, an office, a manor, a promise.
/// </summary>
public interface IFavourLedger
{
    int FavourWith(string heroId, string patronId);
    void Set(string heroId, string patronId, int favour);

    /// <summary>The patrons the hero has any credit with.</summary>
    IReadOnlyList<string> PatronsOf(string heroId);
}

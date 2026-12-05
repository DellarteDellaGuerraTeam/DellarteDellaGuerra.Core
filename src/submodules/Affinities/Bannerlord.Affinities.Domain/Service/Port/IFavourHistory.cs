using System.Collections.Generic;

namespace Bannerlord.Affinities.Domain.Service.Port;

/// <summary>The changes of favour remembered, so a player can read why his favour rose or fell.</summary>
public interface IFavourHistory
{
    void Record(FavourChange change);

    /// <summary>The hero's remembered changes, newest first.</summary>
    IReadOnlyList<FavourChange> ChangesOf(string heroId);
}

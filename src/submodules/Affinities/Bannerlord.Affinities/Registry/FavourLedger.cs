using System.Collections.Generic;
using Bannerlord.Affinities.Domain.Service.Port;

namespace Bannerlord.Affinities.Registry;

/// <summary>Each hero's favour with each patron.</summary>
public sealed class FavourLedger : IFavourLedger, ISavedState
{
    private readonly PairTally _pairTally;

    public FavourLedger(SaveLine saveLine)
    {
        _pairTally = new PairTally(saveLine);
    }

    public string Key => "AffinitiesFavour";

    public int FavourWith(string heroId, string patronId) => _pairTally.Get(heroId, patronId);

    public void Set(string heroId, string patronId, int favour) => _pairTally.Set(heroId, patronId, favour);

    public IReadOnlyList<string> PatronsOf(string heroId) => _pairTally.SecondIdsOf(heroId);

    public List<string> Write() => _pairTally.Write();

    public void Read(List<string> lines) => _pairTally.Read(lines);
}

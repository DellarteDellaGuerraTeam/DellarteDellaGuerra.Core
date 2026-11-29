using System.Collections.Generic;
using Bannerlord.Affinities.Domain.Retaining.Port;

namespace Bannerlord.Affinities.Registry;

/// <summary>Each lord's name for good lordship.</summary>
public sealed class GoodLordshipLedger : IGoodLordshipLedger, ISavedState
{
    private readonly SingleTally _singleTally;

    public GoodLordshipLedger(SaveLine saveLine)
    {
        _singleTally = new SingleTally(saveLine);
    }

    public string Key => "AffinitiesGoodLordship";

    public int? Find(string lordClanId) => _singleTally.Find(lordClanId);

    public void Set(string lordClanId, int score) => _singleTally.Set(lordClanId, score);

    public List<string> Write() => _singleTally.Write();

    public void Read(List<string> lines) => _singleTally.Read(lines);
}

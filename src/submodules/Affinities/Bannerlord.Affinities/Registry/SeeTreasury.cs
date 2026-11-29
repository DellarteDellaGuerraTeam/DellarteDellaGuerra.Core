using System.Collections.Generic;
using Bannerlord.Affinities.Domain.Jurisdiction.Port;

namespace Bannerlord.Affinities.Registry;

/// <summary>The gold each bishop's see has gathered.</summary>
public sealed class SeeTreasury : ISeeTreasury, ISavedState
{
    private readonly SingleTally _singleTally;

    public SeeTreasury(SaveLine saveLine)
    {
        _singleTally = new SingleTally(saveLine);
    }

    public string Key => "AffinitiesSeeTreasuries";

    public int BalanceOf(string seeId) => _singleTally.Find(seeId) ?? 0;

    public void Deposit(string seeId, int amount) => _singleTally.Set(seeId, BalanceOf(seeId) + amount);

    public List<string> Write() => _singleTally.Write();

    public void Read(List<string> lines) => _singleTally.Read(lines);
}

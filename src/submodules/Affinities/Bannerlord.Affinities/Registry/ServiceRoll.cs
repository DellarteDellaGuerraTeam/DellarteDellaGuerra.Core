using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Service.Port;

namespace Bannerlord.Affinities.Registry;

/// <summary>The days each hero has soldiered for each house.</summary>
public sealed class ServiceRoll : IServiceRoll, ISavedState
{
    private readonly PairTally _pairTally;

    public ServiceRoll(SaveLine saveLine)
    {
        _pairTally = new PairTally(saveLine);
    }

    public string Key => "AffinitiesServiceRoll";

    public int DaysServed(string heroId, string lordClanId) => _pairTally.Get(heroId, lordClanId);

    public int TotalDaysServed(string heroId) =>
        _pairTally.SecondIdsOf(heroId).Sum(lordClanId => DaysServed(heroId, lordClanId));

    public void AddDay(string heroId, string lordClanId) =>
        _pairTally.Set(heroId, lordClanId, DaysServed(heroId, lordClanId) + 1);

    public List<string> Write() => _pairTally.Write();

    public void Read(List<string> lines) => _pairTally.Read(lines);
}

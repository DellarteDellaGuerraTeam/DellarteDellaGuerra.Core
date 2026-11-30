using System.Linq;
using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Patronage.Port;
using Bannerlord.Affinities.Domain.Retaining;

namespace Bannerlord.Affinities.Domain.Patronage;

/// <summary>
/// A lord's open promise of a barony holds a house to him. While its head holds the word of the
/// lord it serves today, the house does not leave him, neither for a lord with a better name nor
/// because his own has sunk. A word kept, broken or void holds nobody.
/// </summary>
public sealed class PromiseBond
{
    private readonly IPromiseRepository _promiseRepository;
    private readonly IHouseholds _households;
    private readonly Affinity _affinity;

    public PromiseBond(IPromiseRepository promiseRepository, IHouseholds households, Affinity affinity)
    {
        _promiseRepository = promiseRepository;
        _households = households;
        _affinity = affinity;
    }

    public bool Holds(string retainerClanId)
    {
        string? lordClanId = _affinity.LordOf(retainerClanId);
        string? headId = _households.HeadOf(retainerClanId);

        if (lordClanId is null || headId is null)
        {
            return false;
        }

        return _promiseRepository.GetAll().Any(promise =>
            promise.Status == PromiseStatus.Open && promise.HeroId == headId && promise.PatronClanId == lordClanId);
    }
}

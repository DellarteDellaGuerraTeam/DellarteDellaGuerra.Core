using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Patronage.Port;

namespace Bannerlord.Affinities.Domain.Patronage;

/// <summary>
/// A lord gives only a barony of his own realm. A promise whose barony now lies in another realm,
/// as when its seat has passed to a house abroad or the word was given before this rule, could
/// never be kept: it is void, with nobody judged and no claim left, and the house it held is free.
/// </summary>
public sealed class VoidForeignPromisesUseCase
{
    private readonly IPromiseRepository _promiseRepository;
    private readonly BaronyRealm _baronyRealm;

    public VoidForeignPromisesUseCase(IPromiseRepository promiseRepository, BaronyRealm baronyRealm)
    {
        _promiseRepository = promiseRepository;
        _baronyRealm = baronyRealm;
    }

    /// <summary>Returns the promises as voided.</summary>
    public IReadOnlyList<Promise> Execute()
    {
        var voided = new List<Promise>();

        foreach (Promise promise in _promiseRepository.GetAll().ToArray())
        {
            if (promise.Status != PromiseStatus.Open || _baronyRealm.LiesInRealmOf(promise.TitleId, promise.PatronClanId))
            {
                continue;
            }

            Promise outcome = promise with { Status = PromiseStatus.Void };
            _promiseRepository.Save(outcome);
            voided.Add(outcome);
        }

        return voided;
    }
}

using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Patronage.Port;

namespace Bannerlord.Affinities.Domain.Patronage;

/// <summary>
/// An open promise lapses when the house it was made to can no longer take the barony: the
/// promised man is dead with no heir holding the word, the house has fallen, or it has sworn
/// itself to another realm. The lord could do nothing to keep such a word, so it is void, with
/// nobody judged and no claim left, and the lord's barony is free to promise again.
/// </summary>
public sealed class VoidLapsedPromisesUseCase
{
    private readonly IPromiseRepository _promiseRepository;
    private readonly PromisedHouse _promisedHouse;

    public VoidLapsedPromisesUseCase(IPromiseRepository promiseRepository, PromisedHouse promisedHouse)
    {
        _promiseRepository = promiseRepository;
        _promisedHouse = promisedHouse;
    }

    /// <summary>Returns the promises as voided.</summary>
    public IReadOnlyList<Promise> Execute()
    {
        var voided = new List<Promise>();

        foreach (Promise promise in _promiseRepository.GetAll().ToArray())
        {
            if (promise.Status != PromiseStatus.Open || _promisedHouse.CanTake(promise))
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

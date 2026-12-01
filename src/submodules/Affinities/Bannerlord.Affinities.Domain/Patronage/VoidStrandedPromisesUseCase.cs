using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Patronage.Port;

namespace Bannerlord.Affinities.Domain.Patronage;

/// <summary>
/// A private war can end with no victor and no peace declared, as when one of its lords goes
/// over to another realm. A promise made on a war that is no longer fought is void, as after a
/// white peace: nobody won, so nobody has anything to give, and nobody is judged.
/// </summary>
public sealed class VoidStrandedPromisesUseCase
{
    private readonly IPromiseRepository _promiseRepository;
    private readonly IFeuds _feuds;

    public VoidStrandedPromisesUseCase(IPromiseRepository promiseRepository, IFeuds feuds)
    {
        _promiseRepository = promiseRepository;
        _feuds = feuds;
    }

    /// <summary>Returns the promises as voided.</summary>
    public IReadOnlyList<Promise> Execute()
    {
        var voided = new List<Promise>();

        foreach (Promise promise in _promiseRepository.GetAll().ToArray())
        {
            if (promise.Status != PromiseStatus.Open || _feuds.IsWaged(promise.WarId))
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

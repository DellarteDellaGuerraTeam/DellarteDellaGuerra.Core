using System.Linq;
using Bannerlord.Affinities.Domain.Patronage.Port;

namespace Bannerlord.Affinities.Domain.Patronage;

/// <summary>
/// A lord's promise is made to the head of a house, and it follows the headship. When a new head
/// takes the house, the open promise the old head held is his: the barony is still owed to the
/// house, and the lord's one barony is not left promised to a dead man.
/// </summary>
public sealed class PassOnPromisesUseCase
{
    private readonly IPromiseRepository _promiseRepository;

    public PassOnPromisesUseCase(IPromiseRepository promiseRepository)
    {
        _promiseRepository = promiseRepository;
    }

    /// <summary>Returns how many promises passed to the new head.</summary>
    public int Execute(string formerHeadId, string newHeadId)
    {
        Promise[] held = _promiseRepository.GetAll()
            .Where(promise => promise.Status == PromiseStatus.Open && promise.HeroId == formerHeadId)
            .ToArray();

        foreach (Promise promise in held)
        {
            _promiseRepository.Save(promise with { HeroId = newHeadId });
        }

        return held.Length;
    }
}

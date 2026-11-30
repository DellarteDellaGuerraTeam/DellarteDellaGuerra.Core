using System.Linq;
using Bannerlord.Affinities.Domain.Patronage.Port;
using Bannerlord.Affinities.Domain.Retaining;

namespace Bannerlord.Affinities.Domain.Patronage;

public enum BreakWordResult
{
    Broken,
    NoWordGiven
}

/// <summary>
/// A lord takes back the word he gave a house before the war is over. The promise is broken, the
/// house is left a claim to the barony, and he is thought the worse of as any lord who breaks his
/// word. His word holds the house to him no longer.
/// </summary>
public sealed class BreakWordUseCase
{
    private readonly IPromiseRepository _promiseRepository;
    private readonly IBaronies _baronies;
    private readonly GoodLordship _goodLordship;

    public BreakWordUseCase(IPromiseRepository promiseRepository, IBaronies baronies, GoodLordship goodLordship)
    {
        _promiseRepository = promiseRepository;
        _baronies = baronies;
        _goodLordship = goodLordship;
    }

    public BreakWordResult Execute(string patronClanId, string retainerClanId)
    {
        Promise? promise = _promiseRepository.GetAll().FirstOrDefault(each =>
            each.Status == PromiseStatus.Open && each.PatronClanId == patronClanId && each.ClanId == retainerClanId);

        if (promise is null)
        {
            return BreakWordResult.NoWordGiven;
        }

        _promiseRepository.Save(promise with { Status = PromiseStatus.Broken });
        _baronies.GrantPromiseClaim(promise.TitleId, promise.ClanId, promise.HeroId);
        _goodLordship.Judge(patronClanId, LordshipEvent.PromiseBroken);

        return BreakWordResult.Broken;
    }
}

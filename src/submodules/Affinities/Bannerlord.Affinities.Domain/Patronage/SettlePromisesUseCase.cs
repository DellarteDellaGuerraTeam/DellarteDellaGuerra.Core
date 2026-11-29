using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Patronage.Port;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Domain.Standing;

namespace Bannerlord.Affinities.Domain.Patronage;

/// <summary>
/// A private war ended, so the promises made on it fall due. A patron who lost has nothing to
/// give. A patron who won keeps his word if he is a good enough lord and the barony can be
/// granted; otherwise he breaks it, and the hero is left with a claim.
/// </summary>
public sealed class SettlePromisesUseCase
{
    private readonly IPromiseRepository _promiseRepository;
    private readonly IBaronies _baronies;
    private readonly GoodLordship _goodLordship;
    private readonly StandingLadder _standingLadder;
    private readonly PatronageRules _patronageRules;

    public SettlePromisesUseCase(
        IPromiseRepository promiseRepository,
        IBaronies baronies,
        GoodLordship goodLordship,
        StandingLadder standingLadder,
        PatronageRules patronageRules)
    {
        _promiseRepository = promiseRepository;
        _baronies = baronies;
        _goodLordship = goodLordship;
        _standingLadder = standingLadder;
        _patronageRules = patronageRules;
    }

    /// <summary>
    /// Settles every open promise made on the war. The winners are the houses of the winning
    /// side, and nobody when the war ended in a white peace. Returns the promises as settled.
    /// </summary>
    public IReadOnlyList<Promise> Execute(string warId, IReadOnlyCollection<string> winnerClanIds, float day)
    {
        var settled = new List<Promise>();

        foreach (Promise promise in _promiseRepository.GetAll().ToArray())
        {
            if (promise.WarId != warId || promise.Status != PromiseStatus.Open)
            {
                continue;
            }

            Promise outcome = promise with { Status = Settle(promise, winnerClanIds, day) };
            _promiseRepository.Save(outcome);
            settled.Add(outcome);
        }

        return settled;
    }

    private PromiseStatus Settle(Promise promise, IReadOnlyCollection<string> winnerClanIds, float day)
    {
        if (!winnerClanIds.Contains(promise.PatronClanId))
        {
            return PromiseStatus.Void;
        }

        bool keepsFaith = _goodLordship.ScoreOf(promise.PatronClanId) >= _patronageRules.GoodLordshipToKeepPromise;

        if (keepsFaith && _baronies.Grant(promise.TitleId, promise.HeroId, day))
        {
            _goodLordship.Judge(promise.PatronClanId, LordshipEvent.PromiseKept);
            _standingLadder.Raise(promise.HeroId, Dignity.Baron, day);

            return PromiseStatus.Kept;
        }

        _baronies.GrantPromiseClaim(promise.TitleId, promise.ClanId, promise.HeroId);
        _goodLordship.Judge(promise.PatronClanId, LordshipEvent.PromiseBroken);

        return PromiseStatus.Broken;
    }
}

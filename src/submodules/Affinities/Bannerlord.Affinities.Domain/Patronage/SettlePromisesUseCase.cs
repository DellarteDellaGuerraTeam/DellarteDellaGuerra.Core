using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Patronage.Port;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Domain.Standing;

namespace Bannerlord.Affinities.Domain.Patronage;

/// <summary>
/// A private war ended, so the promises made on it fall due. A patron who lost has nothing to
/// give. Nor has a patron who won when the barony is not his to give: the promised house cannot
/// take it (its man is dead, it has fallen, or it is sworn to another realm), its seat lies outside
/// the patron's realm, or its seat is neither the patron's own nor still held by a house he beat.
/// Such a promise is
/// void, with nobody judged and no claim left, for the patron did nothing to fail it. A patron
/// who won and can give the barony keeps his word if he is a good enough lord and the barony is
/// granted; otherwise he breaks it, and the hero is left with a claim. One house can be left out
/// of the judgement of its name, the player's: a lord who keeps his own counsel could have taken
/// his word back before the war ended, so a word he let stand is kept whenever the barony can be
/// granted.
/// </summary>
public sealed class SettlePromisesUseCase
{
    private readonly IPromiseRepository _promiseRepository;
    private readonly IBaronies _baronies;
    private readonly PromisedHouse _promisedHouse;
    private readonly GoodLordship _goodLordship;
    private readonly StandingLadder _standingLadder;
    private readonly BaronyRealm _baronyRealm;
    private readonly PatronageRules _patronageRules;

    public SettlePromisesUseCase(
        IPromiseRepository promiseRepository,
        IBaronies baronies,
        PromisedHouse promisedHouse,
        GoodLordship goodLordship,
        StandingLadder standingLadder,
        BaronyRealm baronyRealm,
        PatronageRules patronageRules)
    {
        _promiseRepository = promiseRepository;
        _baronies = baronies;
        _promisedHouse = promisedHouse;
        _goodLordship = goodLordship;
        _standingLadder = standingLadder;
        _baronyRealm = baronyRealm;
        _patronageRules = patronageRules;
    }

    /// <summary>
    /// Settles every open promise made on the war. The winners are the houses of the winning
    /// side, and nobody when the war ended in a white peace. The losers are the houses that were
    /// beaten; when they are not told, who holds a barony's seat is asked only for the realm it
    /// lies in. Returns the promises as settled.
    /// </summary>
    public IReadOnlyList<Promise> Execute(
        string warId,
        IReadOnlyCollection<string> winnerClanIds,
        float day,
        string? exemptClanId,
        IReadOnlyCollection<string>? loserClanIds = null)
    {
        var settled = new List<Promise>();

        foreach (Promise promise in _promiseRepository.GetAll().ToArray())
        {
            if (promise.WarId != warId || promise.Status != PromiseStatus.Open)
            {
                continue;
            }

            PromiseStatus status = Settle(promise, winnerClanIds, loserClanIds, day, exemptClanId);
            Promise outcome = promise with { Status = status };
            _promiseRepository.Save(outcome);
            settled.Add(outcome);
        }

        return settled;
    }

    private PromiseStatus Settle(
        Promise promise,
        IReadOnlyCollection<string> winnerClanIds,
        IReadOnlyCollection<string>? loserClanIds,
        float day,
        string? exemptClanId)
    {
        if (!winnerClanIds.Contains(promise.PatronClanId) || !IsHisToGive(promise, loserClanIds))
        {
            return PromiseStatus.Void;
        }

        bool keepsFaith = promise.PatronClanId == exemptClanId
                          || _goodLordship.ScoreOf(promise.PatronClanId) >= _patronageRules.GoodLordshipToKeepPromise;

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

    private bool IsHisToGive(Promise promise, IReadOnlyCollection<string>? loserClanIds)
    {
        if (!_promisedHouse.CanTake(promise) || !_baronyRealm.LiesInRealmOf(promise.TitleId, promise.PatronClanId))
        {
            return false;
        }

        if (loserClanIds is null)
        {
            return true;
        }

        string? holderClanId = _baronies.SeatHolderOf(promise.TitleId);

        return holderClanId is not null
               && (holderClanId == promise.PatronClanId || loserClanIds.Contains(holderClanId));
    }
}

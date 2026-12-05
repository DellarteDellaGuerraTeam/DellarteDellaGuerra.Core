using System.Linq;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Patronage.Port;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Domain.Service;
using Bannerlord.Affinities.Domain.Service.Port;
using Bannerlord.Affinities.Domain.Standing;

namespace Bannerlord.Affinities.Domain.Patronage;

public enum PromiseResult
{
    Promised,
    NotAKnight,
    NotRetained,
    FavourTooLow,
    AlreadyPromised,
    NothingToPromise
}

/// <summary>
/// A lord at private war promises a knight of his affinity a barony from the enemy's lands,
/// should the war be won.
/// </summary>
public sealed class MakePromiseUseCase
{
    private readonly IPromiseRepository _promiseRepository;
    private readonly IBaronies _baronies;
    private readonly IFavourLedger _favourLedger;
    private readonly FavourBook _favourBook;
    private readonly StandingLadder _standingLadder;
    private readonly Affinity _affinity;
    private readonly PatronageRules _patronageRules;

    public MakePromiseUseCase(
        IPromiseRepository promiseRepository,
        IBaronies baronies,
        IFavourLedger favourLedger,
        FavourBook favourBook,
        StandingLadder standingLadder,
        Affinity affinity,
        PatronageRules patronageRules)
    {
        _promiseRepository = promiseRepository;
        _baronies = baronies;
        _favourLedger = favourLedger;
        _favourBook = favourBook;
        _standingLadder = standingLadder;
        _affinity = affinity;
        _patronageRules = patronageRules;
    }

    public PromiseResult Execute(
        string heroId, string clanId, string patronClanId, string enemyClanId, string warId, float day)
    {
        if (_standingLadder.RankOf(heroId) != Dignity.Knight)
        {
            return PromiseResult.NotAKnight;
        }

        if (_affinity.LordOf(clanId) != patronClanId)
        {
            return PromiseResult.NotRetained;
        }

        int favour = _favourLedger.FavourWith(heroId, patronClanId);

        if (favour < _patronageRules.FavourForPromise)
        {
            return PromiseResult.FavourTooLow;
        }

        if (_promiseRepository.GetAll().Any(promise =>
                promise.HeroId == heroId && promise.Status == PromiseStatus.Open))
        {
            return PromiseResult.AlreadyPromised;
        }

        string? titleId = _baronies.FindPromisable(patronClanId, enemyClanId);

        if (titleId is null)
        {
            return PromiseResult.NothingToPromise;
        }

        _promiseRepository.Save(new Promise(
            warId + ":" + heroId, patronClanId, heroId, clanId, titleId, warId, day));
        _favourBook.Move(heroId, patronClanId, favour - _patronageRules.FavourSpentOnPromise, FavourCause.Promise, day);

        return PromiseResult.Promised;
    }
}

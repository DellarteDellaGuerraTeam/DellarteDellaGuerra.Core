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
    NothingToPromise,
    OutsideHisRealm,

    /// <summary>The enemy holds only the title his house is known by, which is never promised.</summary>
    OnlyHouseTitle
}

/// <summary>
/// A lord at private war promises a knight of his affinity a barony from the enemy's lands,
/// should the war be won. He promises only a barony of his own realm, for his man is to hold it
/// of him and stay his man; an enemy's barony abroad is refused before favour is weighed.
/// </summary>
public sealed class MakePromiseUseCase
{
    private readonly IPromiseRepository _promiseRepository;
    private readonly IBaronies _baronies;
    private readonly IFavourLedger _favourLedger;
    private readonly FavourBook _favourBook;
    private readonly StandingLadder _standingLadder;
    private readonly Affinity _affinity;
    private readonly BaronyRealm _baronyRealm;
    private readonly PatronageRules _patronageRules;

    public MakePromiseUseCase(
        IPromiseRepository promiseRepository,
        IBaronies baronies,
        IFavourLedger favourLedger,
        FavourBook favourBook,
        StandingLadder standingLadder,
        Affinity affinity,
        BaronyRealm baronyRealm,
        PatronageRules patronageRules)
    {
        _promiseRepository = promiseRepository;
        _baronies = baronies;
        _favourLedger = favourLedger;
        _favourBook = favourBook;
        _standingLadder = standingLadder;
        _affinity = affinity;
        _baronyRealm = baronyRealm;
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

        string? titleId = _baronies.FindPromisable(patronClanId, enemyClanId);

        if (titleId is not null && !_baronyRealm.LiesInRealmOf(titleId, patronClanId))
        {
            return PromiseResult.OutsideHisRealm;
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

        if (titleId is null)
        {
            return _baronies.HoldsOnlyHouseTitle(enemyClanId) ? PromiseResult.OnlyHouseTitle : PromiseResult.NothingToPromise;
        }

        _promiseRepository.Save(new Promise(
            warId + ":" + heroId, patronClanId, heroId, clanId, titleId, warId, day));
        _favourBook.Move(heroId, patronClanId, favour - _patronageRules.FavourSpentOnPromise, FavourCause.Promise, day);

        return PromiseResult.Promised;
    }
}

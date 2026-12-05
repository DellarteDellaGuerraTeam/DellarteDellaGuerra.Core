using System.Linq;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Service;
using Bannerlord.Affinities.Domain.Service.Port;

namespace Bannerlord.Affinities.Domain.Standing;

public enum DubbingResult
{
    Dubbed,
    NotAnEsquire,
    LordNotAKnight,
    FavourTooLow,
    NoRecentVictory
}

/// <summary>
/// A lord dubs an esquire who stands high in his favour and lately won a battle at his side. The
/// battle is one in which a house of the map was beaten: a skirmish with bandits earns favour and
/// no knighthood. Only a knight makes a knight: the lord's house must be a knight's or greater.
/// </summary>
public sealed class DubKnightUseCase
{
    private readonly StandingLadder _standingLadder;
    private readonly DignityRoll _dignityRoll;
    private readonly IFavourLedger _favourLedger;
    private readonly FavourBook _favourBook;
    private readonly IDeedLog _deedLog;
    private readonly StandingRules _standingRules;

    public DubKnightUseCase(
        StandingLadder standingLadder,
        DignityRoll dignityRoll,
        IFavourLedger favourLedger,
        FavourBook favourBook,
        IDeedLog deedLog,
        StandingRules standingRules)
    {
        _standingLadder = standingLadder;
        _dignityRoll = dignityRoll;
        _favourLedger = favourLedger;
        _favourBook = favourBook;
        _deedLog = deedLog;
        _standingRules = standingRules;
    }

    public DubbingResult Execute(string heroId, string lordClanId, float day)
    {
        DubbingResult? refusal = Refusal(heroId, lordClanId, day);

        if (refusal is not null)
        {
            return refusal.Value;
        }

        int favour = _favourLedger.FavourWith(heroId, lordClanId);
        _favourBook.Move(heroId, lordClanId, favour - _standingRules.FavourSpentOnDubbing, FavourCause.Knighthood, day);
        _standingLadder.Raise(heroId, Dignity.Knight, day);

        return DubbingResult.Dubbed;
    }

    /// <summary>Why the lord would not dub the hero today, or null when he would.</summary>
    public DubbingResult? Refusal(string heroId, string lordClanId, float day)
    {
        if (_standingLadder.RankOf(heroId) != Dignity.Esquire)
        {
            return DubbingResult.NotAnEsquire;
        }

        if (!MakesKnights(lordClanId))
        {
            return DubbingResult.LordNotAKnight;
        }

        int favour = _favourLedger.FavourWith(heroId, lordClanId);

        if (favour < _standingRules.FavourForDubbing)
        {
            return DubbingResult.FavourTooLow;
        }

        bool wonLately = _deedLog.DeedsOf(heroId).Any(deed =>
            deed.PatronId == lordClanId
            && deed.Kind == DeedKind.BattleWon
            && day - deed.Day <= _standingRules.DubbingBattleWindowDays);

        return wonLately ? null : DubbingResult.NoRecentVictory;
    }

    /// <summary>Whether the house is a knight's or greater, and so could dub anyone at all.</summary>
    public bool MakesKnights(string lordClanId) => _dignityRoll.Of(lordClanId) >= Dignity.Knight;
}

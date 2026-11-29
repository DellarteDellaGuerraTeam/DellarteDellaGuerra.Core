using System.Linq;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Service;
using Bannerlord.Affinities.Domain.Service.Port;

namespace Bannerlord.Affinities.Domain.Standing;

public enum DubbingResult
{
    Dubbed,
    NotAnEsquire,
    FavourTooLow,
    NoRecentVictory
}

/// <summary>
/// A lord dubs an esquire who stands high in his favour and lately won a battle at his side.
/// </summary>
public sealed class DubKnightUseCase
{
    private readonly StandingLadder _standingLadder;
    private readonly IFavourLedger _favourLedger;
    private readonly IDeedLog _deedLog;
    private readonly StandingRules _standingRules;

    public DubKnightUseCase(
        StandingLadder standingLadder,
        IFavourLedger favourLedger,
        IDeedLog deedLog,
        StandingRules standingRules)
    {
        _standingLadder = standingLadder;
        _favourLedger = favourLedger;
        _deedLog = deedLog;
        _standingRules = standingRules;
    }

    public DubbingResult Execute(string heroId, string lordClanId, float day)
    {
        if (_standingLadder.RankOf(heroId) != Dignity.Esquire)
        {
            return DubbingResult.NotAnEsquire;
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

        if (!wonLately)
        {
            return DubbingResult.NoRecentVictory;
        }

        _favourLedger.Set(heroId, lordClanId, favour - _standingRules.FavourSpentOnDubbing);
        _standingLadder.Raise(heroId, Dignity.Knight, day);

        return DubbingResult.Dubbed;
    }
}

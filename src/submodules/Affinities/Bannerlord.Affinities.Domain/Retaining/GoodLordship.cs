using System;
using Bannerlord.Affinities.Domain.Retaining.Port;

namespace Bannerlord.Affinities.Domain.Retaining;

public enum LordshipEvent
{
    BattleWon,
    BattleLost,
    WarWon,
    WarLost,
    PromiseKept,
    PromiseBroken,
    RetainerRewarded,
    RetainerDismissed,
    Captured,
    SeatWon,
    SeatLost,
    OfficeTakenBack,
    FeesUnpaid
}

/// <summary>
/// A lord's name for good lordship: it rises when he wins, takes a seat and rewards his men, and
/// falls when he loses, is taken prisoner, breaks his word, takes back an office he gave or leaves
/// his retainers' fees unpaid.
/// </summary>
public sealed class GoodLordship
{
    private readonly IGoodLordshipLedger _goodLordshipLedger;
    private readonly RetainingRules _retainingRules;

    public GoodLordship(IGoodLordshipLedger goodLordshipLedger, RetainingRules retainingRules)
    {
        _goodLordshipLedger = goodLordshipLedger;
        _retainingRules = retainingRules;
    }

    /// <summary>The best name a lord can have.</summary>
    public int HighestScore => 100;

    public int ScoreOf(string lordClanId) =>
        _goodLordshipLedger.Find(lordClanId) ?? _retainingRules.StartingGoodLordship;

    /// <summary>Returns the lord's score after the event.</summary>
    public int Judge(string lordClanId, LordshipEvent lordshipEvent) => Shift(lordClanId, ChangeFor(lordshipEvent));

    /// <summary>Moves the lord's score by the given points, within 0 and 100, and returns it.</summary>
    public int Shift(string lordClanId, int points)
    {
        int score = Math.Max(0, Math.Min(HighestScore, ScoreOf(lordClanId) + points));
        _goodLordshipLedger.Set(lordClanId, score);

        return score;
    }

    private int ChangeFor(LordshipEvent lordshipEvent) =>
        lordshipEvent == LordshipEvent.BattleWon ? 2 :
        lordshipEvent == LordshipEvent.BattleLost ? -2 :
        lordshipEvent == LordshipEvent.WarWon ? 10 :
        lordshipEvent == LordshipEvent.WarLost ? -10 :
        lordshipEvent == LordshipEvent.PromiseKept ? 5 :
        lordshipEvent == LordshipEvent.PromiseBroken ? -15 :
        lordshipEvent == LordshipEvent.RetainerRewarded ? 3 :
        lordshipEvent == LordshipEvent.RetainerDismissed ? -5 :
        lordshipEvent == LordshipEvent.Captured ? -5 :
        lordshipEvent == LordshipEvent.SeatWon ? 4 :
        lordshipEvent == LordshipEvent.SeatLost ? -4 :
        lordshipEvent == LordshipEvent.OfficeTakenBack ? -_retainingRules.OfficeTakenBackCost :
        lordshipEvent == LordshipEvent.FeesUnpaid ? -_retainingRules.FeesUnpaidCost :
        0;
}

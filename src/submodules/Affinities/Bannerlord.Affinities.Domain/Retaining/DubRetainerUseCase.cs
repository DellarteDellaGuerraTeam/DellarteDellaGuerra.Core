using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Retaining.Port;
using Bannerlord.Affinities.Domain.Standing;

namespace Bannerlord.Affinities.Domain.Retaining;

public enum DubRetainerResult
{
    Dubbed,
    NotRetained,
    NotAnEsquiresHouse,
    LordNotAKnight,
    NoRecentVictory
}

/// <summary>
/// A lord dubs the head of an esquire's house of his livery that lately won a battle at his side.
/// The head becomes a knight, and the lord is thought a better lord for rewarding his man. The
/// fee of the house follows its new degree at the weekly review. No favour is asked: favour is
/// what the player earns with a lord, and a house of the map has none to show.
/// </summary>
public sealed class DubRetainerUseCase
{
    private readonly Affinity _affinity;
    private readonly DignityRoll _dignityRoll;
    private readonly IHouseholds _households;
    private readonly IVictoryRoll _victoryRoll;
    private readonly StandingLadder _standingLadder;
    private readonly GoodLordship _goodLordship;
    private readonly StandingRules _standingRules;

    public DubRetainerUseCase(
        Affinity affinity,
        DignityRoll dignityRoll,
        IHouseholds households,
        IVictoryRoll victoryRoll,
        StandingLadder standingLadder,
        GoodLordship goodLordship,
        StandingRules standingRules)
    {
        _affinity = affinity;
        _dignityRoll = dignityRoll;
        _households = households;
        _victoryRoll = victoryRoll;
        _standingLadder = standingLadder;
        _goodLordship = goodLordship;
        _standingRules = standingRules;
    }

    public DubRetainerResult Execute(string lordClanId, string retainerClanId, float day)
    {
        DubRetainerResult? refusal = Refusal(lordClanId, retainerClanId, day);

        if (refusal is not null)
        {
            return refusal.Value;
        }

        // An esquire's house has a head: a house without one reads as a knight's.
        _standingLadder.Raise(_households.HeadOf(retainerClanId)!, Dignity.Knight, day);
        _goodLordship.Judge(lordClanId, LordshipEvent.RetainerRewarded);

        return DubRetainerResult.Dubbed;
    }

    /// <summary>Why the lord cannot dub the head of the house today, or null when he can.</summary>
    public DubRetainerResult? Refusal(string lordClanId, string retainerClanId, float day)
    {
        if (_affinity.LordOf(retainerClanId) != lordClanId)
        {
            return DubRetainerResult.NotRetained;
        }

        if (_dignityRoll.Of(retainerClanId) != Dignity.Esquire)
        {
            return DubRetainerResult.NotAnEsquiresHouse;
        }

        if (_dignityRoll.Of(lordClanId) < Dignity.Knight)
        {
            return DubRetainerResult.LordNotAKnight;
        }

        SharedVictory? victory = _victoryRoll.Find(retainerClanId);
        bool wonLately = victory is not null
                         && victory.LordClanId == lordClanId
                         && day - victory.Day <= _standingRules.DubbingBattleWindowDays;

        return wonLately ? null : DubRetainerResult.NoRecentVictory;
    }
}

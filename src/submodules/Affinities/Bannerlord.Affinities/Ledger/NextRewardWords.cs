using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Patronage;
using Bannerlord.Affinities.Domain.Standing;

namespace Bannerlord.Affinities.Ledger;

/// <summary>
/// What the player's own lord would do for him next, as his row on the Service page says it. An
/// esquire hears of knighthood. A knight hears of the promise of a barony and of a manor, both
/// when both are open to him. Any other man, a baron or greater above all, is past the promise:
/// he hears of a manor and of the offices in his lord's gift.
/// </summary>
public sealed class NextRewardWords
{
    private readonly PatronageRules _patronageRules;
    private readonly StandingRules _standingRules;

    public NextRewardWords(PatronageRules patronageRules, StandingRules standingRules)
    {
        _patronageRules = patronageRules;
        _standingRules = standingRules;
    }

    public string For(Dignity rank, int favour, bool wouldDubNow)
    {
        if (wouldDubNow)
        {
            return "Would dub you now: you won a battle at his side against another lord's men.";
        }

        if (rank == Dignity.Esquire)
        {
            return favour >= _standingRules.FavourForDubbing
                ? "Would dub you after a battle won at his side against another lord's men."
                : "At " + _standingRules.FavourForDubbing
                        + " favour he would dub you after a battle won at his side against another lord's men.";
        }

        return _patronageRules.PromiseIsAheadOf(rank) ? ForAKnight(favour) : ForAnyOther(favour);
    }

    private string ForAKnight(int favour)
    {
        if (favour >= _patronageRules.FavourForManor)
        {
            return "Would hear a petition for a manor, or promise you a barony in his feud.";
        }

        if (favour >= _patronageRules.FavourForPromise)
        {
            return "Would promise you a barony in his feud. At " + _patronageRules.FavourForManor + " he would grant a manor.";
        }

        return "At " + _patronageRules.FavourForPromise + " favour he would promise you a barony in his feud, at "
               + _patronageRules.FavourForManor + " grant a manor.";
    }

    private string ForAnyOther(int favour)
    {
        string manor = favour >= _patronageRules.FavourForManor
            ? "Would hear a petition for a manor."
            : "At " + _patronageRules.FavourForManor + " favour he would grant a manor.";

        return manor + " Favour also opens the offices in his gift.";
    }
}

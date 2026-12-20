using Bannerlord.Affinities.Domain.Quarrels.Port;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Domain.Talk;
using Bannerlord.Affinities.Domain.Talk.Port;

namespace Bannerlord.Affinities.Domain.Quarrels;

/// <summary>
/// What every end of a quarrel shares. The quarrel is struck from the roll and its messengers go.
/// When somebody won, the lord who took the winner's part is thought the better lord for it and
/// the lord who took the loser's the worse; a side that went to law alone has no lord to judge, and
/// the player's own name moves only by what he chose. The talk of the shire hears who won; a
/// love-day is talked of as a love-day; a quarrel dropped is not talked of. When the quarrel was
/// over the player's holding, its withheld income is settled: paid to him unless he lost.
/// </summary>
public sealed class QuarrelEnding
{
    private readonly IQuarrelRoll _quarrelRoll;
    private readonly MessengerPost _messengerPost;
    private readonly GoodLordship _goodLordship;
    private readonly IRumourMill _rumourMill;
    private readonly WithheldIncome _withheldIncome;
    private readonly QuarrelRules _quarrelRules;

    public QuarrelEnding(
        IQuarrelRoll quarrelRoll,
        MessengerPost messengerPost,
        GoodLordship goodLordship,
        IRumourMill rumourMill,
        WithheldIncome withheldIncome,
        QuarrelRules quarrelRules)
    {
        _quarrelRoll = quarrelRoll;
        _messengerPost = messengerPost;
        _goodLordship = goodLordship;
        _rumourMill = rumourMill;
        _withheldIncome = withheldIncome;
        _quarrelRules = quarrelRules;
    }

    /// <summary>
    /// Ends the quarrel with a winner; the first house wins when firstWins. The scales say which
    /// lord took each side's part.
    /// </summary>
    public QuarrelEnd Won(Quarrel quarrel, QuarrelEndKind kind, bool firstWins, QuarrelScales scales, string? playerClanId, float day)
    {
        string winnerId = firstWins ? quarrel.FirstHouseId : quarrel.SecondHouseId;
        string loserId = quarrel.OtherThan(winnerId);
        Strike(quarrel);

        Judge(firstWins ? scales.FirstLordId : scales.SecondLordId, _quarrelRules.WinnerLordship, playerClanId);
        Judge(firstWins ? scales.SecondLordId : scales.FirstLordId, _quarrelRules.LoserLordship, playerClanId);
        _rumourMill.Spread(RumourKind.QuarrelSettled, day, winnerId, loserId, quarrel.PlaceId, quarrel.ThingId);

        return new QuarrelEnd(quarrel, kind, winnerId, loserId, _withheldIncome.Settle(quarrel, !firstWins, day));
    }

    public QuarrelEnd LoveDay(Quarrel quarrel, float day)
    {
        Strike(quarrel);
        _rumourMill.Spread(RumourKind.QuarrelLoveDay, day, quarrel.FirstHouseId, quarrel.SecondHouseId, quarrel.PlaceId, quarrel.ThingId);

        return new QuarrelEnd(quarrel, QuarrelEndKind.LoveDay, null, null);
    }

    /// <summary>Ends the quarrel with nobody the loser; what was withheld from the player's holding is paid back.</summary>
    public QuarrelEnd Dropped(Quarrel quarrel, float day)
    {
        Strike(quarrel);

        return new QuarrelEnd(quarrel, QuarrelEndKind.Dropped, null, null, _withheldIncome.Settle(quarrel, false, day));
    }

    private void Strike(Quarrel quarrel)
    {
        _quarrelRoll.Remove(quarrel.Id);
        _messengerPost.DismissAbout(quarrel.Id);
    }

    private void Judge(string? lordId, int points, string? playerClanId)
    {
        if (lordId is null || lordId == playerClanId)
        {
            return;
        }

        _goodLordship.Shift(lordId, points);
    }
}

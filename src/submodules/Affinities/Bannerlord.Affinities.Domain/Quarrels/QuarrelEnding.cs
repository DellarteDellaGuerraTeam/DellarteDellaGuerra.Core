using Bannerlord.Affinities.Domain.Quarrels.Port;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Domain.Talk;
using Bannerlord.Affinities.Domain.Talk.Port;

namespace Bannerlord.Affinities.Domain.Quarrels;

/// <summary>
/// What every end of a quarrel shares. The quarrel is struck from the roll and its messengers go.
/// When somebody won, the winner's lord is thought the better lord for it and the loser's the
/// worse (a house of no livery has no lord to judge; the player's own name moves only by what he
/// chose), and the talk of the shire hears who won; a love-day is talked of as a love-day; a
/// quarrel dropped is not talked of.
/// </summary>
public sealed class QuarrelEnding
{
    private readonly IQuarrelRoll _quarrelRoll;
    private readonly MessengerPost _messengerPost;
    private readonly Affinity _affinity;
    private readonly GoodLordship _goodLordship;
    private readonly IRumourMill _rumourMill;
    private readonly QuarrelRules _quarrelRules;

    public QuarrelEnding(
        IQuarrelRoll quarrelRoll,
        MessengerPost messengerPost,
        Affinity affinity,
        GoodLordship goodLordship,
        IRumourMill rumourMill,
        QuarrelRules quarrelRules)
    {
        _quarrelRoll = quarrelRoll;
        _messengerPost = messengerPost;
        _affinity = affinity;
        _goodLordship = goodLordship;
        _rumourMill = rumourMill;
        _quarrelRules = quarrelRules;
    }

    /// <summary>Ends the quarrel with a winner; the first house wins when firstWins.</summary>
    public QuarrelEnd Won(Quarrel quarrel, QuarrelEndKind kind, bool firstWins, string? playerClanId, float day)
    {
        string winnerId = firstWins ? quarrel.FirstHouseId : quarrel.SecondHouseId;
        string loserId = quarrel.OtherThan(winnerId);
        Strike(quarrel);

        Judge(_affinity.LordOf(winnerId), _quarrelRules.WinnerLordship, playerClanId);
        Judge(_affinity.LordOf(loserId), _quarrelRules.LoserLordship, playerClanId);
        _rumourMill.Spread(RumourKind.QuarrelSettled, day, winnerId, loserId, quarrel.PlaceId, quarrel.ThingId);

        return new QuarrelEnd(quarrel, kind, winnerId, loserId);
    }

    public QuarrelEnd LoveDay(Quarrel quarrel, float day)
    {
        Strike(quarrel);
        _rumourMill.Spread(RumourKind.QuarrelLoveDay, day, quarrel.FirstHouseId, quarrel.SecondHouseId, quarrel.PlaceId, quarrel.ThingId);

        return new QuarrelEnd(quarrel, QuarrelEndKind.LoveDay, null, null);
    }

    public QuarrelEnd Dropped(Quarrel quarrel)
    {
        Strike(quarrel);

        return new QuarrelEnd(quarrel, QuarrelEndKind.Dropped, null, null);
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

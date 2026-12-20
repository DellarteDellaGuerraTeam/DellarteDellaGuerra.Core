using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Domain.Standing;
using Bannerlord.Affinities.Domain.Talk;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// "What manner of lord is he?", asked of the speaker's own lord, or of the speaker when he has
/// none. When that lord is the player, as it is for the player's own retainer, the question and
/// the answer are put to the player's face.
/// </summary>
public sealed class MannerQuestion
{
    private readonly CampaignLookup _campaignLookup;
    private readonly TalkAddress _talkAddress;
    private readonly Affinity _affinity;
    private readonly GoodLordship _goodLordship;
    private readonly ReputeBands _reputeBands;
    private readonly Suitors _suitors;
    private readonly DignityRoll _dignityRoll;
    private readonly RetainingRules _retainingRules;
    private readonly LordshipWords _lordshipWords;
    private readonly Pronouns _pronouns;
    private readonly Names _names;

    public MannerQuestion(
        CampaignLookup campaignLookup,
        TalkAddress talkAddress,
        Affinity affinity,
        GoodLordship goodLordship,
        ReputeBands reputeBands,
        Suitors suitors,
        DignityRoll dignityRoll,
        RetainingRules retainingRules,
        LordshipWords lordshipWords,
        Pronouns pronouns,
        Names names)
    {
        _campaignLookup = campaignLookup;
        _talkAddress = talkAddress;
        _affinity = affinity;
        _goodLordship = goodLordship;
        _reputeBands = reputeBands;
        _suitors = suitors;
        _dignityRoll = dignityRoll;
        _retainingRules = retainingRules;
        _lordshipWords = lordshipWords;
        _pronouns = pronouns;
        _names = names;
    }

    /// <summary>The question as the player puts it.</summary>
    public string Line(string clanId) =>
        _affinity.LordOf(clanId) is not { } lordClanId ? "What manner of lord are you?" :
        lordClanId == _campaignLookup.PlayerClanId ? "What do men say of me as a lord?" :
        "What manner of lord is " + _names.Patron(lordClanId) + "?";

    public string Answer(string clanId)
    {
        string lordClanId = _affinity.LordOf(clanId) ?? clanId;
        string? playerClanId = _campaignLookup.PlayerClanId;
        Dignity playerRank = playerClanId is null ? Dignity.Commoner : _dignityRoll.Of(playerClanId);
        var facts = new LordshipFacts(
            lordClanId == clanId ? null : _names.Patron(lordClanId),
            _reputeBands.Of(_goodLordship.ScoreOf(lordClanId)),
            _suitors.HasRoom(lordClanId),
            playerRank >= Dignity.Gentleman ? _retainingRules.AnnualFeeFor(playerRank) : null,
            AboutYou: lordClanId == playerClanId);
        bool lordIsFemale = lordClanId != clanId && _campaignLookup.Clan(lordClanId)?.Leader?.IsFemale == true;

        return _talkAddress.To(_pronouns.For(lordIsFemale, _lordshipWords.Answer(facts)), clanId);
    }
}

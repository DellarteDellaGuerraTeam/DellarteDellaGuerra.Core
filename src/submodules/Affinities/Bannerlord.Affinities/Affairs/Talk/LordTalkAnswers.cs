using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Domain.Retaining.Port;
using Bannerlord.Affinities.Domain.Standing;
using Bannerlord.Affinities.Domain.Talk;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// What any lord of a house answers the player who asks about him: whose livery he wears and what
/// he holds, what manner of lord his lord is (or he himself, when he has none), who rules the
/// shire they stand in, whether there is a place going, and the news. Each answer hails the player.
/// </summary>
public sealed class LordTalkAnswers
{
    private readonly CampaignLookup _campaignLookup;
    private readonly Whereabouts _whereabouts;
    private readonly TalkAddress _talkAddress;
    private readonly HouseFactsReader _houseFactsReader;
    private readonly HouseWords _houseWords;
    private readonly Affinity _affinity;
    private readonly GoodLordship _goodLordship;
    private readonly ReputeBands _reputeBands;
    private readonly Suitors _suitors;
    private readonly DignityRoll _dignityRoll;
    private readonly RetainingRules _retainingRules;
    private readonly LordshipWords _lordshipWords;
    private readonly ShireFactsReader _shireFactsReader;
    private readonly ShireWords _shireWords;
    private readonly PlacesGoing _placesGoing;
    private readonly OpeningWords _openingWords;
    private readonly ServiceAffairs _serviceAffairs;
    private readonly TalkNews _talkNews;
    private readonly IRealms _realms;
    private readonly Pronouns _pronouns;
    private readonly Names _names;

    public LordTalkAnswers(
        CampaignLookup campaignLookup,
        Whereabouts whereabouts,
        TalkAddress talkAddress,
        HouseFactsReader houseFactsReader,
        HouseWords houseWords,
        Affinity affinity,
        GoodLordship goodLordship,
        ReputeBands reputeBands,
        Suitors suitors,
        DignityRoll dignityRoll,
        RetainingRules retainingRules,
        LordshipWords lordshipWords,
        ShireFactsReader shireFactsReader,
        ShireWords shireWords,
        PlacesGoing placesGoing,
        OpeningWords openingWords,
        ServiceAffairs serviceAffairs,
        TalkNews talkNews,
        IRealms realms,
        Pronouns pronouns,
        Names names)
    {
        _campaignLookup = campaignLookup;
        _whereabouts = whereabouts;
        _talkAddress = talkAddress;
        _houseFactsReader = houseFactsReader;
        _houseWords = houseWords;
        _affinity = affinity;
        _goodLordship = goodLordship;
        _reputeBands = reputeBands;
        _suitors = suitors;
        _dignityRoll = dignityRoll;
        _retainingRules = retainingRules;
        _lordshipWords = lordshipWords;
        _shireFactsReader = shireFactsReader;
        _shireWords = shireWords;
        _placesGoing = placesGoing;
        _openingWords = openingWords;
        _serviceAffairs = serviceAffairs;
        _talkNews = talkNews;
        _realms = realms;
        _pronouns = pronouns;
        _names = names;
    }

    /// <summary>The lord the second question asks about: the speaker's own lord, or the speaker when he has none.</summary>
    public string LordAskedAbout(string clanId) => _affinity.LordOf(clanId) ?? clanId;

    /// <summary>The second question as the player puts it.</summary>
    public string MannerQuestion(string clanId) =>
        _affinity.LordOf(clanId) is { } lordClanId
            ? "What manner of lord is " + _names.Patron(lordClanId) + "?"
            : "What manner of lord are you?";

    public string House(string clanId) =>
        _talkAddress.To(_houseWords.Answer(_houseFactsReader.Read(clanId, _campaignLookup.PlayerClanId)), clanId);

    public string Manner(string clanId)
    {
        string lordClanId = LordAskedAbout(clanId);
        Dignity playerRank = _campaignLookup.PlayerClanId is { } playerClanId ? _dignityRoll.Of(playerClanId) : Dignity.Commoner;
        var facts = new LordshipFacts(
            lordClanId == clanId ? null : _names.Patron(lordClanId),
            _reputeBands.Of(_goodLordship.ScoreOf(lordClanId)),
            _suitors.HasRoom(lordClanId),
            playerRank >= Dignity.Gentleman ? _retainingRules.AnnualFeeFor(playerRank) : null);
        bool lordIsFemale = lordClanId != clanId && _campaignLookup.Clan(lordClanId)?.Leader?.IsFemale == true;

        return _talkAddress.To(_pronouns.For(lordIsFemale, _lordshipWords.Answer(facts)), clanId);
    }

    public string Shire(string clanId) =>
        _talkAddress.To(_shireWords.Answer(_shireFactsReader.Read(_whereabouts.ShireOfPlayer()?.Id)), clanId);

    public string Places(string clanId)
    {
        string? playerClanId = _campaignLookup.PlayerClanId;
        string? playerHeroId = _campaignLookup.PlayerHeroId;

        if (playerClanId is null || playerHeroId is null)
        {
            return _talkAddress.To(_openingWords.Answer(System.Array.Empty<Opening>(), clanId, 0), clanId);
        }

        bool wouldEnlist = _serviceAffairs.Current is null && _serviceAffairs.MaySoldier;
        var openings = _placesGoing.Told(clanId, playerHeroId, playerClanId, _whereabouts.ShireOfPlayer()?.Id, wouldEnlist);

        return _talkAddress.To(_openingWords.Answer(openings, clanId, _serviceAffairs.FavourWith(clanId)), clanId);
    }

    /// <summary>The newest news of his realm the player has not heard, his shire first. Told is heard, unless only looked at.</summary>
    public string News(string clanId, bool hear) =>
        _talkAddress.To(_talkNews.OfTheRealm(_realms.RealmOf(clanId), _whereabouts.ShireOfPlayer()?.Id, hear), clanId);
}

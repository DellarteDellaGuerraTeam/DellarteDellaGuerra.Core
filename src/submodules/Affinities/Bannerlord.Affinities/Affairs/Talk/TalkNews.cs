using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Domain.Talk;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// Tells the player the next piece of news he has not heard, in words, or that there is none. A
/// rumour told is remembered as heard; one only looked at, as the console does, is not.
/// </summary>
public sealed class TalkNews
{
    private readonly CampaignLookup _campaignLookup;
    private readonly NewsOfTheRealm _newsOfTheRealm;
    private readonly RumourWords _rumourWords;

    public TalkNews(CampaignLookup campaignLookup, NewsOfTheRealm newsOfTheRealm, RumourWords rumourWords)
    {
        _campaignLookup = campaignLookup;
        _newsOfTheRealm = newsOfTheRealm;
        _rumourWords = rumourWords;
    }

    public string NothingNew => "I have heard nothing new.";

    public string OfTheRealm(string? realmId, string? shireId, bool hear) =>
        Told(_newsOfTheRealm.OfTheRealm(realmId, shireId, _campaignLookup.PlayerClanId), hear);

    public string OfTheShire(string? shireId, bool hear) =>
        Told(_newsOfTheRealm.OfTheShire(shireId, _campaignLookup.PlayerClanId), hear);

    private string Told(Rumour? rumour, bool hear)
    {
        if (rumour is null)
        {
            return NothingNew;
        }

        if (hear)
        {
            _newsOfTheRealm.Hear(rumour);
        }

        return _rumourWords.Sentence(rumour);
    }
}

using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Domain.Retaining.Port;

namespace Bannerlord.Affinities.Affairs;

/// <summary>"What news of the affinities?": the newest news of the lord's realm the player has not heard, the shire first.</summary>
public sealed class NewsQuestion
{
    private readonly Whereabouts _whereabouts;
    private readonly TalkAddress _talkAddress;
    private readonly TalkNews _talkNews;
    private readonly IRealms _realms;

    public NewsQuestion(Whereabouts whereabouts, TalkAddress talkAddress, TalkNews talkNews, IRealms realms)
    {
        _whereabouts = whereabouts;
        _talkAddress = talkAddress;
        _talkNews = talkNews;
        _realms = realms;
    }

    public string Line => "What news of the affinities?";

    /// <summary>Told is heard, unless only looked at, as the console does.</summary>
    public string Answer(string clanId, bool hear) =>
        _talkAddress.To(_talkNews.OfTheRealm(_realms.RealmOf(clanId), _whereabouts.ShireOfPlayer()?.Id, hear), clanId);
}

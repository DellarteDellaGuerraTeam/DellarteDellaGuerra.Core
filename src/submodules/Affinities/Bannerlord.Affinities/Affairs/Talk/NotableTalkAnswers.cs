using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Domain.Jurisdiction;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// What a village headman or a town notable answers about the place he lives in: whose land it is,
/// and the news of its shire.
/// </summary>
public sealed class NotableTalkAnswers
{
    private readonly CampaignLookup _campaignLookup;
    private readonly ShireMap _shireMap;
    private readonly LandFactsReader _landFactsReader;
    private readonly LandWords _landWords;
    private readonly TalkNews _talkNews;

    public NotableTalkAnswers(
        CampaignLookup campaignLookup, ShireMap shireMap, LandFactsReader landFactsReader, LandWords landWords, TalkNews talkNews)
    {
        _campaignLookup = campaignLookup;
        _shireMap = shireMap;
        _landFactsReader = landFactsReader;
        _landWords = landWords;
        _talkNews = talkNews;
    }

    public string Land(string settlementId) =>
        _landWords.Answer(_landFactsReader.Read(settlementId, _campaignLookup.PlayerClanId));

    public string News(string settlementId, bool hear) =>
        _talkNews.OfTheShire(_shireMap.ShireOf(settlementId)?.Id, hear);
}

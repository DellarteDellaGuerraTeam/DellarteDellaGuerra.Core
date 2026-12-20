using Bannerlord.Affinities.Adapters;

namespace Bannerlord.Affinities.Affairs;

/// <summary>"Who rules this shire?", of the shire the player stands in; his own house is spoken of to his face.</summary>
public sealed class ShireQuestion
{
    private readonly Whereabouts _whereabouts;
    private readonly TalkAddress _talkAddress;
    private readonly ShireFactsReader _shireFactsReader;
    private readonly ShireWords _shireWords;
    private readonly CampaignLookup _campaignLookup;

    public ShireQuestion(
        Whereabouts whereabouts, TalkAddress talkAddress, ShireFactsReader shireFactsReader, ShireWords shireWords,
        CampaignLookup campaignLookup)
    {
        _whereabouts = whereabouts;
        _talkAddress = talkAddress;
        _shireFactsReader = shireFactsReader;
        _shireWords = shireWords;
        _campaignLookup = campaignLookup;
    }

    public string Line => "Who rules this shire?";

    public string Answer(string clanId) =>
        _talkAddress.To(
            _shireWords.Answer(_shireFactsReader.Read(_whereabouts.ShireOfPlayer()?.Id, _campaignLookup.PlayerClanId)), clanId);
}

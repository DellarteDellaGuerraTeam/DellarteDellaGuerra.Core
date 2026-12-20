using Bannerlord.Affinities.Adapters;

namespace Bannerlord.Affinities.Affairs;

/// <summary>"Who rules this shire?", of the shire the player stands in.</summary>
public sealed class ShireQuestion
{
    private readonly Whereabouts _whereabouts;
    private readonly TalkAddress _talkAddress;
    private readonly ShireFactsReader _shireFactsReader;
    private readonly ShireWords _shireWords;

    public ShireQuestion(Whereabouts whereabouts, TalkAddress talkAddress, ShireFactsReader shireFactsReader, ShireWords shireWords)
    {
        _whereabouts = whereabouts;
        _talkAddress = talkAddress;
        _shireFactsReader = shireFactsReader;
        _shireWords = shireWords;
    }

    public string Line => "Who rules this shire?";

    public string Answer(string clanId) =>
        _talkAddress.To(_shireWords.Answer(_shireFactsReader.Read(_whereabouts.ShireOfPlayer()?.Id)), clanId);
}

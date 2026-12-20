using Bannerlord.Affinities.Domain.Quarrels;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// The player's own lord in talk about a quarrel over the player's holding: the line the player
/// says, "My lord, I ask your maintenance against Clinton over Hall manor at Stoneleigh.", and the
/// lord's answer, which grants it or says why not.
/// </summary>
public sealed class QuarrelTalkWords
{
    private readonly Names _names;
    private readonly QuarrelWords _quarrelWords;
    private readonly AddressWords _addressWords;

    public QuarrelTalkWords(Names names, QuarrelWords quarrelWords, AddressWords addressWords)
    {
        _names = names;
        _quarrelWords = quarrelWords;
        _addressWords = addressWords;
    }

    public string AskLine(Quarrel quarrel, bool lordIsFemale) =>
        "I ask your maintenance, " + _addressWords.Lordly(lordIsFemale) + ", against " + _names.Patron(quarrel.SecondHouseId)
        + " over " + _quarrelWords.Thing(quarrel) + ".";

    public string LordAnswers(QuarrelOutcome outcome) =>
        outcome.Refusal == QuarrelRefusal.TooLittleFavour ? "You ask much of me, and have not earned so much yet." :
        outcome.Refusal is not null ? "That is no quarrel of mine to take up." :
        outcome.End?.WinnerId == outcome.End?.Quarrel.FirstHouseId ? "Then my weight goes with yours, and the matter is ended in your favour." :
        "My weight went with yours, but the other side had the better of it. We will not forget it.";
}

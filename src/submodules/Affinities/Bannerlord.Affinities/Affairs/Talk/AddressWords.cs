using Bannerlord.Affinities.Domain.Common;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// How the module's own lines hail someone, the one place for it. A lord or a lady is "my lord"
/// or "my lady", whoever speaks. The player is hailed by what the player is: "fellow" or "good
/// woman" for a commoner, "Master Harry" or "Mistress Joan" for a gentleman's house, "Harry" for
/// an esquire, "Sir Harry" or "Dame Joan" for a knight, "my lord" or "my lady" for a baron or
/// greater. The player's own lord says "my man" to a man; a woman is hailed by her degree, as
/// anyone would. The player's own retainer says "my lord" or "my lady". A lady is never "my lord"
/// nor "Sir". The game's own greetings are left as they are.
/// </summary>
public sealed class AddressWords
{
    /// <summary>How anyone hails a lord or a lady.</summary>
    public string Lordly(bool isFemale) => isFemale ? "my lady" : "my lord";

    /// <summary>
    /// The text variable a line the player speaks to a lord or a lady carries in place of "my lord":
    /// the line's condition sets it from the sex of the hero spoken to.
    /// </summary>
    public string LordlyVariable => "AFFINITIES_LORDLY";

    /// <summary>"my lord" in a line the player speaks, to be filled from <see cref="LordlyVariable"/>.</summary>
    public string LordlyInLine => "{" + LordlyVariable + "}";

    public string Hail(Dignity rank, string firstName, bool isFemale, bool fromHisLord = false, bool fromHisMan = false) =>
        fromHisMan ? Lordly(isFemale) :
        fromHisLord && !isFemale ? "my man" :
        rank >= Dignity.Baron ? Lordly(isFemale) :
        rank == Dignity.Knight ? (isFemale ? "Dame " : "Sir ") + firstName :
        rank == Dignity.Esquire ? firstName :
        rank == Dignity.Gentleman ? (isFemale ? "Mistress " : "Master ") + firstName :
        isFemale ? "good woman" : "fellow";

    /// <summary>
    /// The answer with the player hailed at the end of its first sentence: "I wear Beauchamp's
    /// livery, Sir Harry. He is a good lord." A sentence ends at a full stop that ends the answer
    /// or is followed by a space.
    /// </summary>
    public string Address(string answer, string hail)
    {
        int end = FirstSentenceEnd(answer);

        return end < 0
            ? answer + ", " + hail + "."
            : answer.Substring(0, end) + ", " + hail + answer.Substring(end);
    }

    private static int FirstSentenceEnd(string answer)
    {
        for (int index = 0; index < answer.Length; index++)
        {
            if (answer[index] == '.' && (index == answer.Length - 1 || answer[index + 1] == ' '))
            {
                return index;
            }
        }

        return -1;
    }
}

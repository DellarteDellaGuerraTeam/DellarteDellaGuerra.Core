using Bannerlord.Affinities.Domain.Common;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// How a speaker of this module's lines calls the player, by what he is: "fellow" for a commoner,
/// "Master Harry" for a gentleman, "Harry" for an esquire, "Sir Harry" for a knight, "my lord"
/// for a baron or greater. His own lord calls him "my man", and his own retainer "my lord". The
/// game's own greetings are left as they are.
/// </summary>
public sealed class AddressWords
{
    public string Hail(Dignity rank, string firstName, bool fromHisLord = false, bool fromHisMan = false) =>
        fromHisMan ? "my lord" :
        fromHisLord ? "my man" :
        rank >= Dignity.Baron ? "my lord" :
        rank == Dignity.Knight ? "Sir " + firstName :
        rank == Dignity.Esquire ? firstName :
        rank == Dignity.Gentleman ? "Master " + firstName :
        "fellow";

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

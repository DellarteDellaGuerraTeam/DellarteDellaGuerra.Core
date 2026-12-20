using System.Collections.Generic;
using System.Linq;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// Who rules a shire: its name, its government in words ("a royal shire"), whoever governs it,
/// its sheriff and its justice of the peace (null when the place is empty, or when the shire has
/// no such office), the dominant house (null when none stands clear) and the next houses by power.
/// The player's own house is never named to his face: SheriffIsYou and JusticeIsYou say he holds
/// the place, and among the houses of power it is "your house".
/// </summary>
public record ShireFacts(
    string Name,
    string Government,
    string Governor,
    string? Sheriff,
    string? Justice,
    string? Dominant,
    IReadOnlyList<string> Greatest,
    bool SheriffIsYou = false,
    bool JusticeIsYou = false);

/// <summary>The answer to "Who rules this shire?".</summary>
public sealed class ShireWords
{
    /// <summary>How the player's own house stands among the houses of power.</summary>
    public const string YourHouse = "your house";

    public string Answer(ShireFacts? facts)
    {
        if (facts is null)
        {
            return "I could not tell you whose country this is.";
        }

        return facts.Name + " is " + facts.Government + ", governed by " + facts.Governor + ". "
               + Officers(facts) + " " + Power(facts);
    }

    private static string Officers(ShireFacts facts)
    {
        if (facts.Sheriff is null && facts.Justice is null && !facts.SheriffIsYou && !facts.JusticeIsYou)
        {
            return "Its sheriff's and its justice's places stand empty.";
        }

        if (facts.SheriffIsYou && facts.JusticeIsYou)
        {
            return "You are its sheriff and its justice of the peace.";
        }

        string sheriff = facts.SheriffIsYou ? "You are its sheriff" :
            facts.Sheriff is null ? "Its sheriff's place stands empty" :
            "Its sheriff is " + facts.Sheriff;
        string justice = facts.JusticeIsYou ? ", and you are its justice of the peace." :
            facts.Justice is null ? ", and its justice's place stands empty." :
            ", and its justice of the peace " + facts.Justice + ".";

        return sheriff + justice;
    }

    private static string Power(ShireFacts facts)
    {
        if (facts.Dominant is not null)
        {
            return facts.Greatest.Count == 0
                ? Capitalised(facts.Dominant) + " is the greatest power there, and none can stand against that house."
                : Capitalised(facts.Dominant) + " is the greatest power there; next " + (facts.Greatest.Count == 1 ? "comes " : "come ")
                  + Join(facts.Greatest) + ".";
        }

        return facts.Greatest.Count == 0
            ? "No house has any weight there."
            : "No house rules it; the greatest there are " + Join(facts.Greatest) + ".";
    }

    private static string Join(IReadOnlyList<string> names) =>
        names.Count == 1 ? names[0] : string.Join(", ", names.Take(names.Count - 1)) + " and " + names[names.Count - 1];

    private static string Capitalised(string text) => text == YourHouse ? "Your house" : text;
}

using System.Collections.Generic;
using System.Linq;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// Who rules a shire: its name, its government in words ("a royal shire"), whoever governs it,
/// its sheriff and its justice of the peace (null when the place is empty, or when the shire has
/// no such office), the dominant house (null when none stands clear) and the next houses by power.
/// </summary>
public record ShireFacts(
    string Name,
    string Government,
    string Governor,
    string? Sheriff,
    string? Justice,
    string? Dominant,
    IReadOnlyList<string> Greatest);

/// <summary>The answer to "Who rules this shire?".</summary>
public sealed class ShireWords
{
    public string Answer(ShireFacts? facts)
    {
        if (facts is null)
        {
            return "I could not tell you whose country this is.";
        }

        return facts.Name + " is " + facts.Government + ", governed by " + facts.Governor + ". "
               + Officers(facts) + " " + Power(facts);
    }

    private static string Officers(ShireFacts facts) =>
        (facts.Sheriff is null ? "Its sheriff's place stands empty" : "Its sheriff is " + facts.Sheriff)
        + (facts.Justice is null ? ", and its justice's place stands empty." : ", and its justice of the peace " + facts.Justice + ".");

    private static string Power(ShireFacts facts)
    {
        if (facts.Dominant is not null)
        {
            return facts.Greatest.Count == 0
                ? facts.Dominant + " is the greatest power there, and none can stand against that house."
                : facts.Dominant + " is the greatest power there; next come " + Join(facts.Greatest) + ".";
        }

        return facts.Greatest.Count == 0
            ? "No house has any weight there."
            : "No house rules it; the greatest there are " + Join(facts.Greatest) + ".";
    }

    private static string Join(IReadOnlyList<string> names) =>
        names.Count == 1 ? names[0] : string.Join(", ", names.Take(names.Count - 1)) + " and " + names[names.Count - 1];
}

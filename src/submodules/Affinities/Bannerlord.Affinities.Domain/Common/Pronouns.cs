using System.Text.RegularExpressions;

namespace Bannerlord.Affinities.Domain.Common;

/// <summary>
/// The module's messages speak of a lord as "he". Said of a lady, they are turned to "she".
/// </summary>
public sealed class Pronouns
{
    private readonly Regex _masculine = new(@"\b(He|he|His|his|him)\b");

    public string For(bool isFemale, string text) =>
        isFemale ? _masculine.Replace(text, match => Feminine(match.Value)) : text;

    private string Feminine(string pronoun) =>
        pronoun == "He" ? "She" :
        pronoun == "he" ? "she" :
        pronoun == "His" ? "Her" :
        "her";
}

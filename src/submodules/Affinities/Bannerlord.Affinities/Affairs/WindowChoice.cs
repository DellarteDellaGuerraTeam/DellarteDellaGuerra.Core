using System.Collections.Generic;
using System.Linq;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// One choice a window of ours offers, as its words are made: its id; its line, the act and then,
/// after a colon, what it costs and earns ("Maintain Beaumont (300 denars): your weight goes ...");
/// whether it can be taken; why not, at length; and why not, short enough for brackets.
/// </summary>
public readonly struct WindowChoice
{
    public WindowChoice(string id, string line, bool isOpen, string reason = "", string shortReason = "")
    {
        Id = id;
        Line = line;
        IsOpen = isOpen;
        Reason = reason;
        ShortReason = shortReason;
    }

    public string Id { get; }
    public string Line { get; }
    public bool IsOpen { get; }
    public string Reason { get; }
    public string ShortReason { get; }
}

/// <summary>
/// Lays a window of choices out so each label stays short: the label is the act alone, with its
/// short reason in brackets when it is closed ("Hand over 20 measures of food (you carry 0)"); what
/// each costs and earns goes in the choice's hint, with the full reason when it is closed. It does
/// not go in the window's text: the game's window has a fixed height, and a long text leaves the
/// list of choices no room (seen in a game: three choices squeezed into a sliver).
/// </summary>
public sealed class ChoiceLayout
{
    private const string Separator = ": ";

    public string Act(WindowChoice choice)
    {
        int colon = choice.Line.IndexOf(Separator, System.StringComparison.Ordinal);

        return (colon < 0 ? choice.Line : choice.Line.Substring(0, colon)).TrimEnd('.');
    }

    public string Statement(WindowChoice choice)
    {
        int colon = choice.Line.IndexOf(Separator, System.StringComparison.Ordinal);

        return colon < 0 ? "" : choice.Line.Substring(colon + Separator.Length).TrimEnd('.');
    }

    public string Label(WindowChoice choice)
    {
        string act = Act(choice);

        if (choice.IsOpen || choice.ShortReason.Length == 0)
        {
            return act;
        }

        // An act that already ends in brackets ("... (500 denars)") takes the reason into them.
        return act.EndsWith(")", System.StringComparison.Ordinal)
            ? act.Substring(0, act.Length - 1) + "; " + choice.ShortReason + ")"
            : act + " (" + choice.ShortReason + ")";
    }

    public string Hint(WindowChoice choice)
    {
        string statement = Statement(choice);
        string said = statement.Length == 0 ? "" : Capitalised(statement) + ".";

        return choice.IsOpen || choice.Reason.Length == 0 ? said : (said + " " + choice.Reason).Trim();
    }

    private static string Capitalised(string text) => char.ToUpperInvariant(text[0]) + text.Substring(1);
}

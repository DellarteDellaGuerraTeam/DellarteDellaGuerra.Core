using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Bannerlord.Affinities.Affairs;

namespace Bannerlord.Affinities.Cheats;

/// <summary>
/// The window of ours on the screen, read and answered from the console, so a playtest gets through
/// any of them without the mouse: its title, text and numbered choices; a choice taken as a click on
/// it and its button would take it; or the window left as Esc would leave it.
/// </summary>
public sealed class WindowConsole
{
    public const string AnswerUsage = "Usage: affinities.window_answer <number|cancel>";

    private readonly Notifier _notifier;

    public WindowConsole(Notifier notifier)
    {
        _notifier = notifier;
    }

    public string Window()
    {
        OpenWindow? window = _notifier.Window;

        if (window is null)
        {
            return "No window is open.";
        }

        var text = new StringBuilder(window.Title + "\n" + window.Text);

        for (int index = 0; index < window.Choices.Count; index++)
        {
            ShownChoice choice = window.Choices[index];
            text.Append("\n" + (index + 1) + ". " + choice.Label + (choice.IsOpen ? "" : " [closed]")
                        + (choice.Hint.Length == 0 ? "" : " | " + choice.Hint));
        }

        return text.ToString();
    }

    public string Answer(List<string> args)
    {
        if (args.Count < 1)
        {
            return AnswerUsage;
        }

        OpenWindow? window = _notifier.Window;

        if (window is null)
        {
            return "No window is open.";
        }

        if (args[0] == "cancel")
        {
            _notifier.LeaveWindow();

            return "You leave the window: " + window.Title + ".";
        }

        if (!int.TryParse(args[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int place))
        {
            return AnswerUsage;
        }

        if (place < 1 || place > window.Choices.Count)
        {
            return "The window has no choice " + place + "; it has " + window.Choices.Count + ".";
        }

        ShownChoice choice = window.Choices[place - 1];

        return _notifier.AnswerWindow(place)
            ? "You choose: " + choice.Label + "."
            : "That choice is closed to you: " + choice.Hint;
    }
}

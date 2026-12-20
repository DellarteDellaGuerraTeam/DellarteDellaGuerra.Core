using System;
using System.Collections.Generic;

namespace Bannerlord.Affinities.Affairs;

/// <summary>One choice of an open window as it is shown, with what taking it does.</summary>
public sealed record ShownChoice(string Label, bool IsOpen, string Hint, Action Take);

/// <summary>
/// A window of ours on the screen: its title, its text, its choices as shown, what leaving it does
/// (Esc or its leave button), and the matter it is about ("duty:warwickshire:Sheriff",
/// "messenger:3"), so that settling the matter elsewhere closes it.
/// </summary>
public sealed record OpenWindow(
    int Serial, string Title, string Text, IReadOnlyList<ShownChoice> Choices, Action? Leave, string? Matter);

/// <summary>
/// Keeps the one window of ours that is open, if any, so that it can be read and answered from the
/// console, closed when its matter is settled elsewhere, and forgotten when the campaign ends. A
/// window's own buttons act only while it is still the one kept: one forgotten, or answered from
/// the console, does nothing if the game shows it again.
/// </summary>
public sealed class WindowKeeper
{
    private int _lastSerial;

    public OpenWindow? Open { get; private set; }

    public OpenWindow Keep(string title, string text, IReadOnlyList<ShownChoice> choices, Action? leave, string? matter)
    {
        Open = new OpenWindow(++_lastSerial, title, text, choices, leave, matter);

        return Open;
    }

    /// <summary>Takes the choice of the window, by its place from 1; false when the window is not the one open.</summary>
    public bool Take(int serial, int index)
    {
        OpenWindow? window = Close(serial);

        if (window is null || index < 0 || index >= window.Choices.Count)
        {
            return false;
        }

        window.Choices[index].Take();

        return true;
    }

    /// <summary>Leaves the window as Esc would; false when the window is not the one open.</summary>
    public bool Leave(int serial)
    {
        OpenWindow? window = Close(serial);

        if (window is null)
        {
            return false;
        }

        window.Leave?.Invoke();

        return true;
    }

    /// <summary>Forgets the open window without acting on it; true when there was one.</summary>
    public bool Forget()
    {
        bool wasOpen = Open is not null;
        Open = null;

        return wasOpen;
    }

    /// <summary>Forgets the open window when it is about the matter; true when it was.</summary>
    public bool Settled(string matter) => Open?.Matter == matter && Forget();

    private OpenWindow? Close(int serial)
    {
        OpenWindow? window = Open;

        if (window is null || window.Serial != serial)
        {
            return null;
        }

        Open = null;

        return window;
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.Logging;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// Speaks to the player: a banner across the screen, a line in the log, or a question. Whatever
/// it tells him is written to the module's log too, one line each, so that a test can read what
/// he was told. It knows which window of its own is open, so the console can read and answer it
/// and the end of the campaign can close it.
/// </summary>
public sealed class Notifier
{
    private static readonly Color Gold = Color.FromUint(0xFFE8C27A);

    private readonly ILogger<Notifier> _logger;
    private readonly List<string> _consequences = new();
    private readonly List<Action> _windowsHeld = new();
    private readonly WindowKeeper _windowKeeper = new();
    private readonly ChoiceLayout _choiceLayout = new();

    public Notifier(ILogger<Notifier> logger)
    {
        _logger = logger;
    }

    public void Announce(string message)
    {
        Banner(message);
        TellConsequences();
    }

    /// <summary>
    /// Tells what followed from something, such as a rise in degree, after the thing it followed
    /// from: it waits for the next tiding, which is its cause, and is told straight after it, or at
    /// the next frame when no cause is told, so that it never waits while the game is paused.
    /// </summary>
    public void AnnounceConsequence(string message)
    {
        _consequences.Add(message);
    }

    /// <summary>
    /// Holds a window to be raised at the next application frame rather than now: raised from the
    /// campaign tick, it could open in the very tick an encounter or a battle begins.
    /// </summary>
    public void AtNextFrame(Action raise)
    {
        _windowsHeld.Add(raise);
    }

    /// <summary>Raises the windows held for this frame, in the order they came. Called from the application tick only.</summary>
    public void RaiseHeldWindows()
    {
        if (_windowsHeld.Count == 0)
        {
            return;
        }

        List<Action> waiting = _windowsHeld.ToList();
        _windowsHeld.Clear();

        foreach (Action raise in waiting)
        {
            raise();
        }
    }

    /// <summary>Tells the consequences still waiting for their cause, in the order they came.</summary>
    public void TellConsequences()
    {
        if (_consequences.Count == 0)
        {
            return;
        }

        List<string> waiting = _consequences.ToList();
        _consequences.Clear();

        foreach (string consequence in waiting)
        {
            Banner(consequence);
        }
    }

    public void Log(string message)
    {
        InformationManager.DisplayMessage(new InformationMessage(message, Gold));
        _logger.LogInformation("Affinities tiding: {Tiding}", message);
    }

    /// <summary>Tells the player what came of his attempt, then sets going what follows from it.</summary>
    public void Show(Outcome outcome)
    {
        if (outcome.Succeeded)
        {
            Announce(outcome.Message);
        }
        else
        {
            Log(outcome.Message);
            TellConsequences();
        }

        outcome.FollowOn();
    }

    public void Ask(string title, string question, string yes, string no, Action onYes, Action onNo)
    {
        int serial = _windowKeeper.Keep(
            title, question, new[] { new ShownChoice(yes, true, "", onYes), new ShownChoice(no, true, "", onNo) }, onNo, null).Serial;

        InformationManager.ShowInquiry(
            new InquiryData(title, question, true, true, yes, no, () => _windowKeeper.Take(serial, 0), () => _windowKeeper.Take(serial, 1)),
            pauseGameActiveState: true);
        _logger.LogInformation("Affinities tiding: {Title}: {Question}", title, question);
    }

    /// <summary>Tells the player something at length, with a way on only when there is one, and always a way out.</summary>
    public void Present(string title, string text, string? goOn, string leave, Action? onGoOn)
    {
        ShownChoice[] choices = goOn is null || onGoOn is null ? Array.Empty<ShownChoice>() : new[] { new ShownChoice(goOn, true, "", onGoOn) };
        int serial = _windowKeeper.Keep(title, text, choices, null, null).Serial;

        InformationManager.ShowInquiry(
            new InquiryData(
                title, text, goOn is not null, true, goOn, leave, () => _windowKeeper.Take(serial, 0), () => _windowKeeper.Leave(serial)),
            pauseGameActiveState: true);
        _logger.LogInformation("Affinities tiding: {Title}: {Text}", title, text);
    }

    /// <summary>
    /// Offers the player one of several choices by id. Each choice is shown by its act alone, a
    /// closed one greyed with its short reason in brackets; what each costs and earns is set out in
    /// the window's text and in the choice's hint. What leaving without a choice does, if anything,
    /// is onLeave. The matter names what the window is about, so settling it elsewhere closes it.
    /// </summary>
    public void Choose(
        string title, string text, IReadOnlyList<WindowChoice> choices,
        string confirm, string leave, Action<string> onChosen, Action? onLeave = null, string? matter = null)
    {
        string laidOut = _choiceLayout.Text(text, choices);
        List<ShownChoice> shown = choices
            .Select(choice => new ShownChoice(_choiceLayout.Label(choice), choice.IsOpen, _choiceLayout.Hint(choice), () => onChosen(choice.Id)))
            .ToList();
        int serial = _windowKeeper.Keep(title, laidOut, shown, onLeave, matter).Serial;
        List<InquiryElement> elements = shown
            .Select((choice, index) => new InquiryElement(index, choice.Label, null, choice.IsOpen, choice.Hint))
            .ToList();

        MBInformationManager.ShowMultiSelectionInquiry(
            new MultiSelectionInquiryData(
                title, laidOut, elements, true, 1, 1, confirm, leave,
                chosen =>
                {
                    if (chosen.Count > 0 && chosen[0].Identifier is int index)
                    {
                        _windowKeeper.Take(serial, index);
                    }
                },
                _ => _windowKeeper.Leave(serial)),
            pauseGameActiveState: true);
        _logger.LogInformation(
            "Affinities tiding: {Title}: {Text} {Choices}", title, text,
            string.Join("; ", choices.Select(choice => choice.Line + (choice.IsOpen ? "" : " (" + choice.Reason + ")"))));
    }

    /// <summary>The window of ours on the screen, or null.</summary>
    public OpenWindow? Window => _windowKeeper.Open;

    /// <summary>Takes the open window's choice by its place from 1, as a click on it and its button would; false when it cannot.</summary>
    public bool AnswerWindow(int place)
    {
        OpenWindow? window = _windowKeeper.Open;

        if (window is null || place < 1 || place > window.Choices.Count || !window.Choices[place - 1].IsOpen)
        {
            return false;
        }

        // Hidden first: the choice may raise a window of its own, which must not be the one hidden.
        InformationManager.HideInquiry();

        return _windowKeeper.Take(window.Serial, place - 1);
    }

    /// <summary>Leaves the open window as Esc would; false when none is open.</summary>
    public bool LeaveWindow()
    {
        OpenWindow? window = _windowKeeper.Open;

        if (window is null)
        {
            return false;
        }

        InformationManager.HideInquiry();

        return _windowKeeper.Leave(window.Serial);
    }

    /// <summary>The matter was settled elsewhere (the console): its window, if open, is closed without acting.</summary>
    public void Settled(string matter)
    {
        if (_windowKeeper.Settled(matter))
        {
            InformationManager.HideInquiry();
        }
    }

    /// <summary>
    /// The campaign is over (the main menu, a load, a new game): every window of ours still open or
    /// waiting to be raised is closed and forgotten, so none acts on a campaign that is gone.
    /// </summary>
    public void ForgetWindows()
    {
        _windowsHeld.Clear();
        _consequences.Clear();

        if (_windowKeeper.Forget())
        {
            InformationManager.HideInquiry();
        }
    }

    private void Banner(string message)
    {
        MBInformationManager.AddQuickInformation(new TextObject("{=!}" + message));
        Log(message);
    }
}

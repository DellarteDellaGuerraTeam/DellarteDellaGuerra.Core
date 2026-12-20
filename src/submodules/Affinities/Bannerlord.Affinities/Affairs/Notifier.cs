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
/// he was told.
/// </summary>
public sealed class Notifier
{
    private static readonly Color Gold = Color.FromUint(0xFFE8C27A);

    private readonly ILogger<Notifier> _logger;
    private readonly List<string> _consequences = new();
    private readonly List<Action> _windowsHeld = new();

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
        InformationManager.ShowInquiry(
            new InquiryData(title, question, true, true, yes, no, onYes, onNo),
            pauseGameActiveState: true);
        _logger.LogInformation("Affinities tiding: {Title}: {Question}", title, question);
    }

    /// <summary>Tells the player something at length, with a way on only when there is one, and always a way out.</summary>
    public void Present(string title, string text, string? goOn, string leave, Action? onGoOn)
    {
        InformationManager.ShowInquiry(
            new InquiryData(title, text, goOn is not null, true, goOn, leave, onGoOn, null),
            pauseGameActiveState: true);
        _logger.LogInformation("Affinities tiding: {Title}: {Text}", title, text);
    }

    /// <summary>
    /// Offers the player one of several choices by id; a choice he cannot take is shown greyed with
    /// its reason. What leaving without a choice does, if anything, is onLeave.
    /// </summary>
    public void Choose(
        string title, string text, IReadOnlyList<(string Id, string Label, bool IsOpen, string Hint)> choices,
        string confirm, string leave, Action<string> onChosen, Action? onLeave = null)
    {
        List<InquiryElement> elements = choices
            .Select(choice => new InquiryElement(choice.Id, choice.Label, null, choice.IsOpen, choice.Hint))
            .ToList();

        MBInformationManager.ShowMultiSelectionInquiry(
            new MultiSelectionInquiryData(
                title, text, elements, true, 1, 1, confirm, leave,
                chosen =>
                {
                    if (chosen.Count > 0 && chosen[0].Identifier is string id)
                    {
                        onChosen(id);
                    }
                },
                _ => onLeave?.Invoke()),
            pauseGameActiveState: true);
        _logger.LogInformation(
            "Affinities tiding: {Title}: {Text} {Choices}", title, text,
            string.Join("; ", choices.Select(choice => choice.Label + (choice.IsOpen ? "" : " (" + choice.Hint + ")"))));
    }

    private void Banner(string message)
    {
        MBInformationManager.AddQuickInformation(new TextObject("{=!}" + message));
        Log(message);
    }
}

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

    private void Banner(string message)
    {
        MBInformationManager.AddQuickInformation(new TextObject("{=!}" + message));
        Log(message);
    }
}

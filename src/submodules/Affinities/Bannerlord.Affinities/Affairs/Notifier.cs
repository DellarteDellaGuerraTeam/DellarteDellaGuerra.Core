using System;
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

    public Notifier(ILogger<Notifier> logger)
    {
        _logger = logger;
    }

    public void Announce(string message)
    {
        MBInformationManager.AddQuickInformation(new TextObject("{=!}" + message));
        Log(message);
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
}

using System;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace Bannerlord.Affinities.Affairs;

/// <summary>Speaks to the player: a banner across the screen, a line in the log, or a question.</summary>
public sealed class Notifier
{
    private static readonly Color Gold = Color.FromUint(0xFFE8C27A);

    public void Announce(string message)
    {
        MBInformationManager.AddQuickInformation(new TextObject("{=!}" + message));
        Log(message);
    }

    public void Log(string message)
    {
        InformationManager.DisplayMessage(new InformationMessage(message, Gold));
    }

    public void Show(Outcome outcome)
    {
        if (outcome.Succeeded)
        {
            Announce(outcome.Message);
            return;
        }

        Log(outcome.Message);
    }

    public void Ask(string title, string question, string yes, string no, Action onYes, Action onNo)
    {
        InformationManager.ShowInquiry(
            new InquiryData(title, question, true, true, yes, no, onYes, onNo),
            pauseGameActiveState: true);
    }
}

using System.Collections.Generic;
using Bannerlord.Affinities.Domain.Quarrels;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// One answer a messenger offers: its id, its words (the act, then what it costs and earns), whether
/// it can be given, why not, and why not in a few words.
/// </summary>
public readonly struct MessengerChoice
{
    public MessengerChoice(string id, string label, bool isOpen, string hint, string shortReason = "")
    {
        Id = id;
        Label = label;
        IsOpen = isOpen;
        Hint = hint;
        ShortReason = shortReason;
    }

    public string Id { get; }
    public string Label { get; }
    public bool IsOpen { get; }
    public string Hint { get; }
    public string ShortReason { get; }

    public WindowChoice InWindow => new(Id, Label, IsOpen, Hint, ShortReason);
}

/// <summary>
/// What a messenger says and the answers he waits for; Leave is the words for sending him away for
/// now, and LeaveHoldDays how long he stays away then (null for a day).
/// </summary>
public sealed record MessengerShown(
    string Title, string Text, IReadOnlyList<MessengerChoice> Choices, string Leave, float? LeaveHoldDays = null);

/// <summary>
/// What came of an answer: the words to show, whether the messenger has his answer and goes, and,
/// when he stays, how long before he comes again (null for a day).
/// </summary>
public readonly struct MessengerAnswer
{
    public MessengerAnswer(Outcome outcome, bool answered, float? holdDays = null)
    {
        Outcome = outcome;
        Answered = answered;
        HoldDays = holdDays;
    }

    public Outcome Outcome { get; }
    public bool Answered { get; }
    public float? HoldDays { get; }
}

/// <summary>The messengers of some kinds: what each says now, and what each answer does.</summary>
public interface IMessengerMatter
{
    bool Handles(MessengerKind kind);

    /// <summary>What the messenger says now, or null when his matter is gone and he should go unheard.</summary>
    MessengerShown? Show(Messenger messenger, string playerClanId, float day);

    MessengerAnswer Answer(Messenger messenger, string choiceId, string playerClanId, float day);
}

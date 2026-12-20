using System.Collections.Generic;
using Bannerlord.Affinities.Domain.Quarrels;

namespace Bannerlord.Affinities.Affairs;

/// <summary>One answer a messenger offers: its id, its words, whether it can be given and why not.</summary>
public readonly struct MessengerChoice
{
    public MessengerChoice(string id, string label, bool isOpen, string hint)
    {
        Id = id;
        Label = label;
        IsOpen = isOpen;
        Hint = hint;
    }

    public string Id { get; }
    public string Label { get; }
    public bool IsOpen { get; }
    public string Hint { get; }
}

/// <summary>What a messenger says and the answers he waits for; Leave is the words for sending him away for now.</summary>
public sealed record MessengerShown(string Title, string Text, IReadOnlyList<MessengerChoice> Choices, string Leave);

/// <summary>What came of an answer: the words to show, and whether the messenger has his answer and goes.</summary>
public readonly struct MessengerAnswer
{
    public MessengerAnswer(Outcome outcome, bool answered)
    {
        Outcome = outcome;
        Answered = answered;
    }

    public Outcome Outcome { get; }
    public bool Answered { get; }
}

/// <summary>The messengers of some kinds: what each says now, and what each answer does.</summary>
public interface IMessengerMatter
{
    bool Handles(MessengerKind kind);

    /// <summary>What the messenger says now, or null when his matter is gone and he should go unheard.</summary>
    MessengerShown? Show(Messenger messenger, string playerClanId, float day);

    MessengerAnswer Answer(Messenger messenger, string choiceId, string playerClanId, float day);
}

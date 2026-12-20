using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Quarrels;
using Bannerlord.Affinities.Domain.Retaining;

namespace Bannerlord.Affinities.Cheats;

/// <summary>
/// The messengers from the console: lists those waiting with the window each would show, answers
/// one with any of its choices or sends him away for now, and sends a lord's offer and a suitor
/// at once, so a test can hear and answer them without a key.
/// </summary>
public sealed class MessengerConsole
{
    private readonly CampaignLookup _campaignLookup;
    private readonly MessengerDesk _messengerDesk;
    private readonly PatronOffers _patronOffers;
    private readonly SuitorMessengerUseCase _suitorMessengerUseCase;
    private readonly Affinity _affinity;
    private readonly KnownIds _knownIds;
    private readonly Notifier _notifier;

    public MessengerConsole(
        CampaignLookup campaignLookup,
        MessengerDesk messengerDesk,
        PatronOffers patronOffers,
        SuitorMessengerUseCase suitorMessengerUseCase,
        Affinity affinity,
        KnownIds knownIds,
        Notifier notifier)
    {
        _notifier = notifier;
        _campaignLookup = campaignLookup;
        _messengerDesk = messengerDesk;
        _patronOffers = patronOffers;
        _suitorMessengerUseCase = suitorMessengerUseCase;
        _affinity = affinity;
        _knownIds = knownIds;
    }

    public string Messengers()
    {
        string playerClanId = _campaignLookup.PlayerClanId!;
        float today = _campaignLookup.Today;
        var text = new StringBuilder();

        foreach (Messenger messenger in _messengerDesk.Waiting())
        {
            text.Append("Messenger ").Append(messenger.Id).Append(" | ").Append(messenger.Kind).Append(" | ").Append(messenger.SubjectId)
                .Append(" | came day ").Append(Day(messenger.ArrivedDay)).Append(", shown from day ").Append(Day(messenger.ShowAfterDay))
                .Append(", lapses day ").Append(Day(messenger.LapseDay)).Append('\n');
            MessengerShown? shown = _messengerDesk.Show(messenger, playerClanId, today);
            text.Append(shown is null ? "  (his matter is gone; he will go unheard)\n" : Window(shown));
        }

        return text.Length == 0 ? "No messenger waits on you." : text.ToString().TrimEnd('\n');
    }

    public string Answer(List<string> args)
    {
        if (args.Count < 2 || !int.TryParse(args[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int messengerId))
        {
            return "Usage: affinities.messenger_answer <messengerId> <choiceId|later>";
        }

        float today = _campaignLookup.Today;

        // Whatever the console does with him, a window of his still open on the screen would be stale.
        _notifier.Settled(WindowMatters.MessengerNumbered + messengerId);

        if (args[1] == "later")
        {
            _messengerDesk.Hold(messengerId, today);

            return "The messenger will come again tomorrow.";
        }

        MessengerAnswer? answer = _messengerDesk.Answer(messengerId, args[1], _campaignLookup.PlayerClanId!, today);

        if (answer is null)
        {
            return "No messenger numbered " + messengerId + " waits on you.";
        }

        answer.Value.Outcome.FollowOn();

        return (answer.Value.Answered ? "Answered: " : "Not answered, he comes again later: ") + answer.Value.Outcome.Message;
    }

    /// <summary>Calls back a messenger sent away for now, as one waiting on the player's lord, and shows what he says.</summary>
    public string Recall(List<string> args)
    {
        if (args.Count < 1 || !int.TryParse(args[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int messengerId))
        {
            return "Usage: affinities.messenger_recall <messengerId>";
        }

        return _messengerDesk.Recall(messengerId, _campaignLookup.Today)
            ? "You call the messenger back.\n" + Messengers()
            : "No messenger numbered " + messengerId + " waits on you.";
    }

    public string OfferNow(List<string> args)
    {
        string playerClanId = _campaignLookup.PlayerClanId!;
        string? lordClanId = args.Count > 0 ? args[0] : _affinity.LordOf(playerClanId);

        if (lordClanId is not null && !_knownIds.IsHouse(lordClanId))
        {
            return _knownIds.NoHouse(lordClanId);
        }

        bool offered = lordClanId is not null && _patronOffers.AfterVictoryWith(lordClanId);
        Messenger? suitor = _suitorMessengerUseCase.Send(playerClanId, _campaignLookup.Today, evenIfTooSoon: true);

        return (lordClanId is null ? "No lord named, and you wear no livery: no offer. " :
                   offered ? lordClanId + " sends an offer. " : lordClanId + " would offer you nothing now. ")
               + (suitor is null ? "No house seeks your fee." : suitor.SubjectId + " sends to seek your fee.")
               + "\n" + Messengers();
    }

    private static string Window(MessengerShown shown)
    {
        var text = new StringBuilder("  " + shown.Title + ": " + shown.Text + "\n");

        foreach (MessengerChoice choice in shown.Choices)
        {
            text.Append("  Choice ").Append(choice.Id).Append(" | ").Append(choice.Label).Append(" | ")
                .Append(choice.IsOpen ? "open" : "closed: " + choice.Hint).Append('\n');
        }

        return text.Append("  Choice later | ").Append(shown.Leave).Append('\n').ToString();
    }

    private static string Day(float day) => day.ToString("0.0", CultureInfo.InvariantCulture);
}

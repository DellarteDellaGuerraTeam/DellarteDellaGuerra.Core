using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Quarrels;
using Bannerlord.Affinities.Domain.Quarrels.Port;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// Where the messengers wait on the player: it finds the one to hear next, passing over (and
/// sending away) those whose matter is gone, hands an answer to the matter he came about, and lets
/// him go once answered. The map and the console both come here, so they hear the same.
/// </summary>
public sealed class MessengerDesk
{
    private readonly IMessengerQueue _messengerQueue;
    private readonly MessengerPost _messengerPost;
    private readonly IReadOnlyList<IMessengerMatter> _messengerMatters;

    public MessengerDesk(IMessengerQueue messengerQueue, MessengerPost messengerPost, IEnumerable<IMessengerMatter> messengerMatters)
    {
        _messengerQueue = messengerQueue;
        _messengerPost = messengerPost;
        _messengerMatters = messengerMatters.ToList();
    }

    /// <summary>The messenger to hear now with what he says, or null when nobody waits.</summary>
    public (Messenger Messenger, MessengerShown Shown)? Next(string playerClanId, float day)
    {
        _messengerPost.LetLapse(day);

        for (Messenger? messenger = _messengerPost.Next(day); messenger is not null; messenger = _messengerPost.Next(day))
        {
            MessengerShown? shown = Show(messenger, playerClanId, day);

            if (shown is not null)
            {
                return (messenger, shown);
            }

            _messengerPost.Dismiss(messenger.Id);
        }

        return null;
    }

    /// <summary>What the messenger would say now, or null when his matter is gone.</summary>
    public MessengerShown? Show(Messenger messenger, string playerClanId, float day) =>
        MatterOf(messenger)?.Show(messenger, playerClanId, day);

    public MessengerAnswer? Answer(int messengerId, string choiceId, string playerClanId, float day)
    {
        Messenger? messenger = _messengerQueue.Find(messengerId);
        IMessengerMatter? matter = messenger is null ? null : MatterOf(messenger);

        if (messenger is null || matter is null)
        {
            return null;
        }

        MessengerAnswer answer = matter.Answer(messenger, choiceId, playerClanId, day);

        if (answer.Answered)
        {
            _messengerPost.Dismiss(messengerId);
        }
        else
        {
            _messengerPost.Hold(messengerId, day, answer.HoldDays);
        }

        return answer;
    }

    /// <summary>The player sends the messenger away for now; he comes back after a day, or after the days given.</summary>
    public void Hold(int messengerId, float day, float? days = null) => _messengerPost.Hold(messengerId, day, days);

    /// <summary>Calls the messenger back now, though he was sent away for longer; false when no such messenger waits.</summary>
    public bool Recall(int messengerId, float day) => _messengerPost.Recall(messengerId, day);

    public IReadOnlyList<Messenger> Waiting() => _messengerQueue.All();

    private IMessengerMatter? MatterOf(Messenger messenger) =>
        _messengerMatters.FirstOrDefault(matter => matter.Handles(messenger.Kind));
}

using System.Linq;
using Bannerlord.Affinities.Domain.Quarrels.Port;

namespace Bannerlord.Affinities.Domain.Quarrels;

/// <summary>
/// The messengers that come to the player. One comes about a matter only once: a second about the
/// same matter is not sent while the first waits. They are shown one at a time, the oldest first,
/// and one sent away for now comes back after a day. One whose matter lapses goes away unheard.
/// </summary>
public sealed class MessengerPost
{
    private readonly IMessengerQueue _messengerQueue;
    private readonly QuarrelRules _quarrelRules;

    public MessengerPost(IMessengerQueue messengerQueue, QuarrelRules quarrelRules)
    {
        _messengerQueue = messengerQueue;
        _quarrelRules = quarrelRules;
    }

    /// <summary>Sends a messenger, or returns the one already waiting about the same matter.</summary>
    public Messenger Send(MessengerKind kind, string subjectId, float day, float lapseDay)
    {
        Messenger? waiting = _messengerQueue.All().FirstOrDefault(messenger => messenger.Kind == kind && messenger.SubjectId == subjectId);

        if (waiting is not null)
        {
            return waiting;
        }

        var sent = new Messenger(_messengerQueue.NextId(), kind, subjectId, day, day, lapseDay);
        _messengerQueue.Save(sent);

        return sent;
    }

    /// <summary>The messenger to show now: the oldest who has not lapsed and is not put off; null when none waits.</summary>
    public Messenger? Next(float day) =>
        _messengerQueue.All()
            .Where(messenger => messenger.ShowAfterDay <= day && messenger.LapseDay > day)
            .OrderBy(messenger => messenger.ArrivedDay)
            .ThenBy(messenger => messenger.Id)
            .FirstOrDefault();

    /// <summary>
    /// Sends the messenger away for now; he comes back after a day, or after the days given, unless
    /// his matter lapses first.
    /// </summary>
    public void Hold(int messengerId, float day, float? days = null)
    {
        Messenger? messenger = _messengerQueue.Find(messengerId);

        if (messenger is not null)
        {
            _messengerQueue.Save(messenger with { ShowAfterDay = day + (days ?? _quarrelRules.MessengerHeldDays) });
        }
    }

    /// <summary>Calls back a messenger sent away for now, to be heard at once; false when no such messenger waits.</summary>
    public bool Recall(int messengerId, float day)
    {
        Messenger? messenger = _messengerQueue.Find(messengerId);

        if (messenger is null)
        {
            return false;
        }

        _messengerQueue.Save(messenger with { ShowAfterDay = System.Math.Min(messenger.ShowAfterDay, day) });

        return true;
    }

    /// <summary>The messenger has his answer, or his matter is gone: he goes.</summary>
    public void Dismiss(int messengerId) => _messengerQueue.Remove(messengerId);

    /// <summary>Lets go every messenger whose matter has lapsed by the day.</summary>
    public void LetLapse(float day)
    {
        foreach (Messenger messenger in _messengerQueue.All().Where(messenger => messenger.LapseDay <= day).ToList())
        {
            _messengerQueue.Remove(messenger.Id);
        }
    }

    /// <summary>Lets go the messengers about a quarrel that is over.</summary>
    public void DismissAbout(int quarrelId)
    {
        string subjectId = quarrelId.ToString(System.Globalization.CultureInfo.InvariantCulture);

        foreach (Messenger messenger in _messengerQueue.All().Where(messenger => messenger.IsAboutAQuarrel && messenger.SubjectId == subjectId).ToList())
        {
            _messengerQueue.Remove(messenger.Id);
        }
    }
}

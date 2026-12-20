using System.Collections.Generic;

namespace Bannerlord.Affinities.Domain.Quarrels.Port;

/// <summary>
/// The messengers waiting on the player, oldest first, and what is remembered of the houses that
/// sought his fee: when one was last announced, and those he refused and when.
/// </summary>
public interface IMessengerQueue
{
    IReadOnlyList<Messenger> All();

    Messenger? Find(int messengerId);

    int NextId();

    void Save(Messenger messenger);

    void Remove(int messengerId);

    float? LastSuitor();

    void NoteSuitor(float day);

    float? Refused(string clanId);

    void NoteRefused(string clanId, float day);
}

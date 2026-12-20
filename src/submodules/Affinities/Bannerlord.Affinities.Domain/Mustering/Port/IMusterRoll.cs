using System.Collections.Generic;

namespace Bannerlord.Affinities.Domain.Mustering.Port;

/// <summary>The musters running now, at most one for each lord.</summary>
public interface IMusterRoll
{
    /// <summary>Whether no lord has his men out, so an hourly hook can stop at once.</summary>
    bool IsEmpty { get; }

    MusterCall? Find(string lordClanId);

    IReadOnlyList<MusterCall> All();

    void Save(MusterCall musterCall);

    void Remove(string lordClanId);
}

/// <summary>What is remembered of musters past: when a lord last called his men out, and what the player shirked.</summary>
public interface IMusterMemory
{
    float? LastGeneralCall(string lordClanId);

    void NoteGeneralCall(string lordClanId, float day);

    float? LastEnded(string lordClanId);

    void NoteEnded(string lordClanId, float day);

    MusterShirk? Shirk();

    void NoteShirk(MusterShirk musterShirk);
}

/// <summary>
/// Where the talk of the shire hears that a lord has called out the affinity.
/// </summary>
public interface IMusterRumours
{
    void Called(MusterCall musterCall, float day);
}

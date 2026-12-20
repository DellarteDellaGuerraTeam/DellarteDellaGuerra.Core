using System.Linq;
using Bannerlord.Affinities.Domain.Quarrels.Port;
using Bannerlord.Affinities.Domain.Retaining;

namespace Bannerlord.Affinities.Domain.Quarrels;

/// <summary>
/// A house that would take the player's fee sends to say so, at most one a week: the greatest of
/// the houses the Affinity page lists, passing over one he refused in the last four weeks, one he
/// told to wait in the last four weeks, and one whose messenger still waits. The messenger waits a
/// week; the house stays on the page whatever he answers, as before.
/// </summary>
public sealed class SuitorMessengerUseCase
{
    private readonly IMessengerQueue _messengerQueue;
    private readonly MessengerPost _messengerPost;
    private readonly Suitors _suitors;
    private readonly QuarrelRules _quarrelRules;

    public SuitorMessengerUseCase(IMessengerQueue messengerQueue, MessengerPost messengerPost, Suitors suitors, QuarrelRules quarrelRules)
    {
        _messengerQueue = messengerQueue;
        _messengerPost = messengerPost;
        _suitors = suitors;
        _quarrelRules = quarrelRules;
    }

    /// <summary>Sends the week's suitor, when one is due; returns him, or null.</summary>
    public Messenger? Send(string lordClanId, float day, bool evenIfTooSoon = false)
    {
        float? last = _messengerQueue.LastSuitor();

        if (!evenIfTooSoon && last is not null && day - last.Value < _quarrelRules.SuitorEveryDays)
        {
            return null;
        }

        string? suitorId = _suitors.Of(lordClanId)
            .FirstOrDefault(clanId => !WasRefused(clanId, day) && !WasToldToWait(clanId, day) && !IsWaiting(clanId));

        if (suitorId is null)
        {
            return null;
        }

        _messengerQueue.NoteSuitor(day);

        return _messengerPost.Send(MessengerKind.SuitorSeeksFee, suitorId, day, day + _quarrelRules.SuitorEveryDays);
    }

    /// <summary>Whether the house would still take the lord's fee, so its messenger still has a matter.</summary>
    public bool StillSeeks(string suitorId, string lordClanId) => _suitors.Refusal(suitorId, lordClanId) is null;

    public void Refuse(string suitorId, float day) => _messengerQueue.NoteRefused(suitorId, day);

    /// <summary>The player lets the house wait: it stays on the page, and does not send again for a while.</summary>
    public void LetWait(string suitorId, float day) => _messengerQueue.NoteToldToWait(suitorId, day);

    private bool WasRefused(string clanId, float day)
    {
        float? refused = _messengerQueue.Refused(clanId);

        return refused is not null && day - refused.Value < _quarrelRules.SuitorRefusedDays;
    }

    private bool WasToldToWait(string clanId, float day)
    {
        float? told = _messengerQueue.ToldToWait(clanId);

        return told is not null && day - told.Value < _quarrelRules.SuitorWaitDays;
    }

    private bool IsWaiting(string clanId) =>
        _messengerQueue.All().Any(messenger => messenger.Kind == MessengerKind.SuitorSeeksFee && messenger.SubjectId == clanId);
}

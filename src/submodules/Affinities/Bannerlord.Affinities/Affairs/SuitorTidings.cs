using Bannerlord.Affinities.Domain.Retaining;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// Tells the player when more houses would take his fee than at the last count. It counts the very
/// houses the Affinity page lists, and it counts them only once the week is done with: names fade
/// and houses change lords in the same weekly tick, and a count taken in the middle of it named
/// houses the page no longer listed. The last count is kept in memory only.
/// </summary>
public sealed class SuitorTidings
{
    private readonly Suitors _suitors;
    private readonly Notifier _notifier;

    private int _countedLast;
    private bool _countDue;

    public SuitorTidings(Suitors suitors, Notifier notifier)
    {
        _suitors = suitors;
        _notifier = notifier;
    }

    /// <summary>Asks for a count when the week's changes are all made.</summary>
    public void CountWhenTheWeekIsDone()
    {
        _countDue = true;
    }

    /// <summary>Takes the count asked for, if one is, and tells the player when it has risen.</summary>
    public void TellIfDue(string? lordClanId)
    {
        if (!_countDue)
        {
            return;
        }

        _countDue = false;
        string? tiding = Count(lordClanId);

        if (tiding is not null)
        {
            _notifier.Announce(tiding);
        }
    }

    /// <summary>Counts the houses that would take the lord's fee, and returns the tiding when there are more than last time.</summary>
    public string? Count(string? lordClanId)
    {
        int suitors = lordClanId is null ? 0 : _suitors.Of(lordClanId).Count;
        bool risen = suitors > 0 && suitors > _countedLast;
        _countedLast = suitors;

        if (!risen)
        {
            return null;
        }

        return suitors == 1 ? "1 house would take your fee." : suitors + " houses would take your fee.";
    }
}

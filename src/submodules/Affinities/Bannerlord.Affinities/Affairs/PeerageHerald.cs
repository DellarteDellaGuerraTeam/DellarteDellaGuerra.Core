using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Standing;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// Tells the player when his house comes to count as an earl's or greater by a title, and when it
/// falls back, in the words the ladder's own herald uses up to baron. The ladder stops at baron, so
/// everything at or below a baron's degree is the ladder's to proclaim, and this herald counts it
/// as a baron's: a knight who takes a county hears "from knight to baron" from the ladder and
/// "from baron to earl" from here. The first look at a house in a session says nothing, so the
/// herald takes it as the session starts: the first change after a load is then told.
/// </summary>
public sealed class PeerageHerald
{
    private readonly DignityRoll _dignityRoll;
    private readonly Notifier _notifier;

    private string? _clanId;
    private Dignity _degree;

    public PeerageHerald(DignityRoll dignityRoll, Notifier notifier)
    {
        _dignityRoll = dignityRoll;
        _notifier = notifier;
    }

    /// <summary>Announces a change of the house's degree above a baron's since the last look, if there was one.</summary>
    public void Proclaim(string clanId)
    {
        string? tidings = Observe(clanId);

        if (tidings is not null)
        {
            _notifier.Announce(tidings);
        }
    }

    /// <summary>
    /// Notes the degree the house counts as now, and returns what the player is told of the change
    /// since the last look, or null when there is nothing to tell.
    /// </summary>
    public string? Observe(string clanId)
    {
        Dignity degree = AtLeastABaron(_dignityRoll.Of(clanId));
        Dignity? previous = clanId == _clanId ? _degree : null;
        _clanId = clanId;
        _degree = degree;

        if (previous is null || previous == degree)
        {
            return null;
        }

        return (degree > previous ? "You have risen from " : "You have fallen from ")
               + previous.Value.ToString().ToLowerInvariant() + " to " + degree.ToString().ToLowerInvariant() + ".";
    }

    /// <summary>Takes the first look at the house without a word, as when the campaign session starts.</summary>
    public void TakeFirstLook(string clanId)
    {
        Observe(clanId);
    }

    /// <summary>Forgets the house last seen, as when another campaign is loaded.</summary>
    public void Forget()
    {
        _clanId = null;
    }

    private static Dignity AtLeastABaron(Dignity degree) => degree > Dignity.Baron ? degree : Dignity.Baron;
}

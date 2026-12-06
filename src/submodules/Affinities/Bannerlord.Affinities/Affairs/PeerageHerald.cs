using System;
using System.Collections.Generic;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Standing;
using Bannerlord.Affinities.Registry;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// Tells the player when his house comes to count as an earl's or greater by a title, and when it
/// falls back, in the words the ladder's own herald uses up to baron. The ladder stops at baron, so
/// everything at or below a baron's degree is the ladder's to proclaim, and this herald counts it
/// as a baron's: a knight who takes a county hears "from knight to baron" from the ladder and
/// "from baron to earl" from here. The degree he last saw is kept with the campaign, so a load
/// brings back what he knew and the first change after it is told whenever it comes. A save that
/// never held it gets its first look as the session starts, which says nothing.
/// </summary>
public sealed class PeerageHerald : ISavedState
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

    public string Key => "AffinitiesPeerageHerald";

    /// <summary>Announces a change of the house's degree above a baron's since the last look, if there was one.</summary>
    public void Proclaim(string clanId)
    {
        string? tidings = Observe(clanId);

        if (tidings is not null)
        {
            _notifier.AnnounceConsequence(tidings);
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

    /// <summary>
    /// Takes the first look at the house without a word, as when the campaign session starts. A
    /// herald who already knows the house from the save keeps what he knew, so a change made since
    /// is still told.
    /// </summary>
    public void TakeFirstLook(string clanId)
    {
        if (clanId != _clanId)
        {
            Observe(clanId);
        }
    }

    /// <summary>Forgets the house last seen, as when another campaign is loaded.</summary>
    public void Forget()
    {
        _clanId = null;
    }

    public List<string> Write() =>
        _clanId is null ? new List<string>() : new List<string> { _clanId, _degree.ToString() };

    public void Read(List<string> lines)
    {
        _clanId = null;

        if (lines.Count >= 2 && Enum.TryParse(lines[1], out Dignity degree))
        {
            _clanId = lines[0];
            _degree = degree;
        }
    }

    private static Dignity AtLeastABaron(Dignity degree) => degree > Dignity.Baron ? degree : Dignity.Baron;
}

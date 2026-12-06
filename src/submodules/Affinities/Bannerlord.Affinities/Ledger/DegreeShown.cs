using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Domain.Standing;

namespace Bannerlord.Affinities.Ledger;

/// <summary>
/// What the player is told he is: the degree his house counts as, the higher of his place on the
/// ladder and the peerage his house's title gives, so a baron whose house holds a county reads as
/// an earl, as every other house's degree is read. Who may enlist, who is dubbed and the lapse of
/// a barony still go by his own rung on the ladder.
/// </summary>
public sealed class DegreeShown
{
    private readonly DignityRoll _dignityRoll;
    private readonly Affinity _affinity;
    private readonly Names _names;

    public DegreeShown(DignityRoll dignityRoll, Affinity affinity, Names names)
    {
        _dignityRoll = dignityRoll;
        _affinity = affinity;
        _names = names;
    }

    public Dignity Of(string clanId) => _dignityRoll.Of(clanId);

    /// <summary>The line under the ledger's title: who he is, of what degree, and whose man.</summary>
    public string Headline(string heroName, string clanId)
    {
        string who = heroName + ", " + _names.Degree(Of(clanId)).ToLowerInvariant();
        string? lordClanId = _affinity.LordOf(clanId);

        return lordClanId is null
            ? who + ", no lord's man"
            : who + ", of the affinity of " + _names.Patron(lordClanId);
    }
}

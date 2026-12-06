using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Retaining;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// What the player is told when the fee his lord pays him follows his degree up or down at the
/// weekly review, so that it never changes without a word.
/// </summary>
public sealed class FeeWords
{
    private readonly Names _names;

    public FeeWords(Names names)
    {
        _names = names;
    }

    /// <summary>The tiding of the player's own fee re-rated, or null when it has not changed.</summary>
    public string? ToTheRetainer(Indenture reRated, int previousFee, Dignity degree)
    {
        if (reRated.AnnualFee == previousFee)
        {
            return null;
        }

        string moves = reRated.AnnualFee > previousFee ? " raises your fee to " : " lowers your fee to ";

        return _names.Patron(reRated.LordClanId) + moves + reRated.AnnualFee + " denars a year, as befits "
               + _names.ADegree(degree) + ".";
    }
}

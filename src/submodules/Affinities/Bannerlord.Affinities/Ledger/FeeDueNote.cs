using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Domain.Standing;

namespace Bannerlord.Affinities.Ledger;

/// <summary>
/// What a retainer's row on the Affinity page adds when the house has changed degree since its
/// fee was set, as a man just dubbed has: the fee is re-rated only at the weekly round, so until
/// then the row says what it will become. Empty while the fee is the fee of the house's degree.
/// </summary>
public sealed class FeeDueNote
{
    private readonly SealIndentureUseCase _sealIndentureUseCase;
    private readonly DignityRoll _dignityRoll;
    private readonly Names _names;

    public FeeDueNote(SealIndentureUseCase sealIndentureUseCase, DignityRoll dignityRoll, Names names)
    {
        _sealIndentureUseCase = sealIndentureUseCase;
        _dignityRoll = dignityRoll;
        _names = names;
    }

    public string For(Indenture indenture)
    {
        int fee = _sealIndentureUseCase.AnnualFeeOf(indenture.RetainerClanId);

        if (fee == indenture.AnnualFee)
        {
            return "";
        }

        string degree = _names.ADegree(_dignityRoll.Of(indenture.RetainerClanId));

        return " " + char.ToUpperInvariant(degree[0]) + degree.Substring(1) + "'s house now: at the next weekly round its fee becomes "
               + degree + "'s, " + fee + " a year.";
    }
}

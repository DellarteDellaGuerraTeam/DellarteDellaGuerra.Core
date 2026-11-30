using System.Collections.Generic;
using Bannerlord.Affinities.Domain.Retaining.Port;

namespace Bannerlord.Affinities.Domain.Retaining;

/// <summary>
/// A retainer's fee follows his degree. At the weekly review every indenture whose fee is not the
/// fee of the retained house's present degree is re-rated to it, whether the house has risen or
/// fallen, and whoever its lord is.
/// </summary>
public sealed class ReRateFeesUseCase
{
    private readonly IIndentureRepository _indentureRepository;
    private readonly SealIndentureUseCase _sealIndentureUseCase;

    public ReRateFeesUseCase(IIndentureRepository indentureRepository, SealIndentureUseCase sealIndentureUseCase)
    {
        _indentureRepository = indentureRepository;
        _sealIndentureUseCase = sealIndentureUseCase;
    }

    /// <summary>Returns the indentures as re-rated.</summary>
    public IReadOnlyList<Indenture> Execute()
    {
        var reRated = new List<Indenture>();

        foreach (Indenture indenture in _indentureRepository.GetAll())
        {
            int fee = _sealIndentureUseCase.AnnualFeeOf(indenture.RetainerClanId);

            if (fee == indenture.AnnualFee)
            {
                continue;
            }

            Indenture atTheNewFee = indenture with { AnnualFee = fee };
            _indentureRepository.Save(atTheNewFee);
            reRated.Add(atTheNewFee);
        }

        return reRated;
    }
}

using System.Collections.Generic;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Retaining.Port;

namespace Bannerlord.Affinities.Domain.Retaining;

/// <summary>
/// Retainers judge their lords: a house whose lord has lost his name for good lordship leaves his
/// service, and gives back the offices he gave it. One house can be left out, so that the
/// player's own indenture is the player's to end.
/// </summary>
public sealed class ReviewAffinitiesUseCase
{
    private readonly IIndentureRepository _indentureRepository;
    private readonly GoodLordship _goodLordship;
    private readonly RetainingRules _retainingRules;
    private readonly OfficeRegister _officeRegister;

    public ReviewAffinitiesUseCase(
        IIndentureRepository indentureRepository,
        GoodLordship goodLordship,
        RetainingRules retainingRules,
        OfficeRegister officeRegister)
    {
        _indentureRepository = indentureRepository;
        _goodLordship = goodLordship;
        _retainingRules = retainingRules;
        _officeRegister = officeRegister;
    }

    /// <summary>Returns the indentures that ended.</summary>
    public IReadOnlyList<Indenture> Execute(string? exemptRetainerClanId)
    {
        var ended = new List<Indenture>();

        foreach (Indenture indenture in _indentureRepository.GetAll())
        {
            if (indenture.RetainerClanId == exemptRetainerClanId)
            {
                continue;
            }

            if (_goodLordship.ScoreOf(indenture.LordClanId) >= _retainingRules.LeaveBelowGoodLordship)
            {
                continue;
            }

            _indentureRepository.Remove(indenture.RetainerClanId);
            _officeRegister.VacateGiftsOf(indenture.RetainerClanId, indenture.LordClanId);
            ended.Add(indenture);
        }

        return ended;
    }
}

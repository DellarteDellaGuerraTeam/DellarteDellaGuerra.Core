using System.Collections.Generic;
using Bannerlord.Affinities.Domain.Retaining.Port;

namespace Bannerlord.Affinities.Domain.Retaining;

/// <summary>
/// Retainers judge their lords: a house whose lord has lost his name for good lordship leaves his
/// service. One house can be left out, so that the player's own indenture is the player's to end.
/// </summary>
public sealed class ReviewAffinitiesUseCase
{
    private readonly IIndentureRepository _indentureRepository;
    private readonly GoodLordship _goodLordship;
    private readonly RetainingRules _retainingRules;

    public ReviewAffinitiesUseCase(
        IIndentureRepository indentureRepository,
        GoodLordship goodLordship,
        RetainingRules retainingRules)
    {
        _indentureRepository = indentureRepository;
        _goodLordship = goodLordship;
        _retainingRules = retainingRules;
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
            ended.Add(indenture);
        }

        return ended;
    }
}

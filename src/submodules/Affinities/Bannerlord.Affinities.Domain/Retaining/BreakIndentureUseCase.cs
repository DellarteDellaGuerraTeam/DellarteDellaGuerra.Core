using Bannerlord.Affinities.Domain.Retaining.Port;

namespace Bannerlord.Affinities.Domain.Retaining;

/// <summary>
/// Ends an indenture. A lord who casts a retainer off is thought the worse of; a retainer who
/// walks away costs the lord nothing.
/// </summary>
public sealed class BreakIndentureUseCase
{
    private readonly IIndentureRepository _indentureRepository;
    private readonly GoodLordship _goodLordship;

    public BreakIndentureUseCase(IIndentureRepository indentureRepository, GoodLordship goodLordship)
    {
        _indentureRepository = indentureRepository;
        _goodLordship = goodLordship;
    }

    /// <summary>Returns the indenture that ended, or null when the house served nobody.</summary>
    public Indenture? Execute(string retainerClanId, bool dismissedByLord)
    {
        Indenture? indenture = _indentureRepository.FindByRetainer(retainerClanId);

        if (indenture is null)
        {
            return null;
        }

        _indentureRepository.Remove(retainerClanId);

        if (dismissedByLord)
        {
            _goodLordship.Judge(indenture.LordClanId, LordshipEvent.RetainerDismissed);
        }

        return indenture;
    }
}

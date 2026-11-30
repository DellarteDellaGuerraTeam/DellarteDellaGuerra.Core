using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Retaining.Port;
using Bannerlord.Affinities.Domain.Service.Port;

namespace Bannerlord.Affinities.Domain.Retaining;

/// <summary>
/// Ends an indenture. A lord who casts a retainer off is thought the worse of; a retainer who
/// walks away costs the lord nothing, but loses the credit he had with him. Either way the
/// retainer gives back the offices that lord gave him.
/// </summary>
public sealed class BreakIndentureUseCase
{
    private readonly IIndentureRepository _indentureRepository;
    private readonly GoodLordship _goodLordship;
    private readonly OfficeRegister _officeRegister;
    private readonly IHouseholds _households;
    private readonly IFavourLedger _favourLedger;

    public BreakIndentureUseCase(
        IIndentureRepository indentureRepository,
        GoodLordship goodLordship,
        OfficeRegister officeRegister,
        IHouseholds households,
        IFavourLedger favourLedger)
    {
        _indentureRepository = indentureRepository;
        _goodLordship = goodLordship;
        _officeRegister = officeRegister;
        _households = households;
        _favourLedger = favourLedger;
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
        _officeRegister.VacateGiftsOf(retainerClanId, indenture.LordClanId);

        if (dismissedByLord)
        {
            _goodLordship.Judge(indenture.LordClanId, LordshipEvent.RetainerDismissed);
        }
        else
        {
            LoseTheLordsFavour(retainerClanId, indenture.LordClanId);
        }

        return indenture;
    }

    private void LoseTheLordsFavour(string retainerClanId, string lordClanId)
    {
        string? headId = _households.HeadOf(retainerClanId);

        if (headId is not null)
        {
            _favourLedger.Set(headId, lordClanId, 0);
        }
    }
}

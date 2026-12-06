using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Patronage;
using Bannerlord.Affinities.Domain.Retaining.Port;
using Bannerlord.Affinities.Domain.Service;

namespace Bannerlord.Affinities.Domain.Retaining;

/// <summary>
/// Ends an indenture. A lord who casts a retainer off is thought the worse of; a retainer who
/// walks away costs the lord nothing, but loses the credit he had with him. Either way the
/// retainer gives back the offices that lord gave him. A lord cannot cast off a house while his
/// word of a barony to it stands: he takes his word back first. The retainer's own walking away
/// is not barred.
/// </summary>
public sealed class BreakIndentureUseCase
{
    private readonly IIndentureRepository _indentureRepository;
    private readonly GoodLordship _goodLordship;
    private readonly OfficeRegister _officeRegister;
    private readonly IHouseholds _households;
    private readonly FavourBook _favourBook;
    private readonly PromiseBond _promiseBond;

    public BreakIndentureUseCase(
        IIndentureRepository indentureRepository,
        GoodLordship goodLordship,
        OfficeRegister officeRegister,
        IHouseholds households,
        FavourBook favourBook,
        PromiseBond promiseBond)
    {
        _indentureRepository = indentureRepository;
        _goodLordship = goodLordship;
        _officeRegister = officeRegister;
        _households = households;
        _favourBook = favourBook;
        _promiseBond = promiseBond;
    }

    /// <summary>
    /// Returns the indenture that ended, or null when nothing ended: the house served nobody, or
    /// its lord tried to cast it off while his word to it stands.
    /// </summary>
    public Indenture? Execute(string retainerClanId, bool dismissedByLord, float day)
    {
        Indenture? indenture = _indentureRepository.FindByRetainer(retainerClanId);

        if (indenture is null || (dismissedByLord && _promiseBond.Holds(retainerClanId)))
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
            LoseTheLordsFavour(retainerClanId, indenture.LordClanId, FavourCause.IndentureBroken, day);
        }

        return indenture;
    }

    /// <summary>
    /// Ends the indenture of a retainer who asked his lord for release and was granted it. It costs
    /// him what walking away costs, his offices and his favour, but the favour is written as lost
    /// to a release granted. Returns the indenture that ended, or null when the house served nobody.
    /// </summary>
    public Indenture? Release(string retainerClanId, float day)
    {
        Indenture? indenture = _indentureRepository.FindByRetainer(retainerClanId);

        if (indenture is null)
        {
            return null;
        }

        _indentureRepository.Remove(retainerClanId);
        _officeRegister.VacateGiftsOf(retainerClanId, indenture.LordClanId);
        LoseTheLordsFavour(retainerClanId, indenture.LordClanId, FavourCause.ReleaseGranted, day);

        return indenture;
    }

    private void LoseTheLordsFavour(string retainerClanId, string lordClanId, FavourCause cause, float day)
    {
        string? headId = _households.HeadOf(retainerClanId);

        if (headId is not null)
        {
            _favourBook.Move(headId, lordClanId, 0, cause, day);
        }
    }
}

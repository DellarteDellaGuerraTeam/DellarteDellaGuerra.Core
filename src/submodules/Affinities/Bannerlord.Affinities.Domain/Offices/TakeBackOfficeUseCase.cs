using Bannerlord.Affinities.Domain.Offices.Port;
using Bannerlord.Affinities.Domain.Retaining;

namespace Bannerlord.Affinities.Domain.Offices;

public enum TakeBackOfficeResult
{
    TakenBack,
    NoSuchOffice,
    NotHeld,
    OwnOffice,
    NotYourGrant
}

/// <summary>
/// A patron takes back an office he gave. The office falls vacant and he is thought the worse of,
/// whoever held it. What his name loses is no less than what rewarding a retainer earns, so giving
/// and taking back never raises it. He cannot take an office back from himself.
/// </summary>
public sealed class TakeBackOfficeUseCase
{
    private readonly IOfficeRepository _officeRepository;
    private readonly OfficeRegister _officeRegister;
    private readonly GoodLordship _goodLordship;

    public TakeBackOfficeUseCase(
        IOfficeRepository officeRepository,
        OfficeRegister officeRegister,
        GoodLordship goodLordship)
    {
        _officeRepository = officeRepository;
        _officeRegister = officeRegister;
        _goodLordship = goodLordship;
    }

    public TakeBackOfficeResult Execute(string patronId, string officeId)
    {
        Office? office = _officeRepository.Find(officeId);

        if (office is null)
        {
            return TakeBackOfficeResult.NoSuchOffice;
        }

        if (office.HolderClanId is null)
        {
            return TakeBackOfficeResult.NotHeld;
        }

        if (office.HolderClanId == patronId)
        {
            return TakeBackOfficeResult.OwnOffice;
        }

        if (office.GrantedByPatronId != patronId)
        {
            return TakeBackOfficeResult.NotYourGrant;
        }

        _officeRegister.Vacate(office);
        _goodLordship.Judge(patronId, LordshipEvent.OfficeTakenBack);

        return TakeBackOfficeResult.TakenBack;
    }
}

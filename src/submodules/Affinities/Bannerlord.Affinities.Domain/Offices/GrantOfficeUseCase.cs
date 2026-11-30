using System.Linq;
using Bannerlord.Affinities.Domain.Offices.Port;
using Bannerlord.Affinities.Domain.Retaining;

namespace Bannerlord.Affinities.Domain.Offices;

public enum GrantOfficeResult
{
    Granted,
    NoSuchOffice,
    NotVacant,
    NotYourGift,
    NotACandidate
}

/// <summary>
/// A patron gives a vacant office in his gift to a house of his own choosing, out of the houses
/// that could take it. When that house is his own retainer he is thought a better lord for it.
/// </summary>
public sealed class GrantOfficeUseCase
{
    private readonly IOfficeRepository _officeRepository;
    private readonly OfficePatrons _officePatrons;
    private readonly OfficeCandidates _officeCandidates;
    private readonly OfficeRegister _officeRegister;
    private readonly Affinity _affinity;
    private readonly GoodLordship _goodLordship;

    public GrantOfficeUseCase(
        IOfficeRepository officeRepository,
        OfficePatrons officePatrons,
        OfficeCandidates officeCandidates,
        OfficeRegister officeRegister,
        Affinity affinity,
        GoodLordship goodLordship)
    {
        _officeRepository = officeRepository;
        _officePatrons = officePatrons;
        _officeCandidates = officeCandidates;
        _officeRegister = officeRegister;
        _affinity = affinity;
        _goodLordship = goodLordship;
    }

    public GrantOfficeResult Execute(string patronId, string officeId, string clanId, float day)
    {
        Office? office = _officeRepository.Find(officeId);

        if (office is null)
        {
            return GrantOfficeResult.NoSuchOffice;
        }

        if (office.HolderClanId is not null)
        {
            return GrantOfficeResult.NotVacant;
        }

        if (_officePatrons.PatronOf(office) != patronId)
        {
            return GrantOfficeResult.NotYourGift;
        }

        if (!_officeCandidates.For(office, patronId).Contains(clanId))
        {
            return GrantOfficeResult.NotACandidate;
        }

        _officeRegister.Appoint(office, clanId, patronId, day);

        if (_affinity.LordOf(clanId) == patronId)
        {
            _goodLordship.Judge(patronId, LordshipEvent.RetainerRewarded);
        }

        return GrantOfficeResult.Granted;
    }
}

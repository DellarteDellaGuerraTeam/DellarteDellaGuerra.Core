using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Domain.Offices.Port;
using Bannerlord.Affinities.Domain.Service;
using Bannerlord.Affinities.Domain.Service.Port;

namespace Bannerlord.Affinities.Domain.Offices;

public enum PetitionResult
{
    Appointed,
    NoSuchOffice,
    NoPatron,
    OwnGift,
    AlreadyYours,
    RankTooLow,
    AbovePatron,
    TooManyOffices,
    PatronHostile,
    FavourTooLow,

    /// <summary>The patron turned the petitioner out of this office for neglect, and will not hear him for it yet.</summary>
    BarredForNeglect
}

/// <summary>
/// A hero asks a patron for an office. The patron wants the right degree and enough favour, and
/// more favour still before he turns a sitting officer out. Part of the favour is spent. No house
/// asks an office of a lesser one; a see has no degree, so the greatest may hold a see's office.
/// A patron does not hear a man for an office he turned him out of for neglect, until the bar is lifted.
/// </summary>
public sealed class PetitionOfficeUseCase
{
    private readonly IOfficeRepository _officeRepository;
    private readonly IFavourLedger _favourLedger;
    private readonly FavourBook _favourBook;
    private readonly OfficePatrons _officePatrons;
    private readonly OfficeRegister _officeRegister;
    private readonly OfficeCatalogue _officeCatalogue;
    private readonly ShireMap _shireMap;
    private readonly IPetitionBars _petitionBars;

    public PetitionOfficeUseCase(
        IOfficeRepository officeRepository,
        IFavourLedger favourLedger,
        FavourBook favourBook,
        OfficePatrons officePatrons,
        OfficeRegister officeRegister,
        OfficeCatalogue officeCatalogue,
        ShireMap shireMap,
        IPetitionBars petitionBars)
    {
        _petitionBars = petitionBars;
        _officeRepository = officeRepository;
        _favourLedger = favourLedger;
        _favourBook = favourBook;
        _officePatrons = officePatrons;
        _officeRegister = officeRegister;
        _officeCatalogue = officeCatalogue;
        _shireMap = shireMap;
    }

    /// <summary>The favour the patron wants for the office as it stands, vacant or filled.</summary>
    public int FavourNeededFor(Office office) =>
        _officeCatalogue.TermsOf(office.Kind).FavourNeeded
        + (office.HolderClanId is null ? 0 : _officeCatalogue.SupplantingMargin);

    /// <summary>The favour the petitioner spends when the office is given him.</summary>
    public int FavourSpentOn(Office office) => _officeCatalogue.TermsOf(office.Kind).FavourNeeded / 2;

    public PetitionResult Execute(string heroId, string clanId, string officeId, float day)
    {
        Office? office = _officeRepository.Find(officeId);

        if (office is null)
        {
            return PetitionResult.NoSuchOffice;
        }

        string? patronId = _officePatrons.PatronOf(office);
        PetitionResult? refusal = Refusal(heroId, clanId, office, patronId);

        if (refusal is not null)
        {
            return refusal.Value;
        }

        // Refusal checked that the office has a patron.
        int favour = _favourLedger.FavourWith(heroId, patronId!);
        _favourBook.Move(heroId, patronId!, favour - FavourSpentOn(office), FavourCause.Office, day);
        _officeRegister.Appoint(office, clanId, patronId!, day);

        return PetitionResult.Appointed;
    }

    /// <summary>Why the petition fails, or null when it would succeed.</summary>
    public PetitionResult? Refusal(string heroId, string clanId, Office office, string? patronId)
    {
        if (patronId is null)
        {
            return PetitionResult.NoPatron;
        }

        if (patronId == clanId)
        {
            return PetitionResult.OwnGift;
        }

        if (office.HolderClanId == clanId)
        {
            return PetitionResult.AlreadyYours;
        }

        if (!_officeRegister.IsOfRank(clanId, office.Kind))
        {
            return PetitionResult.RankTooLow;
        }

        if (!_shireMap.IsSee(patronId) && !_officeRegister.WouldServeUnder(clanId, patronId))
        {
            return PetitionResult.AbovePatron;
        }

        if (!_officeRegister.HasRoomFor(clanId))
        {
            return PetitionResult.TooManyOffices;
        }

        if (_officeRegister.IsAtWarWith(clanId, patronId))
        {
            return PetitionResult.PatronHostile;
        }

        if (_petitionBars.BarredUntil(clanId, office.Id, patronId) is not null)
        {
            return PetitionResult.BarredForNeglect;
        }

        if (_favourLedger.FavourWith(heroId, patronId) < FavourNeededFor(office))
        {
            return PetitionResult.FavourTooLow;
        }

        return null;
    }
}

using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Offices.Port;

namespace Bannerlord.Affinities.Affairs;

/// <summary>The player's offices: petitioning a patron, resigning, and courting a bishop's see.</summary>
public sealed class OfficeAffairs
{
    private readonly CampaignLookup _campaignLookup;
    private readonly IOfficeRepository _officeRepository;
    private readonly OfficePatrons _officePatrons;
    private readonly OfficeRegister _officeRegister;
    private readonly OfficeCatalogue _officeCatalogue;
    private readonly PetitionOfficeUseCase _petitionOfficeUseCase;
    private readonly MakeOfferingUseCase _makeOfferingUseCase;
    private readonly Names _names;

    public OfficeAffairs(
        CampaignLookup campaignLookup,
        IOfficeRepository officeRepository,
        OfficePatrons officePatrons,
        OfficeRegister officeRegister,
        OfficeCatalogue officeCatalogue,
        PetitionOfficeUseCase petitionOfficeUseCase,
        MakeOfferingUseCase makeOfferingUseCase,
        Names names)
    {
        _campaignLookup = campaignLookup;
        _officeRepository = officeRepository;
        _officePatrons = officePatrons;
        _officeRegister = officeRegister;
        _officeCatalogue = officeCatalogue;
        _petitionOfficeUseCase = petitionOfficeUseCase;
        _makeOfferingUseCase = makeOfferingUseCase;
        _names = names;
    }

    public int OfferingCost => _makeOfferingUseCase.Cost;

    public string? PatronOf(Office office) => _officePatrons.PatronOf(office);

    public int FavourNeededFor(Office office) => _petitionOfficeUseCase.FavourNeededFor(office);

    public int FavourSpentOn(Office office) => _petitionOfficeUseCase.FavourSpentOn(office);

    /// <summary>The days until the see will notice another offering of the player's.</summary>
    public int OfferingWait(string seeId) =>
        _makeOfferingUseCase.DaysToWait(_campaignLookup.PlayerHeroId!, seeId, _campaignLookup.Today);

    /// <summary>Why the player's petition for the office would fail, or null when it would succeed.</summary>
    public string? WhyNotPetition(Office office)
    {
        PetitionResult? refusal = _petitionOfficeUseCase.Refusal(
            _campaignLookup.PlayerHeroId!, _campaignLookup.PlayerClanId!, office, PatronOf(office));

        return refusal is null ? null : Refusal(refusal.Value, office);
    }

    public Outcome Petition(string officeId)
    {
        Office? office = _officeRepository.Find(officeId);
        PetitionResult result = _petitionOfficeUseCase.Execute(
            _campaignLookup.PlayerHeroId!, _campaignLookup.PlayerClanId!, officeId, _campaignLookup.Today);

        return result == PetitionResult.Appointed
            ? new Outcome(true, "You are appointed " + _names.Office(office!) + ". It costs you "
                                + FavourSpentOn(office!) + " favour with " + _names.Patron(PatronOf(office!)) + ".")
            : new Outcome(false, office is null ? "There is no such office." : Refusal(result, office));
    }

    public Outcome Resign(string officeId)
    {
        Office? office = _officeRepository.Find(officeId);

        if (office is null || office.HolderClanId != _campaignLookup.PlayerClanId)
        {
            return new Outcome(false, "That office is not yours to resign.");
        }

        _officeRegister.Vacate(office);

        return new Outcome(true, "You resign as " + _names.Office(office) + ".");
    }

    public Outcome MakeOffering(string seeId)
    {
        OfferingResult result = _makeOfferingUseCase.Execute(_campaignLookup.PlayerHeroId!, seeId, _campaignLookup.Today);

        return result == OfferingResult.Offered
            ? new Outcome(true, "You make an offering of " + OfferingCost + " denars to " + _names.Patron(seeId) + ".")
            : result == OfferingResult.TooSoon
                ? new Outcome(false, "Your last offering is fresh in mind. Another will be noticed in " + OfferingWait(seeId) + " days.")
            : result == OfferingResult.CannotAfford
                ? new Outcome(false, "An offering worth the bishop's notice is " + OfferingCost + " denars.")
                : new Outcome(false, "There is no see here to make an offering to.");
    }

    private string Refusal(PetitionResult result, Office office) =>
        result == PetitionResult.NoPatron ? "The office is in nobody's gift." :
        result == PetitionResult.OwnGift ? "The office is in your own gift." :
        result == PetitionResult.AlreadyYours ? "You hold this office already." :
        result == PetitionResult.RankTooLow ? "It asks for " + _names.ADegree(_officeCatalogue.TermsOf(office.Kind).MinimumRank) + " or better." :
        result == PetitionResult.TooManyOffices ? "You hold as many offices as one man may." :
        result == PetitionResult.PatronHostile ? "You are at war with its patron." :
        result == PetitionResult.FavourTooLow ? "It asks favour of " + FavourNeededFor(office) + "." :
        "There is no such office.";
}

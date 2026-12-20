using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Offices.Port;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Domain.Talk;
using Bannerlord.Affinities.Domain.Talk.Port;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// The player's offices: petitioning a patron, resigning, courting a bishop's see, and giving and
/// taking back the offices in his own gift.
/// </summary>
public sealed class OfficeAffairs
{
    private readonly CampaignLookup _campaignLookup;
    private readonly IOfficeRepository _officeRepository;
    private readonly OfficePatrons _officePatrons;
    private readonly OfficeRegister _officeRegister;
    private readonly OfficeCatalogue _officeCatalogue;
    private readonly PetitionOfficeUseCase _petitionOfficeUseCase;
    private readonly GrantOfficeUseCase _grantOfficeUseCase;
    private readonly TakeBackOfficeUseCase _takeBackOfficeUseCase;
    private readonly MakeOfferingUseCase _makeOfferingUseCase;
    private readonly GoodLordship _goodLordship;
    private readonly Names _names;
    private readonly IRumourMill _rumourMill;
    private readonly IPetitionBars _petitionBars;

    public OfficeAffairs(
        CampaignLookup campaignLookup,
        IOfficeRepository officeRepository,
        OfficePatrons officePatrons,
        OfficeRegister officeRegister,
        OfficeCatalogue officeCatalogue,
        PetitionOfficeUseCase petitionOfficeUseCase,
        GrantOfficeUseCase grantOfficeUseCase,
        TakeBackOfficeUseCase takeBackOfficeUseCase,
        MakeOfferingUseCase makeOfferingUseCase,
        GoodLordship goodLordship,
        Names names,
        IRumourMill rumourMill,
        IPetitionBars petitionBars)
    {
        _petitionBars = petitionBars;
        _campaignLookup = campaignLookup;
        _officeRepository = officeRepository;
        _officePatrons = officePatrons;
        _officeRegister = officeRegister;
        _officeCatalogue = officeCatalogue;
        _petitionOfficeUseCase = petitionOfficeUseCase;
        _grantOfficeUseCase = grantOfficeUseCase;
        _takeBackOfficeUseCase = takeBackOfficeUseCase;
        _makeOfferingUseCase = makeOfferingUseCase;
        _goodLordship = goodLordship;
        _names = names;
        _rumourMill = rumourMill;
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

        if (result == PetitionResult.Appointed)
        {
            _rumourMill.Spread(
                RumourKind.OfficeGiven, _campaignLookup.Today, _campaignLookup.PlayerClanId!, PatronOf(office!),
                office!.SeatId, office.Id);
        }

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

    /// <summary>Gives a vacant office in the player's gift to the house.</summary>
    public Outcome Grant(string officeId, string clanId)
    {
        string playerClanId = _campaignLookup.PlayerClanId!;
        Office? office = _officeRepository.Find(officeId);
        int nameBefore = _goodLordship.ScoreOf(playerClanId);
        GrantOfficeResult result = _grantOfficeUseCase.Execute(playerClanId, officeId, clanId, _campaignLookup.Today);

        if (result != GrantOfficeResult.Granted)
        {
            return new Outcome(false,
                result == GrantOfficeResult.NoSuchOffice ? "There is no such office." :
                result == GrantOfficeResult.NotVacant ? "The office is not vacant." :
                result == GrantOfficeResult.NotYourGift ? "The office is not in your gift." :
                "That house cannot take the office from your hand.");
        }

        int nameAfter = _goodLordship.ScoreOf(playerClanId);
        _rumourMill.Spread(RumourKind.OfficeGiven, _campaignLookup.Today, clanId, playerClanId, office!.SeatId, office.Id);

        return new Outcome(true, "You give " + _names.Patron(clanId) + " the office of " + _names.Office(office!) + "."
                                 + (nameAfter > nameBefore
                                     ? " Rewarding your own man raises your name for good lordship to " + nameAfter + "."
                                     : ""));
    }

    /// <summary>Takes back an office the player gave.</summary>
    public Outcome TakeBack(string officeId)
    {
        string playerClanId = _campaignLookup.PlayerClanId!;
        Office? office = _officeRepository.Find(officeId);
        int nameBefore = _goodLordship.ScoreOf(playerClanId);
        TakeBackOfficeResult result = _takeBackOfficeUseCase.Execute(playerClanId, officeId);

        if (result != TakeBackOfficeResult.TakenBack)
        {
            return new Outcome(false,
                result == TakeBackOfficeResult.NoSuchOffice ? "There is no such office." :
                result == TakeBackOfficeResult.NotHeld ? "Nobody holds that office." :
                result == TakeBackOfficeResult.OwnOffice ? "You hold that office yourself." :
                "That office was not given by you.");
        }

        _rumourMill.Spread(
            RumourKind.OfficeTakenBack, _campaignLookup.Today, office!.HolderClanId!, playerClanId, office.SeatId, office.Id);

        return new Outcome(true, "You take back the office of " + _names.Office(office!) + " from "
                                 + _names.Patron(office!.HolderClanId) + ". Your name for good lordship falls from "
                                 + nameBefore + " to " + _goodLordship.ScoreOf(playerClanId) + ".");
    }

    public Outcome MakeOffering(string seeId)
    {
        OfferingResult result = _makeOfferingUseCase.Execute(_campaignLookup.PlayerHeroId!, seeId, _campaignLookup.Today);

        return result == OfferingResult.Offered
            ? new Outcome(true, "You make an offering of " + OfferingCost + " denars to " + _names.Patron(seeId) + ".")
            : result == OfferingResult.TooSoon
                ? new Outcome(false, "Your last offering is fresh in mind. Another will be noticed in " + OfferingWait(seeId) + " days.")
            : result == OfferingResult.CannotAfford
                ? new Outcome(false, "An offering worth the see's notice is " + OfferingCost + " denars.")
                : new Outcome(false, "There is no see here to make an offering to.");
    }

    private string Refusal(PetitionResult result, Office office) =>
        result == PetitionResult.NoPatron ? "The office is in nobody's gift." :
        result == PetitionResult.OwnGift ? "The office is in your own gift." :
        result == PetitionResult.AlreadyYours ? "You hold this office already." :
        result == PetitionResult.RankTooLow ? "It asks for " + _names.ADegree(_officeCatalogue.TermsOf(office.Kind).MinimumRank) + " or better." :
        result == PetitionResult.AbovePatron ? "Your house stands above its patron's." :
        result == PetitionResult.TooManyOffices ? "You hold as many offices as one man may." :
        result == PetitionResult.PatronHostile ? "You are at war with its patron." :
        result == PetitionResult.FavourTooLow ? "It asks favour of " + FavourNeededFor(office) + "." :
        result == PetitionResult.BarredForNeglect ? Barred(office) :
        "There is no such office.";

    /// <summary>"York turned you out of it for neglect, and will not hear you for it until Spring 3, 1472."</summary>
    private string Barred(Office office)
    {
        string? patronId = PatronOf(office);
        float? until = patronId is null ? null : _petitionBars.BarredUntil(_campaignLookup.PlayerClanId!, office.Id, patronId);

        return _names.Patron(patronId) + " turned you out of it for neglect, and will not hear you for it"
               + (until is null ? " again yet." : " until " + _names.Date(until.Value) + ".");
    }
}

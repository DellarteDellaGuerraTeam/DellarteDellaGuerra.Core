using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Estates;
using Bannerlord.Affinities.Domain.Estates.Port;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Patronage;
using Bannerlord.Affinities.Domain.Retaining.Port;
using Bannerlord.Affinities.Domain.Service;
using Bannerlord.Affinities.Domain.Service.Port;
using Bannerlord.Affinities.Domain.Standing;
using Bannerlord.Affinities.Domain.Standing.Port;

namespace Bannerlord.Affinities.Domain.Inheritance;

/// <summary>What became of a dead man's estate.</summary>
public readonly struct SuccessionOutcome
{
    public SuccessionOutcome(Dignity heirRank, int inLivery, int inWardship, int escheated, int officesLost)
    {
        HeirRank = heirRank;
        InLivery = inLivery;
        InWardship = inWardship;
        Escheated = escheated;
        OfficesLost = officesLost;
    }

    public Dignity HeirRank { get; }
    public int InLivery { get; }
    public int InWardship { get; }
    public int Escheated { get; }
    public int OfficesLost { get; }
}

/// <summary>
/// The head of a house that climbed the ladder dies. His degree passes on as far as blood carries
/// it, or all the way when the house still holds a title, and half his credit with each patron. A
/// lord's open promise of a barony passes to the heir. What was his in person ends: his offices, his
/// indenture, his enlistment. His manors fall in to the lord of each village: a grown heir must
/// sue out livery to have them, a child's lands are held in wardship, and with no heir they
/// escheat. A manor in a village the house itself lords over stays where it is.
/// </summary>
public sealed class SuccessionUseCase
{
    private readonly IStandingRepository _standingRepository;
    private readonly IManorRepository _manorRepository;
    private readonly IIndentureRepository _indentureRepository;
    private readonly IEnlistmentRepository _enlistmentRepository;
    private readonly IFavourLedger _favourLedger;
    private readonly FavourBook _favourBook;
    private readonly IServiceRoll _serviceRoll;
    private readonly ISeats _seats;
    private readonly IPeerage _peerage;
    private readonly StandingLadder _standingLadder;
    private readonly OfficeRegister _officeRegister;
    private readonly InheritanceRules _inheritanceRules;
    private readonly PassOnPromisesUseCase _passOnPromisesUseCase;

    public SuccessionUseCase(
        IStandingRepository standingRepository,
        IManorRepository manorRepository,
        IIndentureRepository indentureRepository,
        IEnlistmentRepository enlistmentRepository,
        IFavourLedger favourLedger,
        FavourBook favourBook,
        IServiceRoll serviceRoll,
        ISeats seats,
        IPeerage peerage,
        StandingLadder standingLadder,
        OfficeRegister officeRegister,
        InheritanceRules inheritanceRules,
        PassOnPromisesUseCase passOnPromisesUseCase)
    {
        _standingRepository = standingRepository;
        _manorRepository = manorRepository;
        _indentureRepository = indentureRepository;
        _enlistmentRepository = enlistmentRepository;
        _favourLedger = favourLedger;
        _favourBook = favourBook;
        _serviceRoll = serviceRoll;
        _seats = seats;
        _peerage = peerage;
        _standingLadder = standingLadder;
        _officeRegister = officeRegister;
        _inheritanceRules = inheritanceRules;
        _passOnPromisesUseCase = passOnPromisesUseCase;
    }

    /// <summary>The heir is null when the house has nobody left to inherit.</summary>
    public SuccessionOutcome Execute(string deceasedHeroId, string clanId, string? heirHeroId, float heirAge, float day)
    {
        Dignity heirRank = HeirRank(deceasedHeroId, clanId);
        PassOnThePerson(deceasedHeroId, heirHeroId, heirRank, day);

        _enlistmentRepository.Remove(deceasedHeroId);
        _indentureRepository.Remove(clanId);
        int officesLost = _officeRegister.VacateAllOf(clanId);

        int inLivery = 0;
        int inWardship = 0;
        int escheated = 0;

        foreach (Manor manor in _manorRepository.HeldBy(clanId))
        {
            string? lordClanId = _seats.LordClanOf(manor.VillageId);

            if (manor.IsDemesne || manor.Status != ManorStatus.Held || lordClanId is null || lordClanId == clanId)
            {
                continue;
            }

            if (heirHeroId is null)
            {
                _manorRepository.Save(manor with { HolderClanId = lordClanId, HostileSinceDay = null });
                escheated++;
                continue;
            }

            bool isOfAge = heirAge >= _inheritanceRules.AgeOfMajority;
            _manorRepository.Save(manor with
            {
                Status = isOfAge ? ManorStatus.InLivery : ManorStatus.InWardship,
                GuardianClanId = lordClanId,
                LiveryServiceBaseline = _serviceRoll.DaysServed(heirHeroId, lordClanId)
            });
            inLivery += isOfAge ? 1 : 0;
            inWardship += isOfAge ? 0 : 1;
        }

        return new SuccessionOutcome(heirRank, inLivery, inWardship, escheated, officesLost);
    }

    private Dignity HeirRank(string deceasedHeroId, string clanId) =>
        _peerage.PeerageOf(clanId) is not null
            ? Dignity.Baron
            : _inheritanceRules.HeirRankFor(_standingLadder.RankOf(deceasedHeroId));

    private void PassOnThePerson(string deceasedHeroId, string? heirHeroId, Dignity heirRank, float day)
    {
        if (heirHeroId is not null)
        {
            _standingLadder.Place(heirHeroId, heirRank, day);
            _passOnPromisesUseCase.Execute(deceasedHeroId, heirHeroId);

            foreach (string patronId in _favourLedger.PatronsOf(deceasedHeroId))
            {
                _favourBook.Move(
                    heirHeroId, patronId, _favourLedger.FavourWith(deceasedHeroId, patronId) / 2, FavourCause.Inheritance, day);
            }
        }

        _standingRepository.Remove(deceasedHeroId);
    }
}

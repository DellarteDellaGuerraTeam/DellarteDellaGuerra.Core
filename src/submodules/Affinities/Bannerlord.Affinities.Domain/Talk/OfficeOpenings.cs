using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Offices.Port;

namespace Bannerlord.Affinities.Domain.Talk;

/// <summary>
/// The vacant offices a man could ask for: those whose petition would be granted, or refused only
/// for want of favour, which he can still earn. The weightiest office comes first.
/// </summary>
public sealed class OfficeOpenings
{
    private readonly IOfficeRepository _officeRepository;
    private readonly OfficePatrons _officePatrons;
    private readonly OfficeCatalogue _officeCatalogue;
    private readonly PetitionOfficeUseCase _petitionOfficeUseCase;

    public OfficeOpenings(
        IOfficeRepository officeRepository,
        OfficePatrons officePatrons,
        OfficeCatalogue officeCatalogue,
        PetitionOfficeUseCase petitionOfficeUseCase)
    {
        _officeRepository = officeRepository;
        _officePatrons = officePatrons;
        _officeCatalogue = officeCatalogue;
        _petitionOfficeUseCase = petitionOfficeUseCase;
    }

    /// <summary>The vacant offices in the patron's gift the man could ask for.</summary>
    public IReadOnlyList<Opening> InTheGiftOf(string patronId, string heroId, string clanId) =>
        Open(_officeRepository.GetAll(), heroId, clanId)
            .Where(opening => opening.PatronId == patronId)
            .Select(opening => opening with { Kind = OpeningKind.OfficeInHisGift })
            .ToList();

    /// <summary>The vacant offices of the shire the man could ask for, leaving out one patron's.</summary>
    public IReadOnlyList<Opening> OfTheShire(string shireId, string heroId, string clanId, string exceptPatronId) =>
        Open(_officeRepository.InShire(shireId), heroId, clanId)
            .Where(opening => opening.PatronId != exceptPatronId)
            .ToList();

    private IEnumerable<Opening> Open(IReadOnlyList<Office> offices, string heroId, string clanId) =>
        offices
            .Where(office => office.HolderClanId is null)
            .OrderByDescending(office => _officeCatalogue.TermsOf(office.Kind).Power)
            .ThenBy(office => office.Id, System.StringComparer.Ordinal)
            .Select(office => (Office: office, PatronId: _officePatrons.PatronOf(office)))
            .Where(pair => IsWithinReach(_petitionOfficeUseCase.Refusal(heroId, clanId, pair.Office, pair.PatronId)))
            .Select(pair => new Opening(
                OpeningKind.OfficeOfTheShire, pair.PatronId, pair.Office.Id,
                _petitionOfficeUseCase.FavourNeededFor(pair.Office)));

    private static bool IsWithinReach(PetitionResult? refusal) =>
        refusal is null || refusal == PetitionResult.FavourTooLow;
}

using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Offices.Port;

namespace Bannerlord.Affinities.Seen;

/// <summary>
/// Reads every office of a place and of the shire it lies in, and weighs each vacant one for the
/// player's petition, for the answer to "Ask who holds office here".
/// </summary>
public sealed class WhoHoldsFactsReader
{
    private readonly ShireMap _shireMap;
    private readonly IOfficeRepository _officeRepository;
    private readonly OfficeHeldReader _officeHeldReader;
    private readonly IPetitionCheck _petitionCheck;
    private readonly Names _names;

    public WhoHoldsFactsReader(
        ShireMap shireMap,
        IOfficeRepository officeRepository,
        OfficeHeldReader officeHeldReader,
        IPetitionCheck petitionCheck,
        Names names)
    {
        _shireMap = shireMap;
        _officeRepository = officeRepository;
        _officeHeldReader = officeHeldReader;
        _petitionCheck = petitionCheck;
        _names = names;
    }

    public WhoHoldsFacts Read(string settlementId, string? playerClanId)
    {
        string placeName = _names.Settlement(settlementId);
        Shire? shire = _shireMap.ShireOf(settlementId);

        if (shire is null)
        {
            return new WhoHoldsFacts(placeName, null, null, null, new List<OfficeHeld>(), new List<OfficeHeld>());
        }

        IReadOnlyList<Office> offices = _officeRepository.InShire(shire.Id);
        string? governorId = _shireMap.GovernorOf(shire);

        return new WhoHoldsFacts(
            placeName,
            shire.Name,
            _names.Government(shire),
            governorId is null ? null : _names.Patron(governorId),
            Weighed(offices.Where(_officeHeldReader.IsOfTheShire), playerClanId),
            Weighed(offices.Where(office => _officeHeldReader.IsOfThePlace(office, settlementId)), playerClanId));
    }

    private List<OfficeHeld> Weighed(IEnumerable<Office> offices, string? playerClanId) =>
        _officeHeldReader.GreatestFirst(offices)
            .Select(office => _officeHeldReader.ReadForPetition(office, playerClanId, _petitionCheck))
            .ToList();
}

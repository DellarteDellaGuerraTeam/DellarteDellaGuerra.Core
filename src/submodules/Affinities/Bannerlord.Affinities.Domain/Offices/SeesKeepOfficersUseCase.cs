using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Domain.Offices.Port;

namespace Bannerlord.Affinities.Domain.Offices;

/// <summary>
/// An officer whose office has come into a see's gift keeps his place, and holds it of the see
/// from then on: the see pays his fee and he serves at its pleasure. An office comes to a see when
/// its village is made church land, or under a save made before the bailiffs of church land
/// answered to the sees. This runs after the survey on every load. Without it the day's review
/// would empty the office, as one whose gift has passed to another.
/// </summary>
public sealed class SeesKeepOfficersUseCase
{
    private readonly IOfficeRepository _officeRepository;
    private readonly OfficePatrons _officePatrons;
    private readonly ShireMap _shireMap;

    public SeesKeepOfficersUseCase(IOfficeRepository officeRepository, OfficePatrons officePatrons, ShireMap shireMap)
    {
        _officeRepository = officeRepository;
        _officePatrons = officePatrons;
        _shireMap = shireMap;
    }

    /// <summary>Returns how many officers were kept.</summary>
    public int Execute()
    {
        int kept = 0;

        foreach (Office office in _officeRepository.GetAll())
        {
            string? patronId = _officePatrons.PatronOf(office);

            if (office.HolderClanId is null || patronId is null || patronId == office.GrantedByPatronId)
            {
                continue;
            }

            if (_shireMap.IsSee(patronId))
            {
                _officeRepository.Save(office with { GrantedByPatronId = patronId });
                kept++;
            }
        }

        return kept;
    }
}

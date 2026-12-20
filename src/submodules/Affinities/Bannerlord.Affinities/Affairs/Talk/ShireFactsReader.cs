using System.Linq;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Offices.Port;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// Reads who rules a shire: its government and governor, its sheriff and justice, and the
/// balance of power, the dominant house and the next two, or the three greatest when none rules.
/// </summary>
public sealed class ShireFactsReader
{
    private readonly ShireMap _shireMap;
    private readonly RegionalPower _regionalPower;
    private readonly IOfficeRepository _officeRepository;
    private readonly Names _names;

    public ShireFactsReader(ShireMap shireMap, RegionalPower regionalPower, IOfficeRepository officeRepository, Names names)
    {
        _shireMap = shireMap;
        _regionalPower = regionalPower;
        _officeRepository = officeRepository;
        _names = names;
    }

    public ShireFacts? Read(string? shireId)
    {
        Shire? shire = shireId is null ? null : _shireMap.Find(shireId);

        if (shire is null)
        {
            return null;
        }

        ShirePower power = _regionalPower.Assess(shire);
        int skipped = power.DominantClanId is null ? 0 : 1;
        var greatest = power.Houses.Skip(skipped).Take(3 - skipped).Select(house => _names.Patron(house.ClanId)).ToList();
        string government = _names.Government(shire);

        return new ShireFacts(
            shire.Name,
            "a " + char.ToLowerInvariant(government[0]) + government.Substring(1),
            _names.Patron(_shireMap.GovernorOf(shire)),
            Holder(shire.Id, OfficeKind.Sheriff),
            Holder(shire.Id, OfficeKind.JusticeOfThePeace),
            power.DominantClanId is null ? null : _names.Patron(power.DominantClanId),
            greatest);
    }

    private string? Holder(string shireId, OfficeKind kind)
    {
        Office? office = _officeRepository.InShire(shireId).FirstOrDefault(each => each.Kind == kind);

        return office?.HolderClanId is null ? null : _names.Patron(office.HolderClanId);
    }
}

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

    public ShireFacts? Read(string? shireId, string? playerClanId = null)
    {
        Shire? shire = shireId is null ? null : _shireMap.Find(shireId);

        if (shire is null)
        {
            return null;
        }

        ShirePower power = _regionalPower.Assess(shire);
        int skipped = power.DominantClanId is null ? 0 : 1;
        var greatest = power.Houses.Skip(skipped).Take(3 - skipped).Select(house => House(house.ClanId, playerClanId)).ToList();
        string government = _names.Government(shire);
        string? governorId = _shireMap.GovernorOf(shire);
        string? sheriffId = HolderId(shire.Id, OfficeKind.Sheriff);
        string? justiceId = HolderId(shire.Id, OfficeKind.JusticeOfThePeace);

        return new ShireFacts(
            shire.Name,
            "a " + char.ToLowerInvariant(government[0]) + government.Substring(1),
            governorId is not null && governorId == playerClanId ? "you" : _names.Patron(governorId),
            sheriffId is null ? null : _names.Patron(sheriffId),
            justiceId is null ? null : _names.Patron(justiceId),
            power.DominantClanId is null ? null : House(power.DominantClanId, playerClanId),
            greatest,
            SheriffIsYou: sheriffId is not null && sheriffId == playerClanId,
            JusticeIsYou: justiceId is not null && justiceId == playerClanId);
    }

    private string House(string clanId, string? playerClanId) => clanId == playerClanId ? ShireWords.YourHouse : _names.Patron(clanId);

    private string? HolderId(string shireId, OfficeKind kind) =>
        _officeRepository.InShire(shireId).FirstOrDefault(each => each.Kind == kind)?.HolderClanId;
}

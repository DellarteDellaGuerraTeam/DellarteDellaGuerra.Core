using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Offices.Port;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// The offices a house gives back to the player when it leaves his service or is cast off: those
/// it held of his gift. Leaving empties them, so they are noted before the round that may end an
/// indenture, and told after the tiding of the leaving: one office by name, more by their number.
/// </summary>
public sealed class OfficesGivenBack
{
    private readonly IOfficeRepository _officeRepository;
    private readonly Notifier _notifier;
    private readonly Names _names;

    public OfficesGivenBack(IOfficeRepository officeRepository, Notifier notifier, Names names)
    {
        _officeRepository = officeRepository;
        _notifier = notifier;
        _names = names;
    }

    /// <summary>The offices each house holds of the lord's gift today, by house.</summary>
    public IReadOnlyDictionary<string, IReadOnlyList<Office>> Note(string? lordClanId) =>
        lordClanId is null
            ? new Dictionary<string, IReadOnlyList<Office>>()
            : _officeRepository.GetAll()
                .Where(office => office.HolderClanId is not null && office.GrantedByPatronId == lordClanId)
                .GroupBy(office => office.HolderClanId!)
                .ToDictionary(gifts => gifts.Key, gifts => (IReadOnlyList<Office>)gifts.ToList());

    /// <summary>Tells the player what the house that left gave up of his gift; nothing when it held nothing.</summary>
    public void Tell(IReadOnlyDictionary<string, IReadOnlyList<Office>> noted, string retainerClanId)
    {
        string? tiding = Tiding(noted, retainerClanId);

        if (tiding is not null)
        {
            _notifier.Announce(tiding);
        }
    }

    /// <summary>The tiding that follows the house's leaving, or null when it held nothing of the player's gift.</summary>
    public string? Tiding(IReadOnlyDictionary<string, IReadOnlyList<Office>> noted, string retainerClanId)
    {
        IReadOnlyList<Office> offices = noted.TryGetValue(retainerClanId, out IReadOnlyList<Office>? gifts)
            ? gifts
            : new List<Office>();

        return offices.Count == 0 ? null : _names.Patron(retainerClanId) + " gives up " + What(offices) + ".";
    }

    /// <summary>What a house cast off gives back with the player's livery: the livery alone, or the offices with it.</summary>
    public string WithTheLivery(IReadOnlyList<Office> offices) =>
        offices.Count == 0 ? "They give back your livery." : "They give back your livery and " + What(offices) + ".";

    private string What(IReadOnlyList<Office> offices) =>
        offices.Count == 1
            ? "the office of " + _names.Office(offices[0])
            : "the " + offices.Count + " offices you gave them";
}

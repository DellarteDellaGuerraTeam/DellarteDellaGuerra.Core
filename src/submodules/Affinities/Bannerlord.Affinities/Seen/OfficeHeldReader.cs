using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Offices;

namespace Bannerlord.Affinities.Seen;

/// <summary>
/// Tells of an office as the map does: who holds it and whose gift it is today. The gift is the
/// patron's who appoints to it now, as the Offices page names him, not whoever gave it once.
/// </summary>
public sealed class OfficeHeldReader
{
    private readonly OfficePatrons _officePatrons;
    private readonly OfficeCatalogue _officeCatalogue;
    private readonly Names _names;

    public OfficeHeldReader(OfficePatrons officePatrons, OfficeCatalogue officeCatalogue, Names names)
    {
        _officePatrons = officePatrons;
        _officeCatalogue = officeCatalogue;
        _names = names;
    }

    public OfficeHeld Read(Office office, string? playerClanId)
    {
        string? patronId = _officePatrons.PatronOf(office);

        return new OfficeHeld(
            office.Id,
            office.Kind,
            _names.Office(office),
            office.HolderClanId is null ? null : _names.Patron(office.HolderClanId),
            playerClanId is not null && office.HolderClanId == playerClanId,
            patronId is null ? null : _names.Patron(patronId),
            playerClanId is not null && patronId == playerClanId);
    }

    /// <summary>The same, and for a vacant office whether the player may petition for it and at what cost.</summary>
    public OfficeHeld ReadForPetition(Office office, string? playerClanId, IPetitionCheck petitionCheck)
    {
        OfficeHeld held = Read(office, playerClanId);

        return held.IsVacant
            ? held with { Refusal = petitionCheck.WhyNot(office), FavourSpent = petitionCheck.FavourSpentOn(office) }
            : held;
    }

    /// <summary>
    /// Whether the office belongs to the shire (a sheriff, a justice, a warden) rather than to one place.
    /// Told by kind, since a shire seated at a town shares that town's id.
    /// </summary>
    public bool IsOfTheShire(Office office) =>
        office.Kind == OfficeKind.Sheriff
        || office.Kind == OfficeKind.JusticeOfThePeace
        || office.Kind == OfficeKind.WardenOfTheMarches;

    /// <summary>Whether the office is a bailiff's, steward's or constable's of this very place.</summary>
    public bool IsOfThePlace(Office office, string settlementId) =>
        !IsOfTheShire(office) && office.SeatId == settlementId;

    /// <summary>Offices greatest first, as the fee measures them, then by name.</summary>
    public IEnumerable<Office> GreatestFirst(IEnumerable<Office> offices) =>
        offices
            .OrderByDescending(office => _officeCatalogue.TermsOf(office.Kind).AnnualFee)
            .ThenBy(office => office.Id, System.StringComparer.Ordinal);
}

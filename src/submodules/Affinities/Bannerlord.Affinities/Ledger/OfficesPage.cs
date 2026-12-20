using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Offices.Port;

namespace Bannerlord.Affinities.Ledger;

/// <summary>
/// The offices the player holds and their open duties, those in his own gift, and those of one
/// shire that he might petition for: the shire he is in, or another shire of his realm that he
/// picked to look at. An office of his a neighbour disputes at law, or that he lost at law, says
/// so, and its fee shows as withheld.
/// </summary>
public sealed class OfficesPage : ILedgerPage
{
    private readonly CampaignLookup _campaignLookup;
    private readonly IOfficeRepository _officeRepository;
    private readonly OfficeCatalogue _officeCatalogue;
    private readonly OfficeAffairs _officeAffairs;
    private readonly ServiceAffairs _serviceAffairs;
    private readonly OfficesInGiftSection _officesInGiftSection;
    private readonly RealmShiresSection _realmShiresSection;
    private readonly SeeFeeRelief _seeFeeRelief;
    private readonly Names _names;
    private readonly DutyRows _dutyRows;
    private readonly HoldingAtLawWords _holdingAtLawWords;

    public OfficesPage(
        CampaignLookup campaignLookup,
        IOfficeRepository officeRepository,
        OfficeCatalogue officeCatalogue,
        OfficeAffairs officeAffairs,
        ServiceAffairs serviceAffairs,
        OfficesInGiftSection officesInGiftSection,
        RealmShiresSection realmShiresSection,
        SeeFeeRelief seeFeeRelief,
        Names names,
        DutyRows dutyRows,
        HoldingAtLawWords holdingAtLawWords)
    {
        _campaignLookup = campaignLookup;
        _officeRepository = officeRepository;
        _officeCatalogue = officeCatalogue;
        _officeAffairs = officeAffairs;
        _serviceAffairs = serviceAffairs;
        _officesInGiftSection = officesInGiftSection;
        _realmShiresSection = realmShiresSection;
        _seeFeeRelief = seeFeeRelief;
        _names = names;
        _dutyRows = dutyRows;
        _holdingAtLawWords = holdingAtLawWords;
    }

    public string Name => "Offices";

    public IReadOnlyList<LedgerRow> Rows()
    {
        string clanId = _campaignLookup.PlayerClanId!;
        var rows = new List<LedgerRow> { LedgerRow.Heading("Your offices") };
        IReadOnlyList<Office> held = _officeRepository.HeldBy(clanId);

        if (held.Count == 0)
        {
            rows.Add(new LedgerRow(
                "You hold no office",
                "Offices are in a patron's gift: the lord of the seat, or whoever governs the shire."));
        }

        // Each office's open duty stands directly under the office it belongs to.
        foreach (Office office in held)
        {
            rows.Add(Held(office));
            rows.AddRange(_dutyRows.RowsOf(clanId, office.Id));
        }

        rows.AddRange(_officesInGiftSection.Rows());

        Shire? shire = _realmShiresSection.Shown();

        if (shire is not null)
        {
            rows.Add(LedgerRow.Heading("Offices of " + shire.Name));
            rows.AddRange(_realmShiresSection.WayBack(shire));
            rows.AddRange(_officeRepository.InShire(shire.Id)
                .Where(office => office.HolderClanId != clanId)
                .OrderByDescending(office => _officeCatalogue.TermsOf(office.Kind).AnnualFee)
                .Select(InTheShire));
        }

        rows.AddRange(_realmShiresSection.Rows(shire));

        return rows;
    }

    private LedgerRow Held(Office office)
    {
        string term = office.TermEndsDay is null
            ? "Held at your patron's pleasure."
            : "Your term ends in " + (int)(office.TermEndsDay.Value - _campaignLookup.Today) + " days.";
        string? atLaw = _holdingAtLawWords.StandingOf(office.Id);
        string? withheld = _holdingAtLawWords.Withheld(office.Id);

        return new LedgerRow(
            _names.Office(office),
            "By grant of " + _names.Patron(office.GrantedByPatronId) + ". " + term
            + (atLaw is null ? "" : " " + char.ToUpperInvariant(atLaw[0]) + atLaw.Substring(1) + "."),
            withheld is null ? Fee(office) : Fee(office) + ", " + withheld,
            "Resign",
            () => _officeAffairs.Resign(office.Id));
    }

    private LedgerRow InTheShire(Office office)
    {
        string? patronId = _officeAffairs.PatronOf(office);
        string holder =
            office.HolderClanId is not null ? "Held by " + _names.Patron(office.HolderClanId) :
            patronId is null ? "Vacant" :
            "Kept in its patron's own hand";
        bool ownGift = patronId is not null && patronId == _campaignLookup.PlayerClanId;
        string gift = patronId is null ? "Nobody has it in his gift." :
            ownGift ? "In your own gift." :
            "In the gift of " + _names.Patron(patronId) + ". Your favour: " + _serviceAffairs.FavourWith(patronId) + ".";

        // An office in the player's own gift is his to give, not to petition for.
        if (ownGift)
        {
            return new LedgerRow(_names.Office(office), holder + ". " + gift, Fee(office));
        }

        string? refusal = _officeAffairs.WhyNotPetition(office);

        return refusal is null
            ? new LedgerRow(
                _names.Office(office), holder + ". " + gift, Fee(office),
                "Petition (-" + _officeAffairs.FavourSpentOn(office) + " favour)", () => _officeAffairs.Petition(office.Id))
            : new LedgerRow(_names.Office(office), holder + ". " + gift + " " + refusal, Fee(office));
    }

    /// <summary>The yearly fee, as the most the office pays when its see could not pay in full at the last accounts.</summary>
    private string Fee(Office office)
    {
        string fee = _officeCatalogue.TermsOf(office.Kind).AnnualFee + " a year";
        string? patronId = office.GrantedByPatronId ?? _officeAffairs.PatronOf(office);

        return patronId is not null && _seeFeeRelief.IsShort(patronId) ? "up to " + fee : fee;
    }
}

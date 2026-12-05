using System;
using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Offices.Port;
using Bannerlord.Affinities.Domain.Retaining;

namespace Bannerlord.Affinities.Ledger;

/// <summary>
/// The part of the Offices page that lists the offices in the player's own gift: who holds each,
/// with a way to take it back, and for a vacant one the houses he could give it to, best first.
/// A vacant office is named once, on the row of its first candidate; the rows of the others read
/// as other choices for the same office. It has no rows when nothing is in his gift.
/// </summary>
public sealed class OfficesInGiftSection
{
    private const int CandidatesShown = 3;
    private const string AnotherChoice = "Or give it to another house";

    private readonly CampaignLookup _campaignLookup;
    private readonly IOfficeRepository _officeRepository;
    private readonly OfficeCatalogue _officeCatalogue;
    private readonly OfficeCandidates _officeCandidates;
    private readonly Affinity _affinity;
    private readonly OfficeAffairs _officeAffairs;
    private readonly Names _names;

    public OfficesInGiftSection(
        CampaignLookup campaignLookup,
        IOfficeRepository officeRepository,
        OfficeCatalogue officeCatalogue,
        OfficeCandidates officeCandidates,
        Affinity affinity,
        OfficeAffairs officeAffairs,
        Names names)
    {
        _campaignLookup = campaignLookup;
        _officeRepository = officeRepository;
        _officeCatalogue = officeCatalogue;
        _officeCandidates = officeCandidates;
        _affinity = affinity;
        _officeAffairs = officeAffairs;
        _names = names;
    }

    public IReadOnlyList<LedgerRow> Rows() => RowsFor(_campaignLookup.PlayerClanId!);

    /// <summary>The rows as the house would read them, were it the player's.</summary>
    public IReadOnlyList<LedgerRow> RowsFor(string clanId)
    {
        var rows = new List<LedgerRow>();
        List<Office> inHisGift = _officeRepository.GetAll()
            .Where(office => _officeAffairs.PatronOf(office) == clanId)
            .OrderByDescending(office => _officeCatalogue.TermsOf(office.Kind).AnnualFee)
            .ThenBy(office => office.Id, StringComparer.Ordinal)
            .ToList();

        if (inHisGift.Count == 0)
        {
            return rows;
        }

        rows.Add(LedgerRow.Heading("Offices in your gift"));

        foreach (Office office in inHisGift)
        {
            if (office.HolderClanId is null)
            {
                rows.AddRange(Vacant(office, clanId));
            }
            else
            {
                rows.Add(Held(office, clanId));
            }
        }

        return rows;
    }

    private LedgerRow Held(Office office, string clanId)
    {
        string holder = "Held by " + _names.Patron(office.HolderClanId) + ".";

        // An office another patron gave falls vacant with the day's review, so it is not his to take back.
        if (office.GrantedByPatronId != clanId)
        {
            return new LedgerRow(
                _names.Office(office),
                holder + " Given by " + _names.Patron(office.GrantedByPatronId) + " before it came into your gift.",
                Fee(office));
        }

        return new LedgerRow(
            _names.Office(office),
            holder + " Taking it back costs your name for good lordship.",
            Fee(office),
            "Take back",
            () => _officeAffairs.TakeBack(office.Id));
    }

    private IEnumerable<LedgerRow> Vacant(Office office, string clanId)
    {
        IReadOnlyList<string> candidateClanIds = _officeCandidates.For(office, clanId);

        if (candidateClanIds.Count == 0)
        {
            return new[]
            {
                new LedgerRow(
                    _names.Office(office),
                    "Vacant. None of your retainers or of the gentry of the shire can take it: each is of the wrong degree, holds "
                    + _officeCatalogue.MaximumOfficesPerHouse + " offices already, or is at war with you.",
                    Fee(office))
            };
        }

        // Only the first row carries the office's name and fee, so that one office does not read as three.
        return candidateClanIds.Take(CandidatesShown).Select((candidateClanId, place) => new LedgerRow(
            place == 0 ? _names.Office(office) : AnotherChoice,
            (place == 0 ? "Vacant. " : "") + Candidate(candidateClanId, clanId),
            place == 0 ? Fee(office) : "",
            "Grant to " + _names.Patron(candidateClanId),
            () => _officeAffairs.Grant(office.Id, candidateClanId)));
    }

    private string Candidate(string candidateClanId, string clanId)
    {
        int held = _officeRepository.HeldBy(candidateClanId).Count;
        string? lordClanId = _affinity.LordOf(candidateClanId);

        return _names.Patron(candidateClanId)
               + (lordClanId == clanId ? ", your retainer" :
                   lordClanId is null ? ", of the gentry of the shire" :
                   ", of the gentry of the shire, in " + _names.Patron(lordClanId) + "'s livery")
               + ", holds " + held + (held == 1 ? " office." : " offices.");
    }

    private string Fee(Office office) => _officeCatalogue.TermsOf(office.Kind).AnnualFee + " a year";
}

using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Domain.Retaining.Port;

namespace Bannerlord.Affinities.Ledger;

/// <summary>Whose livery the player wears, who wears his, and the great affinities of the realm.</summary>
public sealed class AffinityPage : ILedgerPage
{
    private const int GreatAffinitiesShown = 10;

    private readonly CampaignLookup _campaignLookup;
    private readonly IIndentureRepository _indentureRepository;
    private readonly IOverlords _overlords;
    private readonly Affinity _affinity;
    private readonly GoodLordship _goodLordship;
    private readonly PatronageAffairs _patronageAffairs;
    private readonly ServiceAffairs _serviceAffairs;
    private readonly Names _names;

    public AffinityPage(
        CampaignLookup campaignLookup,
        IIndentureRepository indentureRepository,
        IOverlords overlords,
        Affinity affinity,
        GoodLordship goodLordship,
        PatronageAffairs patronageAffairs,
        ServiceAffairs serviceAffairs,
        Names names)
    {
        _campaignLookup = campaignLookup;
        _indentureRepository = indentureRepository;
        _overlords = overlords;
        _affinity = affinity;
        _goodLordship = goodLordship;
        _patronageAffairs = patronageAffairs;
        _serviceAffairs = serviceAffairs;
        _names = names;
    }

    public string Name => "Affinity";

    public IReadOnlyList<LedgerRow> Rows()
    {
        string clanId = _campaignLookup.PlayerClanId!;
        var rows = new List<LedgerRow> { LedgerRow.Heading("Your lord"), Lord(clanId) };
        rows.AddRange(_patronageAffairs.OpenPromises().Select(promise => new LedgerRow("A lord's word", promise, "Promised")));

        rows.Add(LedgerRow.Heading("Your affinity"));
        IReadOnlyList<Indenture> retainers = _indentureRepository.GetByLord(clanId);

        if (retainers.Count == 0)
        {
            rows.Add(new LedgerRow("No house wears your livery", "Lesser houses seek out a lord whose name stands high."));
        }

        rows.AddRange(retainers.Select(indenture => new LedgerRow(
            _names.Patron(indenture.RetainerClanId),
            "Retained since " + _names.Date(indenture.SealedDay) + ".",
            indenture.AnnualFee + " a year")));

        rows.Add(LedgerRow.Heading("The great affinities"));
        rows.AddRange(GreatAffinities(clanId));

        return rows;
    }

    private LedgerRow Lord(string clanId)
    {
        Indenture? indenture = _indentureRepository.FindByRetainer(clanId);

        if (indenture is null)
        {
            return new LedgerRow(
                "You wear no lord's livery",
                "A retained man draws a yearly fee, and his lord's power stands behind him.");
        }

        return new LedgerRow(
            _names.Patron(indenture.LordClanId),
            "Good lordship " + _goodLordship.ScoreOf(indenture.LordClanId) + " of 100. Your favour with him: "
            + _serviceAffairs.FavourWith(indenture.LordClanId) + ".",
            indenture.AnnualFee + " a year",
            "Leave his service",
            _patronageAffairs.LeaveLord);
    }

    /// <summary>
    /// The figure is the houses a lord retains himself; the note adds those who follow him through
    /// his retainers, because both are read as "his affinity" and they differ.
    /// </summary>
    private IEnumerable<LedgerRow> GreatAffinities(string playerClanId) =>
        _overlords.GetHouses()
            .Select(houseId => new
            {
                HouseId = houseId,
                Retained = _affinity.RetainerCountOf(houseId),
                Following = _affinity.FollowingOf(houseId).Count
            })
            .Where(house => house.Following > 0 && house.HouseId != playerClanId)
            .OrderByDescending(house => house.Retained)
            .ThenByDescending(house => house.Following)
            .ThenBy(house => house.HouseId, System.StringComparer.Ordinal)
            .Take(GreatAffinitiesShown)
            .Select(house => new LedgerRow(
                _names.Patron(house.HouseId),
                "Good lordship " + _goodLordship.ScoreOf(house.HouseId) + " of 100. Your favour: "
                + _serviceAffairs.FavourWith(house.HouseId) + "."
                + (house.Following > house.Retained ? " " + house.Following + " houses with their retainers' men." : ""),
                house.Retained + (house.Retained == 1 ? " house" : " houses")));
}

using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Domain.Jurisdiction.Port;

namespace Bannerlord.Affinities.Ledger;

/// <summary>Who governs the shire the player is in, whose power lies heaviest on it, and the realm's other shires.</summary>
public sealed class ShiresPage : ILedgerPage
{
    private const int HousesShown = 6;

    private readonly CampaignLookup _campaignLookup;
    private readonly Whereabouts _whereabouts;
    private readonly ShireMap _shireMap;
    private readonly RegionalPower _regionalPower;
    private readonly ISeeTreasury _seeTreasury;
    private readonly OfficeAffairs _officeAffairs;
    private readonly ServiceAffairs _serviceAffairs;
    private readonly ShireFarmSection _shireFarmSection;
    private readonly Names _names;

    public ShiresPage(
        CampaignLookup campaignLookup,
        Whereabouts whereabouts,
        ShireMap shireMap,
        RegionalPower regionalPower,
        ISeeTreasury seeTreasury,
        OfficeAffairs officeAffairs,
        ServiceAffairs serviceAffairs,
        ShireFarmSection shireFarmSection,
        Names names)
    {
        _campaignLookup = campaignLookup;
        _whereabouts = whereabouts;
        _shireMap = shireMap;
        _regionalPower = regionalPower;
        _seeTreasury = seeTreasury;
        _officeAffairs = officeAffairs;
        _serviceAffairs = serviceAffairs;
        _shireFarmSection = shireFarmSection;
        _names = names;
    }

    public string Name => "Shires";

    public IReadOnlyList<LedgerRow> Rows()
    {
        var rows = new List<LedgerRow>();
        Shire? here = _whereabouts.ShireOfPlayer();

        if (here is not null)
        {
            rows.Add(LedgerRow.Heading(here.Name));
            rows.Add(Government(here));
            rows.AddRange(Power(here));
        }

        string? clanId = _campaignLookup.PlayerClanId;

        if (clanId is not null)
        {
            rows.AddRange(_shireFarmSection.Rows(clanId));
        }

        rows.Add(LedgerRow.Heading("The shires of the realm"));
        rows.AddRange(_shireMap.All()
            .OrderBy(shire => shire.Name, System.StringComparer.Ordinal)
            .Select(Summary));

        return rows;
    }

    private LedgerRow Government(Shire shire)
    {
        string? governorId = _shireMap.GovernorOf(shire);
        string governor = governorId is null ? "Nobody answers for it." : "Governed by " + _names.Patron(governorId) + ".";

        if (shire.SeeId is null)
        {
            return new LedgerRow("Government", governor, _names.Government(shire));
        }

        string seeId = shire.SeeId;
        int balance = _seeTreasury.BalanceOf(seeId);
        string treasury = governor + " The see's treasury holds " + balance + (balance == 1 ? " denar" : " denars")
                          + ". Your favour: " + _serviceAffairs.FavourWith(seeId) + ".";
        int daysToWait = _officeAffairs.OfferingWait(seeId);

        // An offering made too soon is refused, so the button is left out until it would be noticed.
        if (daysToWait > 0)
        {
            return new LedgerRow(
                "Government",
                treasury + " Your last offering is fresh in mind: another will be noticed in "
                         + (daysToWait == 1 ? "1 day." : daysToWait + " days."),
                _names.Government(shire));
        }

        return new LedgerRow(
            "Government",
            treasury + " One offering a week earns favour.",
            _names.Government(shire),
            "Make an offering (" + _officeAffairs.OfferingCost + ")",
            () => _officeAffairs.MakeOffering(seeId));
    }

    private IEnumerable<LedgerRow> Power(Shire shire)
    {
        ShirePower power = _regionalPower.Assess(shire);

        return power.Houses
            .OrderByDescending(house => house.Share)
            .Take(HousesShown)
            .Select(house => new LedgerRow(
                _names.Patron(house.ClanId),
                house.ClanId == power.DominantClanId
                    ? "Dominant: the shire's men look to this house, and pay for its good will."
                    : "",
                (int)(house.Share * 100f + 0.5f) + "%"));
    }

    private LedgerRow Summary(Shire shire)
    {
        string? dominantId = _regionalPower.Assess(shire).DominantClanId;

        return new LedgerRow(
            shire.Name,
            _names.Government(shire) + (shire.IsMarch ? ", a march" : "") + ".",
            dominantId is null ? "Contested" : _names.Patron(dominantId));
    }
}

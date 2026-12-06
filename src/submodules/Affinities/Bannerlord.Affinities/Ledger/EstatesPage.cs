using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Estates;
using Bannerlord.Affinities.Domain.Estates.Port;
using Bannerlord.Affinities.Domain.Jurisdiction;

namespace Bannerlord.Affinities.Ledger;

/// <summary>The manors the player holds, and those of the shire he is in that he might buy.</summary>
public sealed class EstatesPage : ILedgerPage
{
    private readonly CampaignLookup _campaignLookup;
    private readonly Whereabouts _whereabouts;
    private readonly IManorRepository _manorRepository;
    private readonly EstateAffairs _estateAffairs;
    private readonly Names _names;

    public EstatesPage(
        CampaignLookup campaignLookup,
        Whereabouts whereabouts,
        IManorRepository manorRepository,
        EstateAffairs estateAffairs,
        Names names)
    {
        _campaignLookup = campaignLookup;
        _whereabouts = whereabouts;
        _manorRepository = manorRepository;
        _estateAffairs = estateAffairs;
        _names = names;
    }

    public string Name => "Estates";

    public IReadOnlyList<LedgerRow> Rows()
    {
        string clanId = _campaignLookup.PlayerClanId!;
        var rows = new List<LedgerRow> { LedgerRow.Heading("Your manors") };
        IReadOnlyList<Manor> held = _manorRepository.HeldBy(clanId);

        if (held.Count == 0)
        {
            rows.Add(new LedgerRow("You hold no land", _estateAffairs.HowLandIsHad));
        }

        rows.AddRange(held.SelectMany(Held));

        Shire? shire = _whereabouts.ShireOfPlayer();

        if (shire is not null)
        {
            rows.Add(LedgerRow.Heading("Manors of " + shire.Name));
            rows.AddRange(shire.Seats
                .SelectMany(seat => _manorRepository.InVillage(seat.SettlementId))
                .Where(manor => manor.HolderClanId != clanId)
                .OrderBy(manor => manor.Name, System.StringComparer.Ordinal)
                .Select(OnTheMarket));
        }

        return rows;
    }

    private IEnumerable<LedgerRow> Held(Manor manor)
    {
        string where = "At " + _names.Settlement(manor.VillageId) + ". ";
        string rent = manor.AnnualRent + " a year";

        if (manor.IsDemesne)
        {
            yield return new LedgerRow(manor.Name, where + "Your demesne: it goes with " + LordshipOf(manor) + ". Its worth is counted, but no rent is paid for it: its yield comes with the village's taxes.", rent);
            yield break;
        }

        if (manor.Status == ManorStatus.InWardship)
        {
            yield return new LedgerRow(manor.Name, where + "In wardship until you come of age.", rent);
            yield break;
        }

        if (manor.Status == ManorStatus.Held)
        {
            string standing = _estateAffairs.StandingOf(manor);
            string? refusal = _estateAffairs.WhyNotSell(manor);

            // The button is shown only when the sale would go through; otherwise the row says why not.
            yield return refusal is null
                ? new LedgerRow(
                    manor.Name, where + standing, rent,
                    "Sell (" + _estateAffairs.ProceedsOf(manor) + ")", () => _estateAffairs.Sell(manor.Id))
                : new LedgerRow(manor.Name, where + standing + " " + refusal, rent);
            yield break;
        }

        yield return new LedgerRow(
            manor.Name, where + "Awaiting livery: pay the relief to enter on it.", rent,
            "Pay relief (" + _estateAffairs.ReliefOf(manor) + ")", () => _estateAffairs.PayRelief(manor.Id));
        yield return new LedgerRow(
            "Or have it by service", _estateAffairs.ByService(manor, _estateAffairs.ServiceOwedFor(manor)), "",
            "Claim by service", () => _estateAffairs.ClaimLiveryByService(manor.Id));
    }

    /// <summary>The lordship a demesne goes with, named after the seat its village is bound to.</summary>
    private string LordshipOf(Manor manor)
    {
        string? seat = _names.SeatOf(manor.VillageId);

        return seat is null ? "the lordship" : "the lordship of " + seat;
    }

    private LedgerRow OnTheMarket(Manor manor)
    {
        string holder =
            manor.IsChurchLand ? "Church land, which no layman holds" :
            manor.HolderClanId is null ? "In the lord's hand" :
            "Held by " + _names.Patron(manor.HolderClanId);
        string where = "At " + _names.Settlement(manor.VillageId) + ". " + holder + ". ";
        string rent = manor.AnnualRent + " a year";
        string? refusal = _estateAffairs.WhyNotBuy(manor);

        return refusal is null
            ? new LedgerRow(
                manor.Name, where.TrimEnd(), rent,
                "Buy (" + _estateAffairs.PriceOf(manor) + ")", () => _estateAffairs.Buy(manor.Id))
            : new LedgerRow(manor.Name, where + refusal, rent);
    }
}

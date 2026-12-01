using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Estates.Port;

namespace Bannerlord.Affinities.Domain.Estates;

public enum SaleResult
{
    Sold,
    NotYours,
    NoBuyer,
    AtWarWithLord,
    LordCannotPay
}

/// <summary>
/// A house sells a manor back to the lord of the village, for fewer years' purchase than it costs
/// to buy one. The lord pays for it out of his own purse, so a lord without the gold cannot buy.
/// There is no sale where the village has no lord, where the seller is its lord himself, or where
/// the two are at war. The demesne, church land and a manor in livery or wardship are not sold.
/// </summary>
public sealed class SellManorUseCase
{
    private readonly IManorRepository _manorRepository;
    private readonly IHouseholds _households;
    private readonly ISeats _seats;
    private readonly IHostilities _hostilities;
    private readonly IPurse _purse;
    private readonly EstateRules _estateRules;

    public SellManorUseCase(
        IManorRepository manorRepository,
        IHouseholds households,
        ISeats seats,
        IHostilities hostilities,
        IPurse purse,
        EstateRules estateRules)
    {
        _manorRepository = manorRepository;
        _households = households;
        _seats = seats;
        _hostilities = hostilities;
        _purse = purse;
        _estateRules = estateRules;
    }

    public int ProceedsOf(Manor manor) => manor.AnnualRent * _estateRules.ResaleYears;

    public SaleResult Execute(string sellerClanId, string manorId)
    {
        Manor? manor = _manorRepository.Find(manorId);

        if (manor is null)
        {
            return SaleResult.NotYours;
        }

        SaleResult? refusal = Refusal(sellerClanId, manor);

        if (refusal is not null)
        {
            return refusal.Value;
        }

        // Refusal checked that the seller has a head, and the village a lord with a head who can pay.
        string lordClanId = _seats.LordClanOf(manor.VillageId)!;
        _purse.Take(_households.HeadOf(lordClanId)!, ProceedsOf(manor));
        _purse.Give(_households.HeadOf(sellerClanId)!, ProceedsOf(manor));
        _manorRepository.Save(manor with { HolderClanId = lordClanId, HostileSinceDay = null });

        return SaleResult.Sold;
    }

    /// <summary>Why the house cannot sell the manor back today, or null when it can.</summary>
    public SaleResult? Refusal(string sellerClanId, Manor manor)
    {
        if (_households.HeadOf(sellerClanId) is null || manor.HolderClanId != sellerClanId)
        {
            return SaleResult.NotYours;
        }

        if (manor.IsDemesne || manor.IsChurchLand || manor.Status != ManorStatus.Held)
        {
            return SaleResult.NotYours;
        }

        string? lordClanId = _seats.LordClanOf(manor.VillageId);

        if (lordClanId is null || lordClanId == sellerClanId)
        {
            return SaleResult.NoBuyer;
        }

        if (_hostilities.AreHostile(sellerClanId, lordClanId))
        {
            return SaleResult.AtWarWithLord;
        }

        string? lordHeroId = _households.HeadOf(lordClanId);

        return lordHeroId is null || _purse.GoldOf(lordHeroId) < ProceedsOf(manor) ? SaleResult.LordCannotPay : null;
    }
}

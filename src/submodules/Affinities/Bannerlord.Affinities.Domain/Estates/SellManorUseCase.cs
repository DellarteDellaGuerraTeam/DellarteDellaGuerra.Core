using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Estates.Port;

namespace Bannerlord.Affinities.Domain.Estates;

public enum SaleResult
{
    Sold,
    NotYours,
    LordCannotPay
}

/// <summary>
/// A house sells a manor back to the lord of the village, for fewer years' purchase than it costs
/// to buy one. The lord pays for it out of his own purse, so a lord without the gold cannot buy.
/// </summary>
public sealed class SellManorUseCase
{
    private readonly IManorRepository _manorRepository;
    private readonly IHouseholds _households;
    private readonly ISeats _seats;
    private readonly IPurse _purse;
    private readonly EstateRules _estateRules;

    public SellManorUseCase(
        IManorRepository manorRepository,
        IHouseholds households,
        ISeats seats,
        IPurse purse,
        EstateRules estateRules)
    {
        _manorRepository = manorRepository;
        _households = households;
        _seats = seats;
        _purse = purse;
        _estateRules = estateRules;
    }

    public int ProceedsOf(Manor manor) => manor.AnnualRent * _estateRules.ResaleYears;

    public SaleResult Execute(string sellerClanId, string manorId)
    {
        Manor? manor = _manorRepository.Find(manorId);
        string? sellerHeroId = _households.HeadOf(sellerClanId);

        if (manor is null || sellerHeroId is null)
        {
            return SaleResult.NotYours;
        }

        if (manor.IsDemesne || manor.Status != ManorStatus.Held || manor.HolderClanId != sellerClanId)
        {
            return SaleResult.NotYours;
        }

        string? lordClanId = _seats.LordClanOf(manor.VillageId);
        string? lordHeroId = lordClanId is null ? null : _households.HeadOf(lordClanId);

        if (lordHeroId is null || lordClanId == sellerClanId || _purse.GoldOf(lordHeroId) < ProceedsOf(manor))
        {
            return SaleResult.LordCannotPay;
        }

        _purse.Take(lordHeroId, ProceedsOf(manor));
        _purse.Give(sellerHeroId, ProceedsOf(manor));
        _manorRepository.Save(manor with { HolderClanId = lordClanId, HostileSinceDay = null });

        return SaleResult.Sold;
    }
}

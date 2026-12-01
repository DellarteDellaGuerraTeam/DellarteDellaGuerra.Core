using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Estates.Port;
using Bannerlord.Affinities.Domain.Standing;

namespace Bannerlord.Affinities.Domain.Estates;

public enum PurchaseResult
{
    Bought,
    NoSuchManor,
    NotForSale,
    AlreadyYours,
    RankTooLow,
    SellerHostile,
    LordHostile,
    CannotAfford
}

/// <summary>
/// A house buys a manor from its holder at so many years' purchase. The lord's demesne, church
/// land and a manor in livery or wardship are not for sale. Nobody buys into a village whose lord
/// he is at war with.
/// </summary>
public sealed class PurchaseManorUseCase
{
    private readonly IManorRepository _manorRepository;
    private readonly IHouseholds _households;
    private readonly IHostilities _hostilities;
    private readonly ISeats _seats;
    private readonly IPurse _purse;
    private readonly DignityRoll _dignityRoll;
    private readonly EstateRules _estateRules;

    public PurchaseManorUseCase(
        IManorRepository manorRepository,
        IHouseholds households,
        IHostilities hostilities,
        ISeats seats,
        IPurse purse,
        DignityRoll dignityRoll,
        EstateRules estateRules)
    {
        _manorRepository = manorRepository;
        _households = households;
        _hostilities = hostilities;
        _seats = seats;
        _purse = purse;
        _dignityRoll = dignityRoll;
        _estateRules = estateRules;
    }

    public int PriceOf(Manor manor) => manor.AnnualRent * _estateRules.YearsPurchase;

    public PurchaseResult Execute(string buyerClanId, string manorId)
    {
        Manor? manor = _manorRepository.Find(manorId);

        if (manor is null)
        {
            return PurchaseResult.NoSuchManor;
        }

        PurchaseResult? refusal = Refusal(buyerClanId, manor);

        if (refusal is not null)
        {
            return refusal.Value;
        }

        // Refusal checked that the buyer has a head who can pay.
        string buyerHeroId = _households.HeadOf(buyerClanId)!;
        _purse.Take(buyerHeroId, PriceOf(manor));

        string? sellerHeroId = manor.HolderClanId is null ? null : _households.HeadOf(manor.HolderClanId);

        if (sellerHeroId is not null)
        {
            _purse.Give(sellerHeroId, PriceOf(manor));
        }

        _manorRepository.Save(manor with { HolderClanId = buyerClanId, HostileSinceDay = null });

        return PurchaseResult.Bought;
    }

    /// <summary>Why the house cannot buy the manor, or null when it can.</summary>
    public PurchaseResult? Refusal(string buyerClanId, Manor manor)
    {
        if (manor.IsDemesne || manor.IsChurchLand || manor.Status != ManorStatus.Held)
        {
            return PurchaseResult.NotForSale;
        }

        if (manor.HolderClanId == buyerClanId)
        {
            return PurchaseResult.AlreadyYours;
        }

        if (_dignityRoll.Of(buyerClanId) < _estateRules.MinimumRankToBuy)
        {
            return PurchaseResult.RankTooLow;
        }

        if (manor.HolderClanId is not null && _hostilities.AreHostile(buyerClanId, manor.HolderClanId))
        {
            return PurchaseResult.SellerHostile;
        }

        string? lordClanId = _seats.LordClanOf(manor.VillageId);

        if (lordClanId is not null && _hostilities.AreHostile(buyerClanId, lordClanId))
        {
            return PurchaseResult.LordHostile;
        }

        string? buyerHeroId = _households.HeadOf(buyerClanId);

        if (buyerHeroId is null || _purse.GoldOf(buyerHeroId) < PriceOf(manor))
        {
            return PurchaseResult.CannotAfford;
        }

        return null;
    }
}

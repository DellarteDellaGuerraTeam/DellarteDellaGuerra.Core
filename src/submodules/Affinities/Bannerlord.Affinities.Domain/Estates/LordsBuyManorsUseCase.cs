using System;
using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Estates.Port;
using Bannerlord.Affinities.Domain.Retaining.Port;

namespace Bannerlord.Affinities.Domain.Estates;

/// <summary>
/// The land market among the lords: a house with gold to spare buys the dearest manor it can
/// afford from another house, so estates drift toward the rich and regional power moves with them.
/// A house buys only in villages of its own realm (the realm of the village's lord); a house of no
/// realm buys only where the lord is of none either.
/// </summary>
public sealed class LordsBuyManorsUseCase
{
    private readonly IManorRepository _manorRepository;
    private readonly IHouseholds _households;
    private readonly IPurse _purse;
    private readonly PurchaseManorUseCase _purchaseManorUseCase;
    private readonly EstateRules _estateRules;
    private readonly IRealms _realms;
    private readonly ISeats _seats;

    public LordsBuyManorsUseCase(
        IManorRepository manorRepository,
        IHouseholds households,
        IPurse purse,
        PurchaseManorUseCase purchaseManorUseCase,
        EstateRules estateRules,
        IRealms realms,
        ISeats seats)
    {
        _realms = realms;
        _seats = seats;
        _manorRepository = manorRepository;
        _households = households;
        _purse = purse;
        _purchaseManorUseCase = purchaseManorUseCase;
        _estateRules = estateRules;
    }

    /// <summary>
    /// Each buyer makes at most one purchase, never from the house left out, so that the player's
    /// manors are never bought from under him, and never of a manor that already changed hands
    /// in this round. The rich do not prey on each other: a manor held by another buyer of the round
    /// is never bought, so land concentrates instead of swapping back and forth. Returns the manors as bought.
    /// </summary>
    public IReadOnlyList<Manor> Execute(IReadOnlyList<string> buyerClanIds, string? protectedSellerClanId)
    {
        var bought = new List<Manor>();

        foreach (string buyerClanId in buyerClanIds)
        {
            Manor? choice = Choose(buyerClanId, buyerClanIds, protectedSellerClanId, bought);

            if (choice is null)
            {
                continue;
            }

            if (_purchaseManorUseCase.Execute(buyerClanId, choice.Id) == PurchaseResult.Bought)
            {
                bought.Add(choice with { HolderClanId = buyerClanId });
            }
        }

        return bought;
    }

    private Manor? Choose(
        string buyerClanId,
        IReadOnlyList<string> buyerClanIds,
        string? protectedSellerClanId, List<Manor> alreadyBought)
    {
        string? buyerHeroId = _households.HeadOf(buyerClanId);

        if (buyerHeroId is null)
        {
            return null;
        }

        // A lord keeps a reserve for wages and war, and only spends what lies above it.
        int spendable = _purse.GoldOf(buyerHeroId) - _estateRules.AiPurchaseReserve;
        string? buyerRealmId = _realms.RealmOf(buyerClanId);

        return _manorRepository.GetAll()
            .Where(manor => RealmOfVillage(manor.VillageId) == buyerRealmId)
            .Where(manor => manor.HolderClanId != protectedSellerClanId)
            .Where(manor => manor.HolderClanId is null || !buyerClanIds.Contains(manor.HolderClanId))
            .Where(manor => alreadyBought.All(boughtManor => boughtManor.Id != manor.Id))
            .Where(manor => _purchaseManorUseCase.PriceOf(manor) <= spendable)
            .OrderByDescending(manor => manor.AnnualRent)
            .ThenBy(manor => manor.Id, StringComparer.Ordinal)
            .FirstOrDefault(manor => _purchaseManorUseCase.Refusal(buyerClanId, manor) is null);
    }

    /// <summary>The realm of the house that holds the village, or null when nobody holds it or it serves no realm.</summary>
    private string? RealmOfVillage(string villageId)
    {
        string? lordClanId = _seats.LordClanOf(villageId);

        return lordClanId is null ? null : _realms.RealmOf(lordClanId);
    }
}

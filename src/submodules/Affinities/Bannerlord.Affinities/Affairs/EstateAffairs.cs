using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Domain.Estates;
using Bannerlord.Affinities.Domain.Estates.Port;
using Bannerlord.Affinities.Domain.Inheritance;
using Bannerlord.Affinities.Domain.Talk;
using Bannerlord.Affinities.Domain.Talk.Port;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;

namespace Bannerlord.Affinities.Affairs;

/// <summary>The player's manors: buying, selling, calling up tenants, suing out livery.</summary>
public sealed class EstateAffairs
{
    private readonly CampaignLookup _campaignLookup;
    private readonly IManorRepository _manorRepository;
    private readonly PurchaseManorUseCase _purchaseManorUseCase;
    private readonly SellManorUseCase _sellManorUseCase;
    private readonly TenantLevyUseCase _tenantLevyUseCase;
    private readonly SueLiveryUseCase _sueLiveryUseCase;
    private readonly EstateIncome _estateIncome;
    private readonly EstateRules _estateRules;
    private readonly DistraintOfficers _distraintOfficers;
    private readonly Names _names;
    private readonly IRumourMill _rumourMill;
    private readonly HoldingAtLawWords _holdingAtLawWords;

    public EstateAffairs(
        CampaignLookup campaignLookup,
        IManorRepository manorRepository,
        PurchaseManorUseCase purchaseManorUseCase,
        SellManorUseCase sellManorUseCase,
        TenantLevyUseCase tenantLevyUseCase,
        SueLiveryUseCase sueLiveryUseCase,
        EstateIncome estateIncome,
        EstateRules estateRules,
        DistraintOfficers distraintOfficers,
        Names names,
        IRumourMill rumourMill,
        HoldingAtLawWords holdingAtLawWords)
    {
        _campaignLookup = campaignLookup;
        _manorRepository = manorRepository;
        _purchaseManorUseCase = purchaseManorUseCase;
        _sellManorUseCase = sellManorUseCase;
        _tenantLevyUseCase = tenantLevyUseCase;
        _sueLiveryUseCase = sueLiveryUseCase;
        _estateIncome = estateIncome;
        _estateRules = estateRules;
        _distraintOfficers = distraintOfficers;
        _names = names;
        _rumourMill = rumourMill;
        _holdingAtLawWords = holdingAtLawWords;
    }

    /// <summary>How land is come by, told to a player who holds none, whatever his degree.</summary>
    public string HowLandIsHad =>
        LandIsSoldTo + ", and a lord grants it to his own men. A seat brings with it the demesne of its villages.";

    public int PriceOf(Manor manor) => _purchaseManorUseCase.PriceOf(manor);

    public int ProceedsOf(Manor manor) => _sellManorUseCase.ProceedsOf(manor);

    public int ReliefOf(Manor manor) => _sueLiveryUseCase.ReliefOf(manor);

    public int ServiceOwedFor(Manor manor) =>
        _sueLiveryUseCase.ServiceOwedFor(_campaignLookup.PlayerHeroId!, manor);

    /// <summary>Why the player cannot buy the manor, or null when he can.</summary>
    public string? WhyNotBuy(Manor manor)
    {
        PurchaseResult? refusal = _purchaseManorUseCase.Refusal(_campaignLookup.PlayerClanId!, manor);

        return refusal is null ? null : Refusal(refusal.Value, manor);
    }

    /// <summary>
    /// Buys the manor. The rents it adds may bring the king's officers at once, once the purchase
    /// has been told.
    /// </summary>
    public Outcome Buy(string manorId)
    {
        Manor? manor = _manorRepository.Find(manorId);
        PurchaseResult result = _purchaseManorUseCase.Execute(_campaignLookup.PlayerClanId!, manorId);

        if (result != PurchaseResult.Bought)
        {
            return new Outcome(false, manor is null ? "There is no such manor." : Refusal(result, manor));
        }

        _rumourMill.Spread(
            RumourKind.ManorBought, _campaignLookup.Today, _campaignLookup.PlayerClanId!, placeId: manor!.VillageId, thingId: manor.Id);

        return new Outcome(true, "You buy " + manor!.Name + " for " + PriceOf(manor) + " denars.", _distraintOfficers.Call);
    }

    /// <summary>How a manor the player holds outright stands today, worded from who collects its rent.</summary>
    public string StandingOf(Manor manor)
    {
        RentBar? bar = _estateIncome.WhyNoRent(manor);

        return bar == RentBar.Ravaged ? "Yours, but the village is ravaged and pays no rent." :
            bar == RentBar.AtWarWithLord ? "Yours, but you are at war with its lord and it pays no rent." :
            bar == RentBar.NoLord ? "Yours, but the village has no lord to pay its rent." :
            bar is RentBar.InQuarrel or RentBar.KeptByNeighbour ? "Yours, but " + _holdingAtLawWords.StandingOf(manor.Id) + "." :
            "Yours, and paying rent.";
    }

    /// <summary>Why the player cannot sell the manor back today, or null when he can.</summary>
    public string? WhyNotSell(Manor manor)
    {
        SaleResult? refusal = _sellManorUseCase.Refusal(_campaignLookup.PlayerClanId!, manor);

        return refusal is null ? null : Refusal(refusal.Value);
    }

    public Outcome Sell(string manorId)
    {
        Manor? manor = _manorRepository.Find(manorId);
        SaleResult result = _sellManorUseCase.Execute(_campaignLookup.PlayerClanId!, manorId);

        return result == SaleResult.Sold
            ? new Outcome(true, "You sell " + manor!.Name + " back to the lord for " + ProceedsOf(manor) + " denars.")
            : new Outcome(false, Refusal(result));
    }

    public int TenantsAvailable(string villageId) =>
        _tenantLevyUseCase.Available(_campaignLookup.PlayerClanId!, villageId, _campaignLookup.Today);

    public Outcome CallUpTenants(string villageId)
    {
        Settlement? village = _campaignLookup.Settlement(villageId);
        CharacterObject? tenant = village?.Culture?.BasicTroop;

        if (village is null || tenant is null)
        {
            return new Outcome(false, "There is nobody here to call up.");
        }

        int men = _tenantLevyUseCase.Execute(_campaignLookup.PlayerClanId!, villageId, _campaignLookup.Today);

        if (men <= 0)
        {
            return new Outcome(false, "Your tenants here have already answered this season, or owe you nothing.");
        }

        MobileParty.MainParty.MemberRoster.AddToCounts(tenant, men);

        return new Outcome(true, TenantsAnswer(men, village.Name.ToString()));
    }

    /// <summary>The tiding of tenants called up: one tenant answers, several answer.</summary>
    public string TenantsAnswer(int men, string villageName) =>
        men + " of your tenants at " + villageName + (men == 1 ? " answers" : " answer") + " your summons.";

    public Outcome PayRelief(string manorId)
    {
        Manor? manor = _manorRepository.Find(manorId);
        LiveryResult result = _sueLiveryUseCase.PayRelief(
            _campaignLookup.PlayerHeroId!, _campaignLookup.PlayerClanId!, manorId);

        return result == LiveryResult.Delivered
            ? new Outcome(true, "You pay the relief and have livery of " + manor!.Name + ".")
            : result == LiveryResult.CannotAfford
                ? new Outcome(false, "The relief is " + ReliefOf(manor!) + " denars, which you do not have.")
                : new Outcome(false, "That manor is not waiting on livery.");
    }

    public Outcome ClaimLiveryByService(string manorId)
    {
        Manor? manor = _manorRepository.Find(manorId);
        LiveryResult result = _sueLiveryUseCase.ByService(
            _campaignLookup.PlayerHeroId!, _campaignLookup.PlayerClanId!, manorId);

        return result == LiveryResult.Delivered
            ? new Outcome(true, "Your service is done. You have livery of " + manor!.Name + ".")
            : result == LiveryResult.ServiceOwed
                ? new Outcome(false, ServiceStillOwed(manor!, ServiceOwedFor(manor!)))
                : new Outcome(false, "That manor is not waiting on livery.");
    }

    /// <summary>The lord an heir serves to have the manor by service: the house that holds it in his name.</summary>
    public string LiveryLordOf(Manor manor) =>
        manor.GuardianClanId is null ? "its lord" : _names.Patron(manor.GuardianClanId);

    /// <summary>The note under the manor's row that offers livery by service.</summary>
    public string ByService(Manor manor, int daysOwed) =>
        "Serve " + LiveryLordOf(manor) + " as a soldier: " + daysOwed + " days still owed.";

    /// <summary>The answer to an heir who claims livery by service with days still owed.</summary>
    public string ServiceStillOwed(Manor manor, int daysOwed) =>
        "You still owe " + daysOwed + " days in " + LiveryLordOf(manor) + "'s company.";

    private string LandIsSoldTo =>
        "Land is sold to an " + _estateRules.MinimumRankToBuy.ToString().ToLowerInvariant() + " or better";

    private string Refusal(PurchaseResult result, Manor manor) =>
        result == PurchaseResult.NotForSale ? "That manor is not for sale." :
        result == PurchaseResult.AlreadyYours ? "That manor is already yours." :
        result == PurchaseResult.RankTooLow ? LandIsSoldTo + "." :
        result == PurchaseResult.SellerHostile ? "You are at war with its holder." :
        result == PurchaseResult.LordHostile ? "You are at war with the lord of the village." :
        result == PurchaseResult.CannotAfford ? "It costs " + PriceOf(manor) + " denars, which you do not have." :
        "There is no such manor.";

    private string Refusal(SaleResult result) =>
        result == SaleResult.NoBuyer ? "There is no other lord to sell it back to." :
        result == SaleResult.AtWarWithLord ? "You are at war with the lord of the village." :
        result == SaleResult.LordCannotPay ? "The lord of the village cannot find the money to buy it back." :
        "That manor is not yours to sell.";
}

using Bannerlord.Affinities.Domain.Common;

namespace Bannerlord.Affinities.Domain.Estates;

/// <summary>The numbers of the manor economy.</summary>
public record EstateRules(
    int AnnualRentPerHearth = 20,
    int SecondManorHearths = 300,
    int ThirdManorHearths = 600,
    float LesserManorRentShare = 0.6f,
    int YearsPurchase = 3,
    int ResaleYears = 2,
    Dignity MinimumRankToBuy = Dignity.Esquire,
    float ForfeitAfterHostileDays = 30f,
    float LevyIntervalDays = 21f,
    int RentPerTenantLevied = 600,
    int MostTenantsPerManor = 12,
    int AiPurchaseReserve = 60000);

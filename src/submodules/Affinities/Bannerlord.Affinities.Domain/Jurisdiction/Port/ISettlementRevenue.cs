namespace Bannerlord.Affinities.Domain.Jurisdiction.Port;

public interface ISettlementRevenue
{
    /// <summary>The tax a town or village yields its lord in a day, before any farm is taken.</summary>
    int DailyTaxOf(string settlementId);
}

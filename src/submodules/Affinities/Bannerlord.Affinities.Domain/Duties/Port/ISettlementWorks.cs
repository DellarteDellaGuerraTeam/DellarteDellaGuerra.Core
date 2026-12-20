namespace Bannerlord.Affinities.Domain.Duties.Port;

/// <summary>Puts gold into a town's or castle's reserve for its building works, which speeds them.</summary>
public interface ISettlementWorks
{
    void FundRepairs(string settlementId, int amount);
}

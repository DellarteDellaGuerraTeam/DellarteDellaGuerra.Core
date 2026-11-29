namespace Bannerlord.Affinities.Domain.Standing.Port;

/// <summary>The yearly rent a house draws from the manors it holds.</summary>
public interface IEstateIncome
{
    int AnnualIncomeOf(string clanId);
}

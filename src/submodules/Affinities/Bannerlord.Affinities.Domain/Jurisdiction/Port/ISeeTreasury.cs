namespace Bannerlord.Affinities.Domain.Jurisdiction.Port;

/// <summary>The gold a bishop's see has gathered from the palatinate it governs.</summary>
public interface ISeeTreasury
{
    int BalanceOf(string seeId);
    void Deposit(string seeId, int amount);
}

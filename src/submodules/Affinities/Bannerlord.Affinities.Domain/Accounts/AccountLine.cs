namespace Bannerlord.Affinities.Domain.Accounts;

public enum AccountKind
{
    ManorRents,
    ManorRentsPaid,
    RetainingFees,
    RetainingFeesPaid,
    OfficeFees,
    OfficeFeesPaid,
    ShireFarm,
    ShireFarmPaid,
    SheriffProfits,
    Douceurs,
    DouceursPaid
}

/// <summary>
/// One entry of a day's accounts: gold coming in to a party (positive) or going out (negative).
/// The party is a house, or a bishop's see.
/// </summary>
public readonly struct AccountLine
{
    public AccountLine(string partyId, AccountKind kind, int amount)
    {
        PartyId = partyId;
        Kind = kind;
        Amount = amount;
    }

    public string PartyId { get; }
    public AccountKind Kind { get; }
    public int Amount { get; }
}

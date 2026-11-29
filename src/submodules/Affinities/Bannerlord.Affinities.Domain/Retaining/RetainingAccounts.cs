using System.Collections.Generic;
using Bannerlord.Affinities.Domain.Accounts;
using Bannerlord.Affinities.Domain.Retaining.Port;

namespace Bannerlord.Affinities.Domain.Retaining;

/// <summary>The fees lords pay the houses they retain.</summary>
public sealed class RetainingAccounts : IAccountSource
{
    private readonly IIndentureRepository _indentureRepository;
    private readonly DailyRate _dailyRate;

    public RetainingAccounts(IIndentureRepository indentureRepository, DailyRate dailyRate)
    {
        _indentureRepository = indentureRepository;
        _dailyRate = dailyRate;
    }

    public IReadOnlyList<AccountLine> Draw()
    {
        var lines = new List<AccountLine>();

        foreach (Indenture indenture in _indentureRepository.GetAll())
        {
            int fee = _dailyRate.Of(indenture.AnnualFee);
            lines.Add(new AccountLine(indenture.RetainerClanId, AccountKind.RetainingFees, fee));
            lines.Add(new AccountLine(indenture.LordClanId, AccountKind.RetainingFeesPaid, -fee));
        }

        return lines;
    }
}

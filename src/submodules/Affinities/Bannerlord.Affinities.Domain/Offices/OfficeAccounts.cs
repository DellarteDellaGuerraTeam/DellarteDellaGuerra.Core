using System.Collections.Generic;
using Bannerlord.Affinities.Domain.Accounts;
using Bannerlord.Affinities.Domain.Offices.Port;
using Bannerlord.Affinities.Domain.Quarrels.Port;

namespace Bannerlord.Affinities.Domain.Offices;

/// <summary>
/// The fees patrons pay the officers they appointed. An office a neighbour disputes at law pays no
/// fee while the quarrel lasts; when its holder lost that quarrel, the other house draws the fee
/// for a season.
/// </summary>
public sealed class OfficeAccounts : IAccountSource
{
    private readonly IOfficeRepository _officeRepository;
    private readonly OfficeCatalogue _officeCatalogue;
    private readonly DailyRate _dailyRate;
    private readonly IContestedHoldings? _contestedHoldings;

    public OfficeAccounts(
        IOfficeRepository officeRepository,
        OfficeCatalogue officeCatalogue,
        DailyRate dailyRate,
        IContestedHoldings? contestedHoldings = null)
    {
        _officeRepository = officeRepository;
        _officeCatalogue = officeCatalogue;
        _dailyRate = dailyRate;
        _contestedHoldings = contestedHoldings;
    }

    public IReadOnlyList<AccountLine> Draw()
    {
        var lines = new List<AccountLine>();

        foreach (Office office in _officeRepository.GetAll())
        {
            if (office.HolderClanId is null || office.GrantedByPatronId is null || _contestedHoldings?.IsContested(office.Id) == true)
            {
                continue;
            }

            int fee = _dailyRate.Of(_officeCatalogue.TermsOf(office.Kind).AnnualFee);
            string collectorId = _contestedHoldings?.SeasonOf(office.Id)?.KeeperId ?? office.HolderClanId;
            lines.Add(new AccountLine(collectorId, AccountKind.OfficeFees, fee));
            lines.Add(new AccountLine(office.GrantedByPatronId, AccountKind.OfficeFeesPaid, -fee));
        }

        return lines;
    }
}

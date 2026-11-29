using System.Collections.Generic;
using Bannerlord.Affinities.Domain.Accounts;
using Bannerlord.Affinities.Domain.Offices.Port;

namespace Bannerlord.Affinities.Domain.Offices;

/// <summary>The fees patrons pay the officers they appointed.</summary>
public sealed class OfficeAccounts : IAccountSource
{
    private readonly IOfficeRepository _officeRepository;
    private readonly OfficeCatalogue _officeCatalogue;
    private readonly DailyRate _dailyRate;

    public OfficeAccounts(
        IOfficeRepository officeRepository,
        OfficeCatalogue officeCatalogue,
        DailyRate dailyRate)
    {
        _officeRepository = officeRepository;
        _officeCatalogue = officeCatalogue;
        _dailyRate = dailyRate;
    }

    public IReadOnlyList<AccountLine> Draw()
    {
        var lines = new List<AccountLine>();

        foreach (Office office in _officeRepository.GetAll())
        {
            if (office.HolderClanId is null || office.GrantedByPatronId is null)
            {
                continue;
            }

            int fee = _dailyRate.Of(_officeCatalogue.TermsOf(office.Kind).AnnualFee);
            lines.Add(new AccountLine(office.HolderClanId, AccountKind.OfficeFees, fee));
            lines.Add(new AccountLine(office.GrantedByPatronId, AccountKind.OfficeFeesPaid, -fee));
        }

        return lines;
    }
}

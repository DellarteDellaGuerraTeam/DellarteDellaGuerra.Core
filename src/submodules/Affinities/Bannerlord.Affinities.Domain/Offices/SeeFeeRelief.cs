using System;
using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Accounts;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Domain.Jurisdiction.Port;
using Bannerlord.Affinities.Domain.Offices.Port;

namespace Bannerlord.Affinities.Domain.Offices;

/// <summary>
/// A see pays its officers out of the day's takings and what its treasury holds, and no more. When
/// that cannot cover their fees, every fee of the see is cut in the same proportion for the day,
/// down to nothing, and each officer is credited only what the see paid. A treasury in debt, as an
/// old save may have it, is filled from the takings before any fee is paid.
/// </summary>
public sealed class SeeFeeRelief
{
    private readonly IOfficeRepository _officeRepository;
    private readonly OfficeCatalogue _officeCatalogue;
    private readonly DailyRate _dailyRate;
    private readonly ShireMap _shireMap;
    private readonly ISeeTreasury _seeTreasury;
    private readonly HashSet<string> _shortSeeIds = new();

    public SeeFeeRelief(
        IOfficeRepository officeRepository,
        OfficeCatalogue officeCatalogue,
        DailyRate dailyRate,
        ShireMap shireMap,
        ISeeTreasury seeTreasury)
    {
        _officeRepository = officeRepository;
        _officeCatalogue = officeCatalogue;
        _dailyRate = dailyRate;
        _shireMap = shireMap;
        _seeTreasury = seeTreasury;
    }

    /// <summary>Whether the see could not pay its officers in full when the accounts were last drawn up.</summary>
    public bool IsShort(string seeId) => _shortSeeIds.Contains(seeId);

    /// <summary>
    /// The lines that take what the sees cannot pay back out of the accounts as drawn: less to the
    /// officer, less from the see.
    /// </summary>
    public IReadOnlyList<AccountLine> Draw(IReadOnlyList<AccountLine> drawn)
    {
        var lines = new List<AccountLine>();
        _shortSeeIds.Clear();

        foreach (IGrouping<string, Office> paidBySee in OfficesSeesPay())
        {
            int due = paidBySee.Sum(FeeOf);
            int means = MeansOf(paidBySee.Key, drawn);

            if (due <= means)
            {
                continue;
            }

            _shortSeeIds.Add(paidBySee.Key);

            foreach (Office office in paidBySee)
            {
                int fee = FeeOf(office);
                int unpaid = fee - (int)((long)fee * means / due);
                lines.Add(new AccountLine(office.HolderClanId!, AccountKind.OfficeFees, -unpaid));
                lines.Add(new AccountLine(paidBySee.Key, AccountKind.OfficeFeesPaid, unpaid));
            }
        }

        return lines;
    }

    private IEnumerable<IGrouping<string, Office>> OfficesSeesPay() =>
        _officeRepository.GetAll()
            .Where(office => office.HolderClanId is not null
                             && office.GrantedByPatronId is not null
                             && _shireMap.IsSee(office.GrantedByPatronId))
            .GroupBy(office => office.GrantedByPatronId!);

    /// <summary>What the see can spend on fees today: its treasury and the day's takings, never less than nothing.</summary>
    private int MeansOf(string seeId, IReadOnlyList<AccountLine> drawn)
    {
        int takings = drawn
            .Where(line => line.PartyId == seeId && line.Kind != AccountKind.OfficeFeesPaid)
            .Sum(line => line.Amount);

        return Math.Max(0, _seeTreasury.BalanceOf(seeId) + takings);
    }

    private int FeeOf(Office office) => _dailyRate.Of(_officeCatalogue.TermsOf(office.Kind).AnnualFee);
}

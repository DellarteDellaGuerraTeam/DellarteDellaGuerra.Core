using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Duties;
using Bannerlord.Affinities.Domain.Duties.Port;

namespace Bannerlord.Affinities.Ledger;

/// <summary>
/// The open duty of each of the player's offices on the Offices page, under the office: "Duty: hold
/// the county court at Warwick", with its day, what it earns and what leaving it costs.
/// </summary>
public sealed class DutyRows
{
    private readonly DutyAffairs _dutyAffairs;
    private readonly DutyDischarge _dutyDischarge;
    private readonly IDutyRepository _dutyRepository;
    private readonly DutyWords _dutyWords;

    public DutyRows(
        DutyAffairs dutyAffairs,
        DutyDischarge dutyDischarge,
        IDutyRepository dutyRepository,
        DutyWords dutyWords)
    {
        _dutyAffairs = dutyAffairs;
        _dutyDischarge = dutyDischarge;
        _dutyRepository = dutyRepository;
        _dutyWords = dutyWords;
    }

    /// <summary>The row of the open duty of the house's office, to stand directly under the office's own row; none when no duty is open.</summary>
    public IReadOnlyList<LedgerRow> RowsOf(string clanId, string officeId) =>
        _dutyAffairs.OpenOf(clanId)
            .Where(open => open.Office.Id == officeId)
            .Select(open => new LedgerRow(
                _dutyWords.RowTitle(open.Duty, open.Office),
                _dutyWords.RowDetail(
                    open.Duty, open.Office, _dutyDischarge.PatronOf(open.Office, clanId),
                    _dutyRepository.FindCycle(open.Office.Id)?.NeglectedInARow ?? 0)))
            .ToList();
}

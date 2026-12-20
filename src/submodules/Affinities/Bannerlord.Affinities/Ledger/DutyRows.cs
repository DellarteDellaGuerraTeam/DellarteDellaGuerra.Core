using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Duties;
using Bannerlord.Affinities.Domain.Duties.Port;

namespace Bannerlord.Affinities.Ledger;

/// <summary>
/// The open duties of the player's offices on the Offices page, the soonest due first: "Duty: hold
/// the county court at Warwick", with its day, what it earns and what leaving it costs.
/// </summary>
public sealed class DutyRows
{
    private readonly CampaignLookup _campaignLookup;
    private readonly DutyAffairs _dutyAffairs;
    private readonly DutyDischarge _dutyDischarge;
    private readonly IDutyRepository _dutyRepository;
    private readonly DutyWords _dutyWords;

    public DutyRows(
        CampaignLookup campaignLookup,
        DutyAffairs dutyAffairs,
        DutyDischarge dutyDischarge,
        IDutyRepository dutyRepository,
        DutyWords dutyWords)
    {
        _campaignLookup = campaignLookup;
        _dutyAffairs = dutyAffairs;
        _dutyDischarge = dutyDischarge;
        _dutyRepository = dutyRepository;
        _dutyWords = dutyWords;
    }

    public IReadOnlyList<LedgerRow> Rows()
    {
        string? clanId = _campaignLookup.PlayerClanId;

        if (clanId is null)
        {
            return new List<LedgerRow>();
        }

        return _dutyAffairs.Open()
            .Select(open => new LedgerRow(
                _dutyWords.RowTitle(open.Duty, open.Office),
                _dutyWords.RowDetail(
                    open.Duty, open.Office, _dutyDischarge.PatronOf(open.Office, clanId),
                    _dutyRepository.FindCycle(open.Office.Id)?.NeglectedInARow ?? 0)))
            .ToList();
    }
}

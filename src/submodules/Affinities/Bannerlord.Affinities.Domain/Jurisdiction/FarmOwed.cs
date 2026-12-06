using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Jurisdiction.Port;

namespace Bannerlord.Affinities.Domain.Jurisdiction;

/// <summary>
/// The farm a house pays a shire's governor, seat by seat, and the towns and villages it pays it
/// on: a castle pays nothing itself, a seat that yields no tax owes nothing, a governor pays
/// himself no farm, and none is owed to a governor at war with the lord. <see cref="ShireFarm"/>
/// asks it what each seat pays, so the accounts and the ledger cannot disagree.
/// </summary>
public sealed class FarmOwed
{
    private readonly ShireMap _shireMap;
    private readonly ISeats _seats;
    private readonly IHostilities _hostilities;
    private readonly ISettlementRevenue _settlementRevenue;
    private readonly PowerRules _powerRules;

    public FarmOwed(
        ShireMap shireMap,
        ISeats seats,
        IHostilities hostilities,
        ISettlementRevenue settlementRevenue,
        PowerRules powerRules)
    {
        _shireMap = shireMap;
        _seats = seats;
        _hostilities = hostilities;
        _settlementRevenue = settlementRevenue;
        _powerRules = powerRules;
    }

    /// <summary>
    /// The towns and villages of the lord's in the shire that the farm is owed on, whatever they
    /// happen to yield today, so that a seat with no tax this day stays named.
    /// </summary>
    public IReadOnlyList<string> SettlementsOf(Shire shire, string lordClanId)
    {
        string? governorId = _shireMap.GovernorOf(shire);

        return shire.Seats
            .Where(seat => _seats.LordClanOf(seat.SettlementId) == lordClanId && IsOwedOn(seat, lordClanId, governorId))
            .Select(seat => seat.SettlementId)
            .ToList();
    }

    /// <summary>
    /// The day's farm the lord of a seat pays the shire's governor on it: none on a castle, none on
    /// a seat too poor to yield any, none to no governor, to himself or to a governor he is at war with.
    /// </summary>
    public int FarmOn(ShireSeat seat, string lordClanId, string? governorId)
    {
        if (!IsOwedOn(seat, lordClanId, governorId))
        {
            return 0;
        }

        return (int)(_settlementRevenue.DailyTaxOf(seat.SettlementId) * _powerRules.FarmRate);
    }

    private bool IsOwedOn(ShireSeat seat, string lordClanId, string? governorId) =>
        seat.Kind != SeatKind.Castle && governorId is not null && governorId != lordClanId
        && !_hostilities.AreHostile(lordClanId, governorId);
}

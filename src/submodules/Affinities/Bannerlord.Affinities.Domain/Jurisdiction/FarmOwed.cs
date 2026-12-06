using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Jurisdiction.Port;

namespace Bannerlord.Affinities.Domain.Jurisdiction;

/// <summary>
/// The towns and villages of a shire on which a house pays the shire's farm to its governor. It
/// asks what <see cref="ShireFarm"/> asks: a castle pays nothing itself, a seat that yields no tax
/// owes nothing, a governor pays himself no farm, and none is owed to a governor at war with the lord.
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

    public IReadOnlyList<string> SettlementsOf(Shire shire, string lordClanId)
    {
        string? governorId = _shireMap.GovernorOf(shire);

        if (governorId is null || governorId == lordClanId || _hostilities.AreHostile(lordClanId, governorId))
        {
            return new List<string>();
        }

        return shire.Seats
            .Where(seat => seat.Kind != SeatKind.Castle && _seats.LordClanOf(seat.SettlementId) == lordClanId)
            .Where(seat => (int)(_settlementRevenue.DailyTaxOf(seat.SettlementId) * _powerRules.FarmRate) > 0)
            .Select(seat => seat.SettlementId)
            .ToList();
    }
}

using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Accounts;
using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Jurisdiction.Port;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Offices.Port;

namespace Bannerlord.Affinities.Domain.Jurisdiction;

/// <summary>
/// What government and power take out of a shire's taxes. Whoever governs the shire takes its
/// farm from every lord's town and village there: the Crown in a royal shire, the palatine lord
/// in a county palatine, the bishop's see in a palatinate of the Church. The sheriff keeps part of
/// the farm he collects. The house whose affinity dominates the shire takes douceurs from lords
/// who are not of it, which is how a magnate profits from a country he does not own. A lord pays
/// neither to a house he is at war with; a see is at war with nobody.
/// </summary>
public sealed class ShireFarm : IAccountSource
{
    private readonly ShireMap _shireMap;
    private readonly ISeats _seats;
    private readonly IHostilities _hostilities;
    private readonly ISettlementRevenue _settlementRevenue;
    private readonly IOfficeRepository _officeRepository;
    private readonly RegionalPower _regionalPower;
    private readonly FarmOwed _farmOwed;
    private readonly PowerRules _powerRules;

    public ShireFarm(
        ShireMap shireMap,
        ISeats seats,
        IHostilities hostilities,
        ISettlementRevenue settlementRevenue,
        IOfficeRepository officeRepository,
        RegionalPower regionalPower,
        FarmOwed farmOwed,
        PowerRules powerRules)
    {
        _shireMap = shireMap;
        _seats = seats;
        _hostilities = hostilities;
        _settlementRevenue = settlementRevenue;
        _officeRepository = officeRepository;
        _regionalPower = regionalPower;
        _farmOwed = farmOwed;
        _powerRules = powerRules;
    }

    public IReadOnlyList<AccountLine> Draw()
    {
        var lines = new List<AccountLine>();

        foreach (Shire shire in _shireMap.All())
        {
            string? governorId = _shireMap.GovernorOf(shire);
            string? dominantClanId = _regionalPower.Assess(shire).DominantClanId;
            string? sheriffClanId = _officeRepository.InShire(shire.Id)
                .FirstOrDefault(office => office.Kind == OfficeKind.Sheriff)?.HolderClanId;

            foreach (ShireSeat seat in shire.Seats)
            {
                string? lordClanId = _seats.LordClanOf(seat.SettlementId);
                int tax = seat.Kind == SeatKind.Castle ? 0 : _settlementRevenue.DailyTaxOf(seat.SettlementId);

                if (lordClanId is null || tax <= 0)
                {
                    continue;
                }

                TakeFarm(lines, seat, lordClanId, governorId, sheriffClanId);
                TakeDouceurs(lines, lordClanId, governorId, dominantClanId, tax);
            }
        }

        return lines;
    }

    private void TakeFarm(
        List<AccountLine> lines, ShireSeat seat, string lordClanId, string? governorId, string? sheriffClanId)
    {
        int farm = _farmOwed.FarmOn(seat, lordClanId, governorId);

        if (governorId is null || farm <= 0)
        {
            return;
        }

        // The sheriff keeps his part only when he is someone other than the governor he collects for.
        int sheriffCut = sheriffClanId is null || sheriffClanId == governorId
            ? 0
            : (int)(farm * _powerRules.SheriffShare);

        lines.Add(new AccountLine(lordClanId, AccountKind.ShireFarmPaid, -farm));
        lines.Add(new AccountLine(governorId, AccountKind.ShireFarm, farm - sheriffCut));

        if (sheriffCut > 0)
        {
            lines.Add(new AccountLine(sheriffClanId!, AccountKind.SheriffProfits, sheriffCut));
        }
    }

    private void TakeDouceurs(
        List<AccountLine> lines, string lordClanId, string? governorId, string? dominantClanId, int tax)
    {
        int douceur = (int)(tax * _powerRules.DouceurRate);

        if (dominantClanId is null || dominantClanId == lordClanId || dominantClanId == governorId || douceur <= 0)
        {
            return;
        }

        if (_hostilities.AreHostile(lordClanId, dominantClanId))
        {
            return;
        }

        lines.Add(new AccountLine(lordClanId, AccountKind.DouceursPaid, -douceur));
        lines.Add(new AccountLine(dominantClanId, AccountKind.Douceurs, douceur));
    }
}

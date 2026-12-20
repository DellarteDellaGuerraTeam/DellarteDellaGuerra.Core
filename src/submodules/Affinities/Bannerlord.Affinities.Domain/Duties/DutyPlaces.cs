using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Duties.Port;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Domain.Offices;

namespace Bannerlord.Affinities.Domain.Duties;

/// <summary>
/// Where a duty is done. A bailiff, steward or constable does his at his own seat. The sheriff and
/// the justice sit at a town of the shire, or at a castle where it has no town; the warden
/// strengthens a castle of the march. Which of several is drawn. A duty in the field has no place.
/// </summary>
public sealed class DutyPlaces
{
    private readonly ShireMap _shireMap;
    private readonly DutyPlans _dutyPlans;
    private readonly IDutyDraw _dutyDraw;

    public DutyPlaces(ShireMap shireMap, DutyPlans dutyPlans, IDutyDraw dutyDraw)
    {
        _shireMap = shireMap;
        _dutyPlans = dutyPlans;
        _dutyDraw = dutyDraw;
    }

    /// <summary>Whether the duty can be laid at all: a court or a castle to strengthen needs a place in the shire.</summary>
    public bool HasPlaceFor(Office office, DutyKind kind) =>
        _dutyPlans.IsInTheField(kind) || Candidates(office, kind).Count > 0;

    /// <summary>The place drawn for the duty, or null for a duty in the field or one with nowhere to be done.</summary>
    public string? Draw(Office office, DutyKind kind)
    {
        if (_dutyPlans.IsInTheField(kind))
        {
            return null;
        }

        IReadOnlyList<string> candidates = Candidates(office, kind);

        return candidates.Count == 0 ? null : candidates[_dutyDraw.Below(candidates.Count)];
    }

    private IReadOnlyList<string> Candidates(Office office, DutyKind kind)
    {
        if (office.SeatId != office.ShireId)
        {
            return new[] { office.SeatId };
        }

        IReadOnlyList<ShireSeat> seats = _shireMap.Find(office.ShireId)?.Seats ?? new List<ShireSeat>();

        if (kind == DutyKind.StrengthenMarchCastle)
        {
            return Of(seats, SeatKind.Castle);
        }

        IReadOnlyList<string> towns = Of(seats, SeatKind.Town);

        return towns.Count > 0 ? towns : Of(seats, SeatKind.Castle);
    }

    private static IReadOnlyList<string> Of(IReadOnlyList<ShireSeat> seats, SeatKind kind) =>
        seats.Where(seat => seat.Kind == kind).Select(seat => seat.SettlementId).ToList();
}

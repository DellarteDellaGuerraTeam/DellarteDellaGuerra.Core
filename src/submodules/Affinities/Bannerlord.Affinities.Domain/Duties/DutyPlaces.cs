using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Duties.Port;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Domain.Offices;

namespace Bannerlord.Affinities.Domain.Duties;

/// <summary>
/// Where a duty is done. A bailiff, steward or constable does his at his own seat. The sheriff and
/// the justice sit at a town of the shire, or at a castle where it has no town; the warden
/// strengthens a castle of the march. Which of several is drawn. A place besieged, raided or held
/// by the player's enemy is not drawn. A duty in the field has no place.
/// </summary>
public sealed class DutyPlaces
{
    private readonly ShireMap _shireMap;
    private readonly DutyPlans _dutyPlans;
    private readonly IDutyDraw _dutyDraw;
    private readonly DutyGround _dutyGround;

    public DutyPlaces(ShireMap shireMap, DutyPlans dutyPlans, IDutyDraw dutyDraw, DutyGround dutyGround)
    {
        _shireMap = shireMap;
        _dutyPlans = dutyPlans;
        _dutyDraw = dutyDraw;
        _dutyGround = dutyGround;
    }

    /// <summary>Whether the duty can be laid at all: a court or a castle to strengthen needs a place in the shire.</summary>
    public bool HasPlaceFor(Office office, DutyKind kind, string clanId) =>
        _dutyPlans.IsInTheField(kind) || Candidates(office, kind, clanId).Count > 0;

    /// <summary>
    /// The place drawn for the duty, or null for a duty in the field or one with nowhere to be done.
    /// The place to pass over (the last court's) is drawn only when there is no other.
    /// </summary>
    public string? Draw(Office office, DutyKind kind, string clanId, string? passOver = null)
    {
        if (_dutyPlans.IsInTheField(kind))
        {
            return null;
        }

        IReadOnlyList<string> candidates = Candidates(office, kind, clanId);
        List<string> others = candidates.Where(placeId => placeId != passOver).ToList();
        IReadOnlyList<string> drawn = others.Count > 0 ? others : candidates;

        return drawn.Count == 0 ? null : drawn[_dutyDraw.Below(drawn.Count)];
    }

    private IReadOnlyList<string> Candidates(Office office, DutyKind kind, string clanId)
    {
        if (office.SeatId != office.ShireId)
        {
            return Reachable(new[] { office.SeatId }, clanId);
        }

        IReadOnlyList<ShireSeat> seats = _shireMap.Find(office.ShireId)?.Seats ?? new List<ShireSeat>();

        if (kind == DutyKind.StrengthenMarchCastle)
        {
            return Reachable(Of(seats, SeatKind.Castle), clanId);
        }

        IReadOnlyList<string> towns = Reachable(Of(seats, SeatKind.Town), clanId);

        return towns.Count > 0 ? towns : Reachable(Of(seats, SeatKind.Castle), clanId);
    }

    private IReadOnlyList<string> Reachable(IReadOnlyList<string> placeIds, string clanId) =>
        placeIds.Where(placeId => _dutyGround.PlaceHindrance(placeId, clanId) == DutyHindrance.None).ToList();

    private static IReadOnlyList<string> Of(IReadOnlyList<ShireSeat> seats, SeatKind kind) =>
        seats.Where(seat => seat.Kind == kind).Select(seat => seat.SettlementId).ToList();
}

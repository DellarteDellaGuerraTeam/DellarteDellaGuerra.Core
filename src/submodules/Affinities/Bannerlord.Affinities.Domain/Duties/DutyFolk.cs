using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Duties.Port;

namespace Bannerlord.Affinities.Domain.Duties;

/// <summary>
/// Whom a duty of the rolls touches at its place: a notable there (the reeve's or the clerk's
/// people), else the head of the house that holds the place, unless that is the player's own house
/// or the office's patron, whose favour already answers for it. Nobody, when neither is there.
/// </summary>
public sealed class DutyFolk
{
    private readonly IPlaceNotables _placeNotables;
    private readonly ISeats _seats;

    public DutyFolk(IPlaceNotables placeNotables, ISeats seats)
    {
        _placeNotables = placeNotables;
        _seats = seats;
    }

    public (string? HeroId, string? ClanId) At(string? placeId, string playerClanId, string? patronId)
    {
        if (placeId is null)
        {
            return (null, null);
        }

        string? notableId = _placeNotables.NotableOf(placeId);

        if (notableId is not null)
        {
            return (notableId, null);
        }

        string? lordId = _seats.LordClanOf(placeId);

        return lordId is null || lordId == playerClanId || lordId == patronId ? (null, null) : (null, lordId);
    }
}

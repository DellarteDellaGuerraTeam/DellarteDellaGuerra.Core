using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Duties.Port;
using Bannerlord.Affinities.Domain.Service.Port;

namespace Bannerlord.Affinities.Domain.Duties;

public enum DutyHindrance
{
    None,

    /// <summary>The player is held a prisoner.</summary>
    Captive,

    /// <summary>The place of the duty is under siege.</summary>
    Besieged,

    /// <summary>The place of the duty is held by a house at war with the player's.</summary>
    HeldByEnemy
}

/// <summary>
/// What keeps a duty from being done through no fault of the officer: he is a prisoner, or its
/// place is besieged or held by his enemy. A duty so hindered when it lapses is not neglect.
/// </summary>
public sealed class DutyGround
{
    private readonly IAttendance _attendance;
    private readonly ISieges _sieges;
    private readonly ISeats _seats;
    private readonly IHostilities _hostilities;

    public DutyGround(IAttendance attendance, ISieges sieges, ISeats seats, IHostilities hostilities)
    {
        _attendance = attendance;
        _sieges = sieges;
        _seats = seats;
        _hostilities = hostilities;
    }

    public DutyHindrance HindranceOf(Duty duty, string heroId, string clanId)
    {
        if (_attendance.IsHeld(heroId))
        {
            return DutyHindrance.Captive;
        }

        if (duty.PlaceId is null)
        {
            return DutyHindrance.None;
        }

        if (_sieges.IsBesieged(duty.PlaceId))
        {
            return DutyHindrance.Besieged;
        }

        string? lordId = _seats.LordClanOf(duty.PlaceId);

        return lordId is not null && _hostilities.AreHostile(clanId, lordId) ? DutyHindrance.HeldByEnemy : DutyHindrance.None;
    }
}

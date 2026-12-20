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
    HeldByEnemy,

    /// <summary>The village of the duty is being raided, or lies looted.</summary>
    Raided,

    /// <summary>No band was abroad in the shire to beat for a duty of the field.</summary>
    NoOutlaws
}

/// <summary>
/// What keeps a duty from being done through no fault of the officer: he is a prisoner; its place
/// is besieged, raided or held by his enemy; or, for a duty of the field, no band worth fighting
/// is abroad in the shire. A duty so hindered when it lapses is not neglect.
/// </summary>
public sealed class DutyGround
{
    private readonly IAttendance _attendance;
    private readonly ISieges _sieges;
    private readonly ISeats _seats;
    private readonly IHostilities _hostilities;
    private readonly IOutlawsAbroad _outlawsAbroad;
    private readonly DutyPlans _dutyPlans;
    private readonly DutyRules _dutyRules;

    public DutyGround(
        IAttendance attendance,
        ISieges sieges,
        ISeats seats,
        IHostilities hostilities,
        IOutlawsAbroad outlawsAbroad,
        DutyPlans dutyPlans,
        DutyRules dutyRules)
    {
        _attendance = attendance;
        _sieges = sieges;
        _seats = seats;
        _hostilities = hostilities;
        _outlawsAbroad = outlawsAbroad;
        _dutyPlans = dutyPlans;
        _dutyRules = dutyRules;
    }

    /// <summary>What hinders the duty now. ShireId is the office's shire, where a duty of the field is done.</summary>
    public DutyHindrance HindranceOf(Duty duty, string heroId, string clanId, string shireId)
    {
        if (_attendance.IsHeld(heroId))
        {
            return DutyHindrance.Captive;
        }

        return duty.PlaceId is null ? FieldHindrance(duty, clanId, shireId) : PlaceHindrance(duty.PlaceId, clanId);
    }

    /// <summary>What hinders any duty at the place now: a siege, a raid or an enemy's hold.</summary>
    public DutyHindrance PlaceHindrance(string placeId, string clanId)
    {
        if (_sieges.IsBesieged(placeId))
        {
            return DutyHindrance.Besieged;
        }

        if (_sieges.IsRaided(placeId))
        {
            return DutyHindrance.Raided;
        }

        string? lordId = _seats.LordClanOf(placeId);

        return lordId is not null && _hostilities.AreHostile(clanId, lordId) ? DutyHindrance.HeldByEnemy : DutyHindrance.None;
    }

    private DutyHindrance FieldHindrance(Duty duty, string clanId, string shireId)
    {
        int band = _dutyRules.OutlawBandAtLeast;
        bool abroad = _outlawsAbroad.OutlawBandIn(shireId, band)
                      || (_dutyPlans.CountsEnemies(duty.Kind) && _outlawsAbroad.EnemyBandIn(clanId, shireId, band));

        return abroad ? DutyHindrance.None : DutyHindrance.NoOutlaws;
    }
}

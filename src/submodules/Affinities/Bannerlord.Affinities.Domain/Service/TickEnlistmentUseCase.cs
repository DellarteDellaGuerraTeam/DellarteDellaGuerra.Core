using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Service.Port;
using Bannerlord.Affinities.Domain.Standing;

namespace Bannerlord.Affinities.Domain.Service;

public enum EnlistmentDay
{
    NotEnlisted,
    Served,
    Absent,
    Deserted,
    Idle,
    LordDied,
    AtWarWithLord,
    LordOfAnotherRealm,
    LeadsOwnCompany
}

/// <summary>
/// One day of soldiering. A soldier found with the lord is paid and the day counts; a soldier who
/// stays away too long is struck off as a deserter. While the lord keeps no company, or the
/// soldier is held a prisoner, the term waits: no day counts, none is paid, and nobody deserts.
/// When the lord is dead, at war with the soldier's house or of another realm, or the soldier has
/// risen to lead men of his own, the soldier is let go without blame.
/// </summary>
public sealed class TickEnlistmentUseCase
{
    private readonly IEnlistmentRepository _enlistmentRepository;
    private readonly IAttendance _attendance;
    private readonly IServiceRoll _serviceRoll;
    private readonly IPurse _purse;
    private readonly StandingLadder _standingLadder;
    private readonly RecordDeedUseCase _recordDeedUseCase;
    private readonly ServiceRules _serviceRules;
    private readonly EnlistmentRelease _enlistmentRelease;

    public TickEnlistmentUseCase(
        IEnlistmentRepository enlistmentRepository,
        IAttendance attendance,
        IServiceRoll serviceRoll,
        IPurse purse,
        StandingLadder standingLadder,
        RecordDeedUseCase recordDeedUseCase,
        ServiceRules serviceRules,
        EnlistmentRelease enlistmentRelease)
    {
        _enlistmentRepository = enlistmentRepository;
        _attendance = attendance;
        _serviceRoll = serviceRoll;
        _purse = purse;
        _standingLadder = standingLadder;
        _recordDeedUseCase = recordDeedUseCase;
        _serviceRules = serviceRules;
        _enlistmentRelease = enlistmentRelease;
    }

    public EnlistmentDay Execute(string heroId, float day)
    {
        Enlistment? enlistment = _enlistmentRepository.Find(heroId);

        if (enlistment is null)
        {
            return EnlistmentDay.NotEnlisted;
        }

        EnlistmentDay? release = _enlistmentRelease.Of(enlistment);

        if (release is not null)
        {
            _enlistmentRepository.Remove(heroId);

            return release.Value;
        }

        if (!_attendance.KeepsCompany(enlistment.LordHeroId) || _attendance.IsHeld(heroId))
        {
            _enlistmentRepository.Save(enlistment with { LastAttendedDay = day });

            return EnlistmentDay.Idle;
        }

        if (!_attendance.IsAttending(heroId, enlistment.LordHeroId))
        {
            return StayAway(enlistment, day);
        }

        int daysServed = enlistment.DaysServed + 1;
        _enlistmentRepository.Save(enlistment with { LastAttendedDay = day, DaysServed = daysServed });
        _serviceRoll.AddDay(heroId, enlistment.LordClanId);
        _purse.Give(heroId, _serviceRules.DailyWageFor(_standingLadder.RankOf(heroId)));

        if (daysServed % _serviceRules.DaysPerFavourReward == 0)
        {
            _recordDeedUseCase.Execute(heroId, enlistment.LordClanId, DeedKind.WeekOfService, day);
        }

        return EnlistmentDay.Served;
    }

    private EnlistmentDay StayAway(Enlistment enlistment, float day)
    {
        if (day - enlistment.LastAttendedDay <= _serviceRules.DesertionAfterDays)
        {
            return EnlistmentDay.Absent;
        }

        _enlistmentRepository.Remove(enlistment.HeroId);
        _recordDeedUseCase.Execute(enlistment.HeroId, enlistment.LordClanId, DeedKind.Desertion, day);

        return EnlistmentDay.Deserted;
    }
}

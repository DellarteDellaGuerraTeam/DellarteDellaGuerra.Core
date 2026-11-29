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
    Idle
}

/// <summary>
/// One day of soldiering. A soldier found with the lord is paid and the day counts; a soldier who
/// stays away too long is struck off as a deserter. While the lord keeps no company the term
/// waits: no day counts, none is paid, and nobody deserts.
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

    public TickEnlistmentUseCase(
        IEnlistmentRepository enlistmentRepository,
        IAttendance attendance,
        IServiceRoll serviceRoll,
        IPurse purse,
        StandingLadder standingLadder,
        RecordDeedUseCase recordDeedUseCase,
        ServiceRules serviceRules)
    {
        _enlistmentRepository = enlistmentRepository;
        _attendance = attendance;
        _serviceRoll = serviceRoll;
        _purse = purse;
        _standingLadder = standingLadder;
        _recordDeedUseCase = recordDeedUseCase;
        _serviceRules = serviceRules;
    }

    public EnlistmentDay Execute(string heroId, float day)
    {
        Enlistment? enlistment = _enlistmentRepository.Find(heroId);

        if (enlistment is null)
        {
            return EnlistmentDay.NotEnlisted;
        }

        if (!_attendance.KeepsCompany(enlistment.LordHeroId))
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

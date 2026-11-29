using Bannerlord.Affinities.Domain.Service.Port;

namespace Bannerlord.Affinities.Domain.Service;

public enum DischargeResult
{
    NotEnlisted,
    Honourable,
    Early,
    Released
}

/// <summary>
/// A soldier leaves the lord's company. Leaving before the term is served costs favour, unless
/// the lord keeps no company to hold him to it.
/// </summary>
public sealed class DischargeUseCase
{
    private readonly IEnlistmentRepository _enlistmentRepository;
    private readonly IAttendance _attendance;
    private readonly RecordDeedUseCase _recordDeedUseCase;
    private readonly ServiceRules _serviceRules;

    public DischargeUseCase(
        IEnlistmentRepository enlistmentRepository,
        IAttendance attendance,
        RecordDeedUseCase recordDeedUseCase,
        ServiceRules serviceRules)
    {
        _enlistmentRepository = enlistmentRepository;
        _attendance = attendance;
        _recordDeedUseCase = recordDeedUseCase;
        _serviceRules = serviceRules;
    }

    public DischargeResult Execute(string heroId, float day)
    {
        Enlistment? enlistment = _enlistmentRepository.Find(heroId);

        if (enlistment is null)
        {
            return DischargeResult.NotEnlisted;
        }

        _enlistmentRepository.Remove(heroId);

        if (enlistment.DaysServed >= _serviceRules.MinimumTermDays)
        {
            return DischargeResult.Honourable;
        }

        if (!_attendance.KeepsCompany(enlistment.LordHeroId))
        {
            return DischargeResult.Released;
        }

        _recordDeedUseCase.Execute(heroId, enlistment.LordClanId, DeedKind.EarlyDischarge, day);

        return DischargeResult.Early;
    }
}

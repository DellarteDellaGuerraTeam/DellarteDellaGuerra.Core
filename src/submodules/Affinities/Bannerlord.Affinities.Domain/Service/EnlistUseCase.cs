using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Service.Port;
using Bannerlord.Affinities.Domain.Standing;

namespace Bannerlord.Affinities.Domain.Service;

public enum EnlistResult
{
    Enlisted,
    AlreadyEnlisted,
    OwnHouse,
    Hostile,
    TooGreat,
    NoCompany
}

/// <summary>
/// A hero takes a lord's wages and joins his company as a soldier. A baron leads men of his own
/// and does not enlist, and a lord with no company in the field has no place to give.
/// </summary>
public sealed class EnlistUseCase
{
    private readonly IEnlistmentRepository _enlistmentRepository;
    private readonly IHouseholds _households;
    private readonly IHostilities _hostilities;
    private readonly IAttendance _attendance;
    private readonly StandingLadder _standingLadder;
    private readonly ServiceRules _serviceRules;

    public EnlistUseCase(
        IEnlistmentRepository enlistmentRepository,
        IHouseholds households,
        IHostilities hostilities,
        IAttendance attendance,
        StandingLadder standingLadder,
        ServiceRules serviceRules)
    {
        _enlistmentRepository = enlistmentRepository;
        _households = households;
        _hostilities = hostilities;
        _attendance = attendance;
        _standingLadder = standingLadder;
        _serviceRules = serviceRules;
    }

    public EnlistResult Execute(string heroId, string lordHeroId, string lordClanId, float day)
    {
        EnlistResult refusal = Refusal(heroId, lordHeroId, lordClanId);

        if (refusal != EnlistResult.Enlisted)
        {
            return refusal;
        }

        _enlistmentRepository.Save(new Enlistment(heroId, lordHeroId, lordClanId, day, day, 0));

        return EnlistResult.Enlisted;
    }

    /// <summary>Why the hero could not enlist with the lord now, or Enlisted when nothing bars it. Changes nothing.</summary>
    public EnlistResult Refusal(string heroId, string lordHeroId, string lordClanId)
    {
        if (_enlistmentRepository.Find(heroId) is not null)
        {
            return EnlistResult.AlreadyEnlisted;
        }

        string? ownClanId = _households.ClanOf(heroId);

        if (ownClanId == lordClanId)
        {
            return EnlistResult.OwnHouse;
        }

        if (ownClanId is not null && _hostilities.AreHostile(ownClanId, lordClanId))
        {
            return EnlistResult.Hostile;
        }

        if (_serviceRules.LeadsOwnCompany(_standingLadder.RankOf(heroId)))
        {
            return EnlistResult.TooGreat;
        }

        return _attendance.KeepsCompany(lordHeroId) ? EnlistResult.Enlisted : EnlistResult.NoCompany;
    }
}

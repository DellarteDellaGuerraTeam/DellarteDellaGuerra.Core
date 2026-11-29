using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Estates;
using Bannerlord.Affinities.Domain.Estates.Port;
using Bannerlord.Affinities.Domain.Service.Port;

namespace Bannerlord.Affinities.Domain.Inheritance;

public enum LiveryResult
{
    Delivered,
    NotInLivery,
    CannotAfford,
    ServiceOwed
}

/// <summary>
/// An heir sues out livery of a manor that fell in at his father's death. The lord hands it over
/// for a relief of a year's rent, or for days served in his company as a soldier.
/// </summary>
public sealed class SueLiveryUseCase
{
    private readonly IManorRepository _manorRepository;
    private readonly IHouseholds _households;
    private readonly IPurse _purse;
    private readonly IServiceRoll _serviceRoll;
    private readonly InheritanceRules _inheritanceRules;

    public SueLiveryUseCase(
        IManorRepository manorRepository,
        IHouseholds households,
        IPurse purse,
        IServiceRoll serviceRoll,
        InheritanceRules inheritanceRules)
    {
        _manorRepository = manorRepository;
        _households = households;
        _purse = purse;
        _serviceRoll = serviceRoll;
        _inheritanceRules = inheritanceRules;
    }

    public int ReliefOf(Manor manor) => manor.AnnualRent * _inheritanceRules.ReliefYears;

    /// <summary>The days of soldiering the heir still owes the guardian for the manor.</summary>
    public int ServiceOwedFor(string heirHeroId, Manor manor)
    {
        if (manor.GuardianClanId is null)
        {
            return 0;
        }

        int served = _serviceRoll.DaysServed(heirHeroId, manor.GuardianClanId) - manor.LiveryServiceBaseline;

        return System.Math.Max(0, _inheritanceRules.LiveryServiceDays - served);
    }

    public LiveryResult PayRelief(string heirHeroId, string clanId, string manorId)
    {
        Manor? manor = InLivery(clanId, manorId);

        if (manor is null)
        {
            return LiveryResult.NotInLivery;
        }

        if (_purse.GoldOf(heirHeroId) < ReliefOf(manor))
        {
            return LiveryResult.CannotAfford;
        }

        _purse.Take(heirHeroId, ReliefOf(manor));
        string? guardianHeroId = manor.GuardianClanId is null ? null : _households.HeadOf(manor.GuardianClanId);

        if (guardianHeroId is not null)
        {
            _purse.Give(guardianHeroId, ReliefOf(manor));
        }

        Deliver(manor);

        return LiveryResult.Delivered;
    }

    public LiveryResult ByService(string heirHeroId, string clanId, string manorId)
    {
        Manor? manor = InLivery(clanId, manorId);

        if (manor is null)
        {
            return LiveryResult.NotInLivery;
        }

        if (ServiceOwedFor(heirHeroId, manor) > 0)
        {
            return LiveryResult.ServiceOwed;
        }

        Deliver(manor);

        return LiveryResult.Delivered;
    }

    private Manor? InLivery(string clanId, string manorId)
    {
        Manor? manor = _manorRepository.Find(manorId);

        return manor is not null && manor.HolderClanId == clanId && manor.Status == ManorStatus.InLivery
            ? manor
            : null;
    }

    private void Deliver(Manor manor)
    {
        _manorRepository.Save(manor with
        {
            Status = ManorStatus.Held,
            GuardianClanId = null,
            LiveryServiceBaseline = 0
        });
    }
}

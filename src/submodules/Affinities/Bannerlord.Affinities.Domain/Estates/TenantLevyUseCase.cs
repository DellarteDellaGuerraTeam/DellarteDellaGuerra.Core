using System;
using Bannerlord.Affinities.Domain.Estates.Port;

namespace Bannerlord.Affinities.Domain.Estates;

/// <summary>
/// A holder calls up the tenants of his manors in a village. Each manor yields men in proportion
/// to its rent, up to a limit, and can be called on again only after a season.
/// </summary>
public sealed class TenantLevyUseCase
{
    private readonly IManorRepository _manorRepository;
    private readonly EstateIncome _estateIncome;
    private readonly EstateRules _estateRules;

    public TenantLevyUseCase(
        IManorRepository manorRepository,
        EstateIncome estateIncome,
        EstateRules estateRules)
    {
        _manorRepository = manorRepository;
        _estateIncome = estateIncome;
        _estateRules = estateRules;
    }

    /// <summary>The men the house could call up in the village today.</summary>
    public int Available(string clanId, string villageId, float day)
    {
        int men = 0;

        foreach (Manor manor in _manorRepository.InVillage(villageId))
        {
            if (CanLevy(manor, clanId, day))
            {
                men += TenantsOf(manor);
            }
        }

        return men;
    }

    /// <summary>Calls the tenants up and returns how many answered.</summary>
    public int Execute(string clanId, string villageId, float day)
    {
        int men = 0;

        foreach (Manor manor in _manorRepository.InVillage(villageId))
        {
            if (!CanLevy(manor, clanId, day))
            {
                continue;
            }

            men += TenantsOf(manor);
            _manorRepository.Save(manor with { LastLevyDay = day });
        }

        return men;
    }

    private bool CanLevy(Manor manor, string clanId, float day)
    {
        if (manor.Status != ManorStatus.Held || manor.HolderClanId != clanId)
        {
            return false;
        }

        if (_estateIncome.CollectorOf(manor) != clanId)
        {
            return false;
        }

        return manor.LastLevyDay is null || day - manor.LastLevyDay >= _estateRules.LevyIntervalDays;
    }

    private int TenantsOf(Manor manor) =>
        Math.Min(
            _estateRules.MostTenantsPerManor,
            Math.Max(1, manor.AnnualRent / _estateRules.RentPerTenantLevied));
}

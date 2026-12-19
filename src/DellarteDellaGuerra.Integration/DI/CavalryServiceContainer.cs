using DellarteDellaGuerra.Integration.Cavalry.Mission;
using DellarteDellaGuerra.Integration.Cavalry.Patches;
using Harmony.DependencyInjection.Patches;
using Microsoft.Extensions.DependencyInjection;

namespace DellarteDellaGuerra.Integration.DI;

public static class CavalryServiceContainer
{
    public static IServiceCollection AddDadgCavalry(this IServiceCollection services)
    {
        services.AddTransient<CavalryChargeCycleMissionLogic>();
        services.AddTransient<BraceAgainstCavalryMissionLogic>();
        services.AddTransient<CavalryCombatLogMissionLogic>();
        services.AddTransient<CavalrySpeedLogMissionLogic>();
        services.AddSingleton<IPatch, GallopWhenCavalryChargesPatch>();
        return services;
    }
}

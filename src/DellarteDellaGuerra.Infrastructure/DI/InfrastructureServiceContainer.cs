using System;
using Bannerlord.Affinities.Api;
using Bannerlord.Cannons.Api;
using Bannerlord.PrivateWars.Api;
using DellarteDellaGuerra.Domain.PrivateWars.Port;
using DellarteDellaGuerra.Infrastructure.Configuration.Providers;
using DellarteDellaGuerra.Infrastructure.PrivateWars;
using DellarteDellaGuerra.Infrastructure.SiegeEngines;
using Microsoft.Extensions.DependencyInjection;

namespace DellarteDellaGuerra.Infrastructure.DI;

public static class InfrastructureServiceContainer
{
    public static IServiceCollection AddDadgInfrastructure(this IServiceCollection services)
    {
        services.AddCannonInfrastructure();
        services.AddPrivateWarsInfrastructure();
        services.AddAffinitiesInfrastructure();
        return services;
    }

    public static IServiceProvider InitializeDadgInfrastructure(this IServiceProvider provider)
    {
        // Eagerly initialize so LoggerFactoryProvider.Set is called before
        // Bannerlord.Cannons SubModule's OnSubModuleLoad reads it.
        provider.GetRequiredService<ICannonApi>();
        // Eagerly create the private-war API so its factory redirects the mechanism's logging to
        // DADG's logger factory before the Bannerlord.PrivateWars SubModule's OnSubModuleLoad reads it.
        provider.GetRequiredService<IPrivateWarsApi>();
        // Likewise for the affinities module, which loads after DADG.
        provider.GetRequiredService<IAffinitiesApi>();
        return provider;
    }

    private static IServiceCollection AddCannonInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton(sp =>
            CannonApiFactory.Create(sp.GetService<Microsoft.Extensions.Logging.ILoggerFactory>()));
        services.AddSingleton<ICannonRepository, CannonRepository>();
        return services;
    }

    private static IServiceCollection AddAffinitiesInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton(sp =>
            AffinitiesApiFactory.Create(sp.GetService<Microsoft.Extensions.Logging.ILoggerFactory>()));
        return services;
    }

    private static IServiceCollection AddPrivateWarsInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<IPrivateWarsFeatureToggle>(sp =>
            new PrivateWarsFeatureToggleConfig(sp.GetRequiredService<DadgConfigWatcher>()));
        services.AddSingleton(sp =>
            PrivateWarsApiFactory.Create(
                sp.GetService<Microsoft.Extensions.Logging.ILoggerFactory>(),
                sp.GetRequiredService<IPrivateWarsFeatureToggle>().IsPrivateWarsEnabled));
        return services;
    }
}

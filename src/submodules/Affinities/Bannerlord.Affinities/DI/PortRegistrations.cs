using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Estates.Port;
using Bannerlord.Affinities.Domain.Jurisdiction.Port;
using Bannerlord.Affinities.Domain.Offices.Port;
using Bannerlord.Affinities.Domain.Patronage.Port;
using Bannerlord.Affinities.Domain.Retaining.Port;
using Bannerlord.Affinities.Domain.Service.Port;
using Bannerlord.Affinities.Domain.Standing;
using Bannerlord.Affinities.Domain.Standing.Port;
using Bannerlord.Affinities.Domain.Talk.Port;
using Bannerlord.Affinities.Registry;
using Bannerlord.Affinities.Spi;
using Microsoft.Extensions.DependencyInjection;

namespace Bannerlord.Affinities.DI;

/// <summary>
/// Binds the domain's ports: to the saved registries, to the campaign adapters, and to the
/// indirections a host mod fills through the public API.
/// </summary>
public sealed class PortRegistrations
{
    public void AddTo(IServiceCollection services)
    {
        AddRegistries(services);
        AddCampaignAdapters(services);
        AddHostIndirections(services);
    }

    private void AddRegistries(IServiceCollection services)
    {
        services.AddSingleton<SaveLine>();

        Saved<StandingRegistry, IStandingRepository>(services);
        Saved<DeedLog, IDeedLog>(services);
        Saved<FavourLedger, IFavourLedger>(services);
        Saved<FavourHistory, IFavourHistory>(services);
        Saved<ServiceRoll, IServiceRoll>(services);
        Saved<EnlistmentRegistry, IEnlistmentRepository>(services);
        Saved<IndentureRegistry, IIndentureRepository>(services);
        Saved<GoodLordshipLedger, IGoodLordshipLedger>(services);
        Saved<SeeTreasury, ISeeTreasury>(services);
        Saved<ManorRegistry, IManorRepository>(services);
        Saved<OfficeRegistry, IOfficeRepository>(services);
        Saved<PromiseRegistry, IPromiseRepository>(services);
        Saved<VictoryRoll, IVictoryRoll>(services);

        services.AddSingleton<SoldierCompany>();
        services.AddSingleton<ISavedState>(provider => provider.GetRequiredService<SoldierCompany>());

        Saved<RumourLog, IRumourLog>(services);
        Saved<HeardRumours, IHeardRumours>(services);
    }

    private void Saved<TRegistry, TPort>(IServiceCollection services)
        where TRegistry : class, TPort, ISavedState
        where TPort : class
    {
        services.AddSingleton<TRegistry>();
        services.AddSingleton<TPort>(provider => provider.GetRequiredService<TRegistry>());
        services.AddSingleton<ISavedState>(provider => provider.GetRequiredService<TRegistry>());
    }

    private void AddCampaignAdapters(IServiceCollection services)
    {
        services.AddSingleton<CampaignLookup>();
        services.AddSingleton<IPlayerRealm, CampaignPlayerRealm>();

        services.AddSingleton<CampaignHouseholds>();
        services.AddSingleton<IHouseholds>(provider => provider.GetRequiredService<CampaignHouseholds>());
        services.AddSingleton<IRealms>(provider => provider.GetRequiredService<CampaignHouseholds>());
        services.AddSingleton<IRenown>(provider => provider.GetRequiredService<CampaignHouseholds>());
        services.AddSingleton<ISovereigns>(provider => provider.GetRequiredService<CampaignHouseholds>());
        services.AddSingleton<IExtantHouses>(provider => provider.GetRequiredService<CampaignHouseholds>());
        services.AddSingleton<ILivingHeroes>(provider => provider.GetRequiredService<CampaignHouseholds>());

        services.AddSingleton<CampaignSettlements>();
        services.AddSingleton<ISeats>(provider => provider.GetRequiredService<CampaignSettlements>());
        services.AddSingleton<IVillageState>(provider => provider.GetRequiredService<CampaignSettlements>());
        services.AddSingleton<ISettlementRevenue>(provider => provider.GetRequiredService<CampaignSettlements>());

        services.AddSingleton<IPurse, CampaignPurse>();
        services.AddSingleton<IHostilities, CampaignHostilities>();
        services.AddSingleton<IAttendance, CampaignAttendance>();

        services.AddSingleton<StandingHerald>();
        services.AddSingleton<IStandingHerald>(provider => provider.GetRequiredService<StandingHerald>());
    }

    private void AddHostIndirections(IServiceCollection services)
    {
        services.AddSingleton<HostPrivateHostilities>();
        services.AddSingleton<HostChurchLands>();
        services.AddSingleton<IChurchLands>(provider => provider.GetRequiredService<HostChurchLands>());

        services.AddSingleton<FiefShireProvider>();
        services.AddSingleton<HostShires>();
        services.AddSingleton<IShireProvider>(provider => provider.GetRequiredService<HostShires>());
        services.AddSingleton<IShireDrawing>(provider => provider.GetRequiredService<HostShires>());
        services.AddSingleton<IShireAuthority>(provider => provider.GetRequiredService<HostShires>());

        services.AddSingleton<HostPeerage>();
        services.AddSingleton<IPeerage>(provider => new SovereignPeerage(
            provider.GetRequiredService<ISovereigns>(), provider.GetRequiredService<HostPeerage>()));

        services.AddSingleton<HostLesserGentry>();
        services.AddSingleton<ILesserGentry>(provider => provider.GetRequiredService<HostLesserGentry>());

        services.AddSingleton<HostOverlords>();
        services.AddSingleton<IOverlords>(provider => provider.GetRequiredService<HostOverlords>());

        services.AddSingleton<HostBaronies>();
        services.AddSingleton<IBaronies>(provider => provider.GetRequiredService<HostBaronies>());
        services.AddSingleton<IFeuds>(provider => provider.GetRequiredService<HostBaronies>());
    }
}

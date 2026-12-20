using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Behaviours;
using Bannerlord.Affinities.Cheats;
using Bannerlord.Affinities.DI;
using Bannerlord.Affinities.Domain.Duties;
using Bannerlord.Affinities.Domain.Duties.Port;
using Bannerlord.Affinities.Domain.Service;
using Bannerlord.Affinities.Ledger;
using Bannerlord.Affinities.Registry;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Bannerlord.Affinities.Tests.DutiesTests;

public class DutyRegistrationsTests
{
    private readonly IServiceProvider _serviceProvider = new AffinitiesServiceContainer().Build();

    [Theory]
    [InlineData(typeof(DutyRoundCampaignBehavior))]
    [InlineData(typeof(DutyMenuCampaignBehavior))]
    [InlineData(typeof(DutyConsole))]
    [InlineData(typeof(DutyRows))]
    [InlineData(typeof(DoDutyUseCase))]
    [InlineData(typeof(DutyRoundUseCase))]
    public void Build_ResolvesTheDuties(Type serviceType)
    {
        object service = _serviceProvider.GetRequiredService(serviceType);

        Assert.IsType(serviceType, service);
        Assert.Same(service, _serviceProvider.GetRequiredService(serviceType));
    }

    [Fact]
    public void Build_BindsThePortsOfTheDuties_ToTheGameAndTheSavedState()
    {
        Assert.IsType<DutyRegistry>(_serviceProvider.GetRequiredService<IDutyRepository>());
        Assert.IsType<JudgementRoll>(_serviceProvider.GetRequiredService<IJudgementRoll>());
        Assert.IsType<RandomDutyDraw>(_serviceProvider.GetRequiredService<IDutyDraw>());
        Assert.IsType<CampaignProvisions>(_serviceProvider.GetRequiredService<IProvisions>());
        Assert.IsType<CampaignOutlaws>(_serviceProvider.GetRequiredService<IOutlawsAbroad>());
        Assert.IsType<CampaignWorks>(_serviceProvider.GetRequiredService<ISettlementWorks>());
    }

    [Fact]
    public void Build_TellsTheDutiesWhenAnOfficeIsVacated()
    {
        var dutyRepository = _serviceProvider.GetRequiredService<IDutyRepository>();
        dutyRepository.SaveCycle(new DutyCycle("o", 0f, 3f));

        _serviceProvider.GetRequiredService<OfficeRegister>().Vacate(new Office("o", OfficeKind.Sheriff, "s", "s", "player"));

        Assert.Null(dutyRepository.FindCycle("o"));
    }

    [Fact]
    public void Build_PricesTheDeedsOfDuty_WithTheOneSetOfDutyRules()
    {
        var tariff = _serviceProvider.GetRequiredService<DeedTariff>();

        Assert.Equal(_serviceProvider.GetRequiredService<DutyRules>().FavourForDutyDone, tariff.FavourFor(DeedKind.DutyDone));
    }
}

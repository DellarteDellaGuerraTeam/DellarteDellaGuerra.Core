using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Behaviours;
using Bannerlord.Affinities.Cheats;
using Bannerlord.Affinities.DI;
using Bannerlord.Affinities.Domain.Mustering.Port;
using Bannerlord.Affinities.Domain.Talk;
using Bannerlord.Affinities.Registry;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Bannerlord.Affinities.Tests.MusteringTests;

public class MusterRegistrationsTests
{
    private readonly IServiceProvider _serviceProvider = new AffinitiesServiceContainer().Build();

    [Theory]
    [InlineData(typeof(MusterRoundCampaignBehavior))]
    [InlineData(typeof(MusterRideCampaignBehavior))]
    [InlineData(typeof(MusterTalkCampaignBehavior))]
    [InlineData(typeof(MusterMenuCampaignBehavior))]
    [InlineData(typeof(MusterConsole))]
    public void Build_ResolvesTheMuster(Type serviceType)
    {
        object service = _serviceProvider.GetRequiredService(serviceType);

        Assert.IsType(serviceType, service);
        Assert.Same(service, _serviceProvider.GetRequiredService(serviceType));
    }

    [Fact]
    public void Build_KeepsOneRollForTheMustersTheirMemoryAndTheSave()
    {
        MusterRoll musterRoll = _serviceProvider.GetRequiredService<MusterRoll>();

        Assert.Same(musterRoll, _serviceProvider.GetRequiredService<IMusterRoll>());
        Assert.Same(musterRoll, _serviceProvider.GetRequiredService<IMusterMemory>());
        Assert.Contains(musterRoll, _serviceProvider.GetServices<ISavedState>());
    }

    [Fact]
    public void Build_TellsTheTalkOfTheShireOfEveryMuster()
    {
        Assert.IsType<MusterGossip>(_serviceProvider.GetRequiredService<IMusterRumours>());
    }

    [Fact]
    public void Console_GivesItsUsage_WithoutALord()
    {
        MusterConsole musterConsole = _serviceProvider.GetRequiredService<MusterConsole>();

        Assert.Equal("Usage: affinities.muster_call <lordClanId> [days]", musterConsole.Call(new List<string>()));
        Assert.Equal("Usage: affinities.muster_end <lordClanId>", musterConsole.End(new List<string>()));
    }
}

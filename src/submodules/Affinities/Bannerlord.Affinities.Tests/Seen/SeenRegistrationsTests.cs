using Bannerlord.Affinities.Behaviours;
using Bannerlord.Affinities.Cheats;
using Bannerlord.Affinities.DI;
using Bannerlord.Affinities.Seen;
using Bannerlord.Affinities.UI;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Bannerlord.Affinities.Tests.SeenTests;

public class SeenRegistrationsTests
{
    private readonly IServiceProvider _serviceProvider = new AffinitiesServiceContainer().Build();

    [Theory]
    [InlineData(typeof(MapHoverCampaignBehavior))]
    [InlineData(typeof(WhoHoldsOfficeCampaignBehavior))]
    [InlineData(typeof(MapTooltipLines))]
    [InlineData(typeof(SeenLines))]
    [InlineData(typeof(SeenConsole))]
    [InlineData(typeof(QuietFault))]
    public void Build_ResolvesWhatTheMapShows(Type serviceType)
    {
        object service = _serviceProvider.GetRequiredService(serviceType);

        Assert.IsType(serviceType, service);
        Assert.Same(service, _serviceProvider.GetRequiredService(serviceType));
    }

    [Fact]
    public void Build_WeighsPetitionsAsThePlayersOwn()
    {
        Assert.IsType<PlayerPetitions>(_serviceProvider.GetRequiredService<IPetitionCheck>());
    }
}

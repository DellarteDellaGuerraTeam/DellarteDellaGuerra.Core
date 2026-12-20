using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Behaviours;
using Bannerlord.Affinities.Cheats;
using Bannerlord.Affinities.DI;
using Bannerlord.Affinities.Domain.Estates;
using Bannerlord.Affinities.Domain.Quarrels.Port;
using Bannerlord.Affinities.Registry;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Bannerlord.Affinities.Tests.QuarrelsTests;

public class QuarrelRegistrationsTests
{
    private readonly IServiceProvider _serviceProvider = new AffinitiesServiceContainer().Build();

    [Theory]
    [InlineData(typeof(QuarrelRoundCampaignBehavior))]
    [InlineData(typeof(QuarrelTalkCampaignBehavior))]
    [InlineData(typeof(MessengerCampaignBehavior))]
    [InlineData(typeof(QuarrelConsole))]
    [InlineData(typeof(MessengerConsole))]
    [InlineData(typeof(MessengerDesk))]
    public void Build_ResolvesThingsThatComeToYou(Type serviceType)
    {
        object service = _serviceProvider.GetRequiredService(serviceType);

        Assert.IsType(serviceType, service);
        Assert.Same(service, _serviceProvider.GetRequiredService(serviceType));
    }

    [Fact]
    public void Build_KeepsOneRollForTheQuarrels_TheRentsTheyStop_AndTheSave()
    {
        QuarrelRegistry quarrelRegistry = _serviceProvider.GetRequiredService<QuarrelRegistry>();

        Assert.Same(quarrelRegistry, _serviceProvider.GetRequiredService<IQuarrelRoll>());
        Assert.Same(quarrelRegistry, _serviceProvider.GetRequiredService<IContestedHoldings>());
        Assert.Contains(quarrelRegistry, _serviceProvider.GetServices<ISavedState>());
        Assert.Contains(_serviceProvider.GetRequiredService<MessengerRegistry>(), _serviceProvider.GetServices<ISavedState>());
    }

    [Fact]
    public void Build_HearsEveryKindOfMessenger()
    {
        Assert.Equal(3, _serviceProvider.GetServices<IMessengerMatter>().Count());
    }

    [Fact]
    public void Build_StopsTheRentsAndFeesOfWhatIsInQuarrel_ThroughTheSameRoll()
    {
        QuarrelRegistry quarrelRegistry = _serviceProvider.GetRequiredService<QuarrelRegistry>();

        Assert.Same(quarrelRegistry, ContestedHoldingsOf(_serviceProvider.GetRequiredService<EstateIncome>()));
        Assert.Same(quarrelRegistry, ContestedHoldingsOf(_serviceProvider.GetServices<Domain.Accounts.IAccountSource>()
            .OfType<Domain.Offices.OfficeAccounts>().Single()));
    }

    private static object? ContestedHoldingsOf(object service) =>
        service.GetType().GetField("_contestedHoldings", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!
            .GetValue(service);

    [Fact]
    public void Console_GivesItsUsage_WithoutHouses()
    {
        QuarrelConsole quarrelConsole = _serviceProvider.GetRequiredService<QuarrelConsole>();

        Assert.Equal("Usage: affinities.quarrel_start <clanA> <clanB> [settlementId]", quarrelConsole.Start(new List<string>()));
        Assert.StartsWith("Usage: affinities.quarrel_settle <quarrelId>", quarrelConsole.Settle(new List<string>()));
    }
}

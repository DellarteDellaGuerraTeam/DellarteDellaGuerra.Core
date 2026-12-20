using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Behaviours;
using Bannerlord.Affinities.Cheats;
using Bannerlord.Affinities.DI;
using Bannerlord.Affinities.Domain.Accounts;
using Bannerlord.Affinities.Domain.Patronage;
using Bannerlord.Affinities.GameModels;
using Bannerlord.Affinities.Registry;
using Bannerlord.Affinities.UI;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Bannerlord.Affinities.Tests.DITests;

public class AffinitiesServiceContainerTests
{
    private readonly IServiceProvider _serviceProvider = new AffinitiesServiceContainer().Build();

    [Theory]
    [InlineData(typeof(SavedStateCampaignBehavior))]
    [InlineData(typeof(EstateRoundCampaignBehavior))]
    [InlineData(typeof(OfficeRoundCampaignBehavior))]
    [InlineData(typeof(AffinityRoundCampaignBehavior))]
    [InlineData(typeof(LadderCampaignBehavior))]
    [InlineData(typeof(DeedsCampaignBehavior))]
    [InlineData(typeof(GoodLordshipCampaignBehavior))]
    [InlineData(typeof(SuccessionCampaignBehavior))]
    [InlineData(typeof(PromiseRoundCampaignBehavior))]
    [InlineData(typeof(AccountsCampaignBehavior))]
    [InlineData(typeof(LedgerAccessCampaignBehavior))]
    [InlineData(typeof(SettlementAffairsCampaignBehavior))]
    [InlineData(typeof(LordTalkCampaignBehavior))]
    [InlineData(typeof(ShireTalkCampaignBehavior))]
    public void Build_ResolvesEachCampaignBehaviour(Type behaviourType)
    {
        object behaviour = _serviceProvider.GetRequiredService(behaviourType);

        Assert.IsType(behaviourType, behaviour);
        Assert.Same(behaviour, _serviceProvider.GetRequiredService(behaviourType));
    }

    [Fact]
    public void Build_ResolvesTheClanFinanceModel()
    {
        Assert.NotNull(_serviceProvider.GetRequiredService<AffinitiesClanFinanceModel>());
    }

    [Fact]
    public void Build_ResolvesThePartySizeLimitModel()
    {
        Assert.NotNull(_serviceProvider.GetRequiredService<AffinitiesPartySizeLimitModel>());
    }

    [Fact]
    public void Build_ResolvesTheLedgerOpenerWithItsSixPagesInOrder()
    {
        var opener = _serviceProvider.GetRequiredService<LedgerOpener>();

        Assert.Equal(
            new[] { "Standing", "Service", "Estates", "Offices", "Affinity", "Shires" },
            opener.Pages.Select(page => page.Name));
    }

    [Theory]
    [InlineData(typeof(LedgerConsole))]
    [InlineData(typeof(FixtureConsole))]
    [InlineData(typeof(FavourConsole))]
    [InlineData(typeof(SurveyConsole))]
    [InlineData(typeof(LordConsole))]
    [InlineData(typeof(HouseConsole))]
    [InlineData(typeof(FieldConsole))]
    [InlineData(typeof(ServiceConsole))]
    [InlineData(typeof(TalkConsole))]
    public void Build_ResolvesEachConsole(Type consoleType)
    {
        Assert.IsType(consoleType, _serviceProvider.GetRequiredService(consoleType));
    }

    [Fact]
    public void Build_ResolvesTheConcludeFeudUseCase()
    {
        Assert.NotNull(_serviceProvider.GetRequiredService<ConcludeFeudUseCase>());
    }

    [Fact]
    public void Build_YieldsTwentyFiveSavedStatesWithDistinctKeys()
    {
        var states = _serviceProvider.GetServices<ISavedState>().ToList();

        Assert.Equal(25, states.Count);
        Assert.Equal(25, states.Select(state => state.Key).Distinct().Count());
        Assert.Contains(states, state => state is PetitionBarRegistry);
        Assert.Contains(states, state => state is DistraintSummons);
        Assert.Contains(states, state => state is PeerageHerald);
    }

    [Fact]
    public void Build_YieldsFourAccountSources()
    {
        Assert.Equal(4, _serviceProvider.GetServices<IAccountSource>().Count());
    }

    [Fact]
    public void Build_ReturnsTheSameRegistry_ForThePortAndForTheSavedState()
    {
        var port = _serviceProvider.GetRequiredService<Bannerlord.Affinities.Domain.Estates.Port.IManorRepository>();

        Assert.Same(port, _serviceProvider.GetServices<ISavedState>().OfType<ManorRegistry>().Single());
    }
}

using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Service;
using Bannerlord.Affinities.Domain.Standing;
using Bannerlord.Affinities.Registry;
using Xunit;

namespace Bannerlord.Affinities.Tests.RegistryTests;

public class SavedStateKeyTests
{
    [Fact]
    public void Key_IsUniqueAcrossEveryRegistry()
    {
        var saveLine = new SaveLine();
        ISavedState[] states =
        {
            new StandingRegistry(saveLine),
            new DeedLog(saveLine, new StandingRules(), new ServiceRules()),
            new FavourLedger(saveLine),
            new FavourHistory(saveLine),
            new ServiceRoll(saveLine),
            new EnlistmentRegistry(saveLine),
            new IndentureRegistry(saveLine),
            new GoodLordshipLedger(saveLine),
            new SeeTreasury(saveLine),
            new ManorRegistry(saveLine),
            new OfficeRegistry(saveLine),
            new PromiseRegistry(saveLine),
            new DistraintSummons(new StandingRules()),
            new RumourLog(saveLine),
            new HeardRumours(saveLine, new RumourLog(saveLine))
        };

        var keys = states.Select(state => state.Key).ToList();

        Assert.Equal(keys.Count, keys.Distinct().Count());
        Assert.All(keys, key => Assert.False(string.IsNullOrWhiteSpace(key)));
    }
}

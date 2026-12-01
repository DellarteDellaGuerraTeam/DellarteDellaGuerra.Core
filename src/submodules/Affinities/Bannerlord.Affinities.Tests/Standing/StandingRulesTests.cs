using Bannerlord.Affinities.Domain.Standing;
using Xunit;

namespace Bannerlord.Affinities.Tests.StandingTests;

public class StandingRulesTests
{
    [Fact]
    public void Defaults_PriceBoughtArmsWellAboveArmsEarned()
    {
        var rules = new StandingRules();

        Assert.Equal(50000, rules.ArmsGrantCost);
        Assert.Equal(150, rules.RenownForArms);
    }
}

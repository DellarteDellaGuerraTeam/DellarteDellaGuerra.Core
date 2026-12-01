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

    [Fact]
    public void Defaults_LetNinetyDaysOfSoldieringBringArmsToATenthOfTheFullPrice()
    {
        var rules = new StandingRules();

        Assert.Equal(500, rules.ArmsDiscountPerDayServed);
        Assert.Equal(5000, rules.ArmsGrantFloor);
        Assert.Equal(rules.ArmsGrantFloor, rules.ArmsGrantCost - 90 * rules.ArmsDiscountPerDayServed);
    }
}

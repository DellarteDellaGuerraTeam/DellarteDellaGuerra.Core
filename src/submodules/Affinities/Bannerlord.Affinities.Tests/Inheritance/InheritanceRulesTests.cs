using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Inheritance;
using Xunit;

namespace Bannerlord.Affinities.Tests.InheritanceTests;

public sealed class InheritanceRulesTests
{
    [Theory]
    [InlineData(Dignity.Commoner, Dignity.Commoner)]
    [InlineData(Dignity.Gentleman, Dignity.Gentleman)]
    [InlineData(Dignity.Esquire, Dignity.Esquire)]
    [InlineData(Dignity.Knight, Dignity.Esquire)]
    [InlineData(Dignity.Baron, Dignity.Esquire)]
    [InlineData(Dignity.Earl, Dignity.Esquire)]
    [InlineData(Dignity.Duke, Dignity.Esquire)]
    [InlineData(Dignity.King, Dignity.Esquire)]
    public void HeirRankFor_PassesGentleBloodButNotKnighthood_ForEveryDegree(Dignity deceased, Dignity expected)
    {
        var rules = new InheritanceRules();

        Dignity heir = rules.HeirRankFor(deceased);

        Assert.Equal(expected, heir);
    }

    [Fact]
    public void Defaults_AreEighteenYearsOneYearsReliefAndTwentyDaysOfService_ForANewRuleSet()
    {
        var rules = new InheritanceRules();

        Assert.Equal(18f, rules.AgeOfMajority);
        Assert.Equal(1, rules.ReliefYears);
        Assert.Equal(20, rules.LiveryServiceDays);
    }
}

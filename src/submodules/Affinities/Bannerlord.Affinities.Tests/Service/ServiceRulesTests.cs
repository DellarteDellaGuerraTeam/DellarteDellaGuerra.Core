using Xunit;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Service;

namespace Bannerlord.Affinities.Tests.ServiceTests;

public class ServiceRulesTests
{
    [Theory]
    [InlineData(Dignity.Commoner, 15)]
    [InlineData(Dignity.Gentleman, 30)]
    [InlineData(Dignity.Esquire, 50)]
    [InlineData(Dignity.Knight, 90)]
    public void DailyWageFor_ReturnsTheWageOfTheRank_ForEachGentryRung(Dignity rank, int expected)
    {
        var rules = new ServiceRules();

        int wage = rules.DailyWageFor(rank);

        Assert.Equal(expected, wage);
    }

    [Theory]
    [InlineData(Dignity.Baron)]
    [InlineData(Dignity.Earl)]
    [InlineData(Dignity.Duke)]
    [InlineData(Dignity.King)]
    public void DailyWageFor_ReturnsTheKnightsWage_ForEveryPeerageRank(Dignity rank)
    {
        var rules = new ServiceRules();

        int wage = rules.DailyWageFor(rank);

        Assert.Equal(90, wage);
    }

    [Fact]
    public void DailyWageFor_UsesTheConfiguredWages_WhenTheRulesAreOverridden()
    {
        var rules = new ServiceRules(CommonerDailyWage: 1, GentlemanDailyWage: 2, EsquireDailyWage: 3, KnightDailyWage: 4);

        int[] wages =
        {
            rules.DailyWageFor(Dignity.Commoner),
            rules.DailyWageFor(Dignity.Gentleman),
            rules.DailyWageFor(Dignity.Esquire),
            rules.DailyWageFor(Dignity.Knight)
        };

        Assert.Equal(new[] { 1, 2, 3, 4 }, wages);
    }

    [Theory]
    [InlineData(Dignity.Commoner)]
    [InlineData(Dignity.Gentleman)]
    [InlineData(Dignity.Esquire)]
    [InlineData(Dignity.Knight)]
    public void LeadsOwnCompany_IsFalse_ForEveryGentryRung(Dignity rank)
    {
        var rules = new ServiceRules();

        Assert.False(rules.LeadsOwnCompany(rank));
    }

    [Theory]
    [InlineData(Dignity.Baron)]
    [InlineData(Dignity.Earl)]
    [InlineData(Dignity.Duke)]
    [InlineData(Dignity.King)]
    public void LeadsOwnCompany_IsTrue_ForEveryPeerageRank(Dignity rank)
    {
        var rules = new ServiceRules();

        Assert.True(rules.LeadsOwnCompany(rank));
    }

    [Fact]
    public void Defaults_AreTheDocumentedNumbers_WhenNothingIsOverridden()
    {
        var rules = new ServiceRules();

        Assert.Equal(5f, rules.DesertionAfterDays);
        Assert.Equal(21, rules.MinimumTermDays);
        Assert.Equal(7, rules.DaysPerFavourReward);
        Assert.Equal(100, rules.MaximumFavour);
    }

    [Fact]
    public void KeepsRealmOnRelease_IsTrue_ForASoldierReleasedBecauseHeLeadsMenOfHisOwn()
    {
        var rules = new ServiceRules();

        Assert.True(rules.KeepsRealmOnRelease(EnlistmentDay.LeadsOwnCompany));
    }

    [Theory]
    [InlineData(EnlistmentDay.LordDied)]
    [InlineData(EnlistmentDay.AtWarWithLord)]
    [InlineData(EnlistmentDay.LordOfAnotherRealm)]
    [InlineData(EnlistmentDay.Deserted)]
    public void KeepsRealmOnRelease_IsFalse_ForEveryOtherEndOfService(EnlistmentDay day)
    {
        var rules = new ServiceRules();

        Assert.False(rules.KeepsRealmOnRelease(day));
    }

    [Fact]
    public void DaysAway_IsNone_WhileTheSoldierIsWithHisLord_HoweverLongSinceTheDayWasCounted()
    {
        var rules = new ServiceRules();

        Assert.Equal(0, rules.DaysAway(withLord: true, today: 102.5f, lastAttendedDay: 100f));
    }

    [Fact]
    public void DaysAway_IsAtLeastOne_OnceTheSoldierHasLeftHisLord()
    {
        var rules = new ServiceRules();

        Assert.Equal(1, rules.DaysAway(withLord: false, today: 100.4f, lastAttendedDay: 100f));
    }

    [Fact]
    public void DaysAway_CountsTheWholeDaysSinceTheDayWasLastCounted_WhenHeIsAway()
    {
        var rules = new ServiceRules();

        Assert.Equal(3, rules.DaysAway(withLord: false, today: 103.5f, lastAttendedDay: 100f));
    }
}

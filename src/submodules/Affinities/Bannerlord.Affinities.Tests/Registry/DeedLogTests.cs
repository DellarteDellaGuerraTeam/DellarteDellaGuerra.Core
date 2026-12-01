using Bannerlord.Affinities.Domain.Service;
using Bannerlord.Affinities.Domain.Standing;
using Bannerlord.Affinities.Registry;
using Xunit;

namespace Bannerlord.Affinities.Tests.RegistryTests;

public class DeedLogTests
{
    private readonly SaveLine _saveLine = new();

    [Fact]
    public void DeedsOf_ReturnsOnlyThatHeroesDeeds_InTheOrderTheyWereRecorded()
    {
        var log = new DeedLog(_saveLine, new StandingRules(), new ServiceRules());
        log.Record(new Deed("a", "p", DeedKind.BattleWon, 1f));
        log.Record(new Deed("b", "p", DeedKind.BattleLost, 2f));
        log.Record(new Deed("a", "p", DeedKind.Offering, 3f));

        var deeds = log.DeedsOf("a");

        Assert.Equal(new[] { 1f, 3f }, deeds.Select(deed => deed.Day));
    }

    [Fact]
    public void DeedsOf_ReturnsNothing_ForAnUnknownHero()
    {
        var log = new DeedLog(_saveLine, new StandingRules(), new ServiceRules());

        Assert.Empty(log.DeedsOf("nobody"));
    }

    [Fact]
    public void Record_ForgetsADeedOlderThanTheDaysRemembered_WhenANewOneIsRecorded()
    {
        var log = new DeedLog(_saveLine, new StandingRules(), new ServiceRules());
        log.Record(new Deed("old", "p", DeedKind.BattleWon, 10f));

        log.Record(new Deed("new", "p", DeedKind.BattleWon, 40.5f));

        Assert.Empty(log.DeedsOf("old"));
        Assert.Single(log.DeedsOf("new"));
    }

    [Fact]
    public void Record_KeepsADeedExactlyAsOldAsTheDaysRemembered()
    {
        var log = new DeedLog(_saveLine, new StandingRules(), new ServiceRules());
        log.Record(new Deed("old", "p", DeedKind.BattleWon, 10f));

        log.Record(new Deed("new", "p", DeedKind.BattleWon, 40f));

        Assert.Single(log.DeedsOf("old"));
    }

    [Fact]
    public void Record_KeepsEveryDeedOfTheDaysRemembered_HoweverManyOthersFollow()
    {
        var log = new DeedLog(_saveLine, new StandingRules(), new ServiceRules());
        log.Record(new Deed("knight", "p", DeedKind.BattleWon, 0f));

        for (int deed = 0; deed < 200; deed++)
        {
            log.Record(new Deed("busy", "p", DeedKind.SkirmishWon, 1f + deed / 10));
        }

        Assert.Single(log.DeedsOf("knight"));
        Assert.Equal(200, log.DeedsOf("busy").Count);
    }

    [Fact]
    public void DaysRemembered_IsTheDubbingWindow_WhenItIsTheLongerOfTheTwo()
    {
        var log = new DeedLog(
            _saveLine, new StandingRules(DubbingBattleWindowDays: 45f), new ServiceRules(OfferingIntervalDays: 7f));

        Assert.Equal(45f, log.DaysRemembered);
    }

    [Fact]
    public void DaysRemembered_IsTheOfferingInterval_WhenItIsTheLongerOfTheTwo()
    {
        var log = new DeedLog(
            _saveLine, new StandingRules(DubbingBattleWindowDays: 30f), new ServiceRules(OfferingIntervalDays: 60f));

        Assert.Equal(60f, log.DaysRemembered);
    }

    [Fact]
    public void Record_KeepsADeedForTheDaysTheRulesLookBack_WhenTheyLookBackFurther()
    {
        var log = new DeedLog(_saveLine, new StandingRules(DubbingBattleWindowDays: 45f), new ServiceRules());
        log.Record(new Deed("old", "p", DeedKind.BattleWon, 10f));

        log.Record(new Deed("new", "p", DeedKind.BattleWon, 50f));

        Assert.Single(log.DeedsOf("old"));
    }

    [Fact]
    public void Read_ReproducesTheState_AfterWrite()
    {
        var log = new DeedLog(_saveLine, new StandingRules(), new ServiceRules());
        log.Record(new Deed("a", "house", DeedKind.TournamentWon, 4.5f));
        log.Record(new Deed("b", "see", DeedKind.Desertion, 6f));

        var restored = new DeedLog(_saveLine, new StandingRules(), new ServiceRules());
        restored.Read(log.Write());

        Assert.Equal(log.DeedsOf("a"), restored.DeedsOf("a"));
        Assert.Equal(log.DeedsOf("b"), restored.DeedsOf("b"));
    }

    [Fact]
    public void Read_ClearsThePreviousState_WhenTheListIsEmpty()
    {
        var log = new DeedLog(_saveLine, new StandingRules(), new ServiceRules());
        log.Record(new Deed("a", "p", DeedKind.BattleWon, 1f));

        log.Read(new List<string>());

        Assert.Empty(log.DeedsOf("a"));
    }

    [Fact]
    public void Read_SkipsMalformedLinesAndKeepsTheValidOnes()
    {
        var log = new DeedLog(_saveLine, new StandingRules(), new ServiceRules());
        var lines = new List<string>
        {
            "a|p|BattleWon|1",
            "a|p|BattleWon",
            "garbage",
            "a|p|NoSuchDeed|2",
            "a|p|Offering|3"
        };

        log.Read(lines);

        Assert.Equal(new[] { 1f, 3f }, log.DeedsOf("a").Select(deed => deed.Day));
    }

    [Fact]
    public void Read_TakesDayZero_WhenTheDayIsNotANumber()
    {
        var log = new DeedLog(_saveLine, new StandingRules(), new ServiceRules());

        log.Read(new List<string> { "a|p|BattleWon|oops" });

        Assert.Equal(0f, Assert.Single(log.DeedsOf("a")).Day);
    }
}

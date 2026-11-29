using Bannerlord.Affinities.Domain.Service;
using Bannerlord.Affinities.Registry;
using Xunit;

namespace Bannerlord.Affinities.Tests.RegistryTests;

public class DeedLogTests
{
    private readonly SaveLine _saveLine = new();

    [Fact]
    public void DeedsOf_ReturnsOnlyThatHeroesDeeds_InTheOrderTheyWereRecorded()
    {
        var log = new DeedLog(_saveLine);
        log.Record(new Deed("a", "p", DeedKind.BattleWon, 1f));
        log.Record(new Deed("b", "p", DeedKind.BattleLost, 2f));
        log.Record(new Deed("a", "p", DeedKind.Offering, 3f));

        var deeds = log.DeedsOf("a");

        Assert.Equal(new[] { 1f, 3f }, deeds.Select(deed => deed.Day));
    }

    [Fact]
    public void DeedsOf_ReturnsNothing_ForAnUnknownHero()
    {
        var log = new DeedLog(_saveLine);

        Assert.Empty(log.DeedsOf("nobody"));
    }

    [Fact]
    public void Record_KeepsOnlyTheNewestSixtyDeeds()
    {
        var log = new DeedLog(_saveLine);

        for (int day = 0; day < 75; day++)
        {
            log.Record(new Deed("a", "p", DeedKind.WeekOfService, day));
        }

        var deeds = log.DeedsOf("a");

        Assert.Equal(60, deeds.Count);
        Assert.Equal(15f, deeds[0].Day);
        Assert.Equal(74f, deeds[59].Day);
    }

    [Fact]
    public void Record_ForgetsTheOldestDeedOfAnyHero_WhenTheLogIsFull()
    {
        var log = new DeedLog(_saveLine);
        log.Record(new Deed("old", "p", DeedKind.BattleWon, 0f));

        for (int day = 1; day <= 60; day++)
        {
            log.Record(new Deed("new", "p", DeedKind.BattleWon, day));
        }

        Assert.Empty(log.DeedsOf("old"));
        Assert.Equal(60, log.DeedsOf("new").Count);
    }

    [Fact]
    public void Read_ReproducesTheState_AfterWrite()
    {
        var log = new DeedLog(_saveLine);
        log.Record(new Deed("a", "house", DeedKind.TournamentWon, 4.5f));
        log.Record(new Deed("b", "see", DeedKind.Desertion, 6f));

        var restored = new DeedLog(_saveLine);
        restored.Read(log.Write());

        Assert.Equal(log.DeedsOf("a"), restored.DeedsOf("a"));
        Assert.Equal(log.DeedsOf("b"), restored.DeedsOf("b"));
    }

    [Fact]
    public void Read_ClearsThePreviousState_WhenTheListIsEmpty()
    {
        var log = new DeedLog(_saveLine);
        log.Record(new Deed("a", "p", DeedKind.BattleWon, 1f));

        log.Read(new List<string>());

        Assert.Empty(log.DeedsOf("a"));
    }

    [Fact]
    public void Read_SkipsMalformedLinesAndKeepsTheValidOnes()
    {
        var log = new DeedLog(_saveLine);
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
        var log = new DeedLog(_saveLine);

        log.Read(new List<string> { "a|p|BattleWon|oops" });

        Assert.Equal(0f, Assert.Single(log.DeedsOf("a")).Day);
    }
}

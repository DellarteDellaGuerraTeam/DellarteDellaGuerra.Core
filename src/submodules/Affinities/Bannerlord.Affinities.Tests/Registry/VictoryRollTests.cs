using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Registry;
using Xunit;

namespace Bannerlord.Affinities.Tests.RegistryTests;

public class VictoryRollTests
{
    private readonly SaveLine _saveLine = new();

    [Fact]
    public void Find_ReturnsNull_ForAHouseWithNoVictoryWrittenDown()
    {
        var roll = new VictoryRoll(_saveLine);

        Assert.Null(roll.Find("nobody"));
    }

    [Fact]
    public void Save_KeepsOneVictoryAHouse_TheLatestSaved()
    {
        var roll = new VictoryRoll(_saveLine);
        roll.Save(new SharedVictory("retainer", "lord", 10f));

        roll.Save(new SharedVictory("retainer", "new-lord", 25.5f));

        Assert.Equal(new SharedVictory("retainer", "new-lord", 25.5f), roll.Find("retainer"));
        Assert.Single(roll.Write());
    }

    [Fact]
    public void Read_ReproducesTheState_AfterWrite()
    {
        var roll = new VictoryRoll(_saveLine);
        roll.Save(new SharedVictory("a", "lord", 10.25f));
        roll.Save(new SharedVictory("b", "other-lord", 99f));

        var restored = new VictoryRoll(_saveLine);
        restored.Read(roll.Write());

        Assert.Equal(roll.Find("a"), restored.Find("a"));
        Assert.Equal(roll.Find("b"), restored.Find("b"));
    }

    [Fact]
    public void Read_ClearsThePreviousState_WhenTheListIsEmpty()
    {
        var roll = new VictoryRoll(_saveLine);
        roll.Save(new SharedVictory("a", "lord", 10f));

        roll.Read(new List<string>());

        Assert.Null(roll.Find("a"));
    }

    [Fact]
    public void Read_SkipsMalformedLinesAndKeepsTheValidOnes()
    {
        var roll = new VictoryRoll(_saveLine);

        roll.Read(new List<string> { "a|lord|10", "b|lord", "garbage", "c|lord|not-a-day", "d|lord|12.5" });

        Assert.NotNull(roll.Find("a"));
        Assert.Null(roll.Find("b"));
        Assert.Null(roll.Find("c"));
        Assert.Equal(12.5f, roll.Find("d")!.Day);
    }
}

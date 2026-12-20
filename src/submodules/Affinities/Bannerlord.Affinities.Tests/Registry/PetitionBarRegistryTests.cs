using Bannerlord.Affinities.Registry;
using Xunit;

namespace Bannerlord.Affinities.Tests.RegistryTests;

public class PetitionBarRegistryTests
{
    private readonly SaveLine _saveLine = new();

    [Fact]
    public void Read_RestoresEveryBarThatWasWritten()
    {
        var bars = new PetitionBarRegistry(_saveLine);
        bars.Bar("player", "warwickshire:Sheriff", "york", 412.5f);
        bars.Bar("player", "warwick:Steward", "clarence", 300f);

        var loaded = new PetitionBarRegistry(_saveLine);
        loaded.Read(bars.Write());

        Assert.Equal(412.5f, loaded.BarredUntil("player", "warwickshire:Sheriff", "york"));
        Assert.Equal(300f, loaded.BarredUntil("player", "warwick:Steward", "clarence"));
        Assert.Null(loaded.BarredUntil("player", "warwickshire:Sheriff", "clarence"));
    }

    [Fact]
    public void LiftBy_LiftsTheBarsWhoseDayHasCome_AndKeepsTheRest()
    {
        var bars = new PetitionBarRegistry(_saveLine);
        bars.Bar("player", "a", "york", 100f);
        bars.Bar("player", "b", "york", 200f);

        bars.LiftBy(100f);

        Assert.Null(bars.BarredUntil("player", "a", "york"));
        Assert.Equal(200f, bars.BarredUntil("player", "b", "york"));
    }

    [Fact]
    public void Read_OfASaveFromBeforeThereWereBars_LoadsNone_AndSkipsABrokenLine()
    {
        var bars = new PetitionBarRegistry(_saveLine);
        bars.Bar("player", "a", "york", 100f);

        bars.Read(new List<string> { "player|a|york" });

        Assert.Empty(bars.Write());
    }
}

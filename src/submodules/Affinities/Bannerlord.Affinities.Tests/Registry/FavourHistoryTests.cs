using Bannerlord.Affinities.Domain.Service;
using Bannerlord.Affinities.Registry;
using Xunit;

namespace Bannerlord.Affinities.Tests.RegistryTests;

public class FavourHistoryTests
{
    private readonly SaveLine _saveLine = new();

    private static FavourChange Change(string heroId, float day) =>
        new(heroId, "lord", 10, 18, FavourCause.Deed, DeedKind.BattleWon, day);

    [Fact]
    public void ChangesOf_ReturnsOnlyThatHerosChanges_NewestFirst()
    {
        var history = new FavourHistory(_saveLine);
        history.Record(Change("a", 1f));
        history.Record(Change("b", 2f));
        history.Record(Change("a", 3f));

        IReadOnlyList<FavourChange> changes = history.ChangesOf("a");

        Assert.Equal(new[] { 3f, 1f }, changes.Select(change => change.Day));
    }

    [Fact]
    public void Record_KeepsOnlyTheNewestTwentyChangesOfAHero()
    {
        var history = new FavourHistory(_saveLine);

        for (int day = 1; day <= 25; day++)
        {
            history.Record(Change("a", day));
        }

        IReadOnlyList<FavourChange> changes = history.ChangesOf("a");

        Assert.Equal(20, changes.Count);
        Assert.Equal((25f, 6f), (changes[0].Day, changes[19].Day));
    }

    [Fact]
    public void Record_KeepsAnotherHerosChanges_WhenOneHeroPassesTheBound()
    {
        var history = new FavourHistory(_saveLine);
        history.Record(Change("b", 0f));

        for (int day = 1; day <= 25; day++)
        {
            history.Record(Change("a", day));
        }

        Assert.Single(history.ChangesOf("b"));
    }

    [Fact]
    public void Read_ReproducesTheState_AfterWrite()
    {
        var history = new FavourHistory(_saveLine);
        history.Record(new FavourChange("a", "lord", 60, 35, FavourCause.Deed, DeedKind.Desertion, 4.5f));
        history.Record(new FavourChange("a", "york", 50, 35, FavourCause.Office, null, 6f));

        var restored = new FavourHistory(_saveLine);
        restored.Read(history.Write());

        Assert.Equal(history.ChangesOf("a"), restored.ChangesOf("a"));
    }

    [Fact]
    public void Read_StartsEmpty_WhenTheSaveHasNoHistory()
    {
        var history = new FavourHistory(_saveLine);
        history.Record(Change("a", 1f));

        history.Read(new List<string>());

        Assert.Empty(history.ChangesOf("a"));
    }

    [Fact]
    public void Read_SkipsUnreadableLinesAndKeepsTheReadableOnes()
    {
        var history = new FavourHistory(_saveLine);
        var lines = new List<string>
        {
            "a|lord|10|18|Deed|BattleWon|1",
            "a|lord|10|18|Deed|BattleWon",
            "garbage",
            "a|lord|10|18|NoSuchCause||2",
            "a|lord|10|18|Deed||3",
            "a|lord|10|18|Deed|NoSuchDeed|4",
            "a|lord|40|20|Knighthood||5"
        };

        history.Read(lines);

        Assert.Equal(new[] { 5f, 1f }, history.ChangesOf("a").Select(change => change.Day));
    }
}

using Bannerlord.Affinities.Domain.Service;
using Bannerlord.Affinities.Registry;
using Xunit;

namespace Bannerlord.Affinities.Tests.RegistryTests;

public class EnlistmentRegistryTests
{
    private readonly SaveLine _saveLine = new();

    [Fact]
    public void Find_ReturnsNull_ForAHeroWhoIsNotSoldiering()
    {
        var registry = new EnlistmentRegistry(_saveLine);

        Assert.Null(registry.Find("hero"));
    }

    [Fact]
    public void Save_ReplacesTheEnlistmentOfTheSameHero()
    {
        var registry = new EnlistmentRegistry(_saveLine);
        registry.Save(new Enlistment("hero", "lord", "house", 1f, 1f, 0));

        registry.Save(new Enlistment("hero", "lord", "house", 1f, 5f, 4));

        Assert.Equal(4, registry.Find("hero")!.DaysServed);
    }

    [Fact]
    public void Remove_DischargesTheHero()
    {
        var registry = new EnlistmentRegistry(_saveLine);
        registry.Save(new Enlistment("hero", "lord", "house", 1f, 1f, 0));

        registry.Remove("hero");

        Assert.Null(registry.Find("hero"));
    }

    [Fact]
    public void Remove_DoesNothing_ForAnUnknownHero()
    {
        var registry = new EnlistmentRegistry(_saveLine);

        registry.Remove("nobody");

        Assert.Empty(registry.Write());
    }

    [Fact]
    public void Read_ReproducesTheState_AfterWrite()
    {
        var registry = new EnlistmentRegistry(_saveLine);
        registry.Save(new Enlistment("a", "lord1", "house1", 10.5f, 20.25f, 9));
        registry.Save(new Enlistment("b", "lord2", "house2", 0f, 3f, 0));

        var restored = new EnlistmentRegistry(_saveLine);
        restored.Read(registry.Write());

        Assert.Equal(registry.Find("a"), restored.Find("a"));
        Assert.Equal(registry.Find("b"), restored.Find("b"));
    }

    [Fact]
    public void Read_ClearsThePreviousState_WhenTheListIsEmpty()
    {
        var registry = new EnlistmentRegistry(_saveLine);
        registry.Save(new Enlistment("a", "lord", "house", 1f, 1f, 0));

        registry.Read(new List<string>());

        Assert.Null(registry.Find("a"));
        Assert.Empty(registry.Write());
    }

    [Fact]
    public void Read_SkipsMalformedLinesAndKeepsTheValidOnes()
    {
        var registry = new EnlistmentRegistry(_saveLine);
        var lines = new List<string>
        {
            "a|lord|house|1|2|3",
            "b|lord|house|1",
            "garbage",
            "c|lord|house|4|5|6"
        };

        registry.Read(lines);

        Assert.NotNull(registry.Find("a"));
        Assert.Null(registry.Find("b"));
        Assert.Equal(6, registry.Find("c")!.DaysServed);
    }
}

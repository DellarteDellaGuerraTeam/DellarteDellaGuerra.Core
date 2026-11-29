using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Standing;
using Bannerlord.Affinities.Registry;
using Xunit;

namespace Bannerlord.Affinities.Tests.RegistryTests;

public class StandingRegistryTests
{
    private readonly SaveLine _saveLine = new();

    [Fact]
    public void Find_ReturnsNull_ForAnUnknownHero()
    {
        var registry = new StandingRegistry(_saveLine);

        Assert.Null(registry.Find("nobody"));
    }

    [Fact]
    public void Save_ReplacesTheStandingOfTheSameHero()
    {
        var registry = new StandingRegistry(_saveLine);
        registry.Save(new GentryStanding("hero", Dignity.Gentleman, 1f));

        registry.Save(new GentryStanding("hero", Dignity.Knight, 9f));

        Assert.Equal(Dignity.Knight, registry.Find("hero")!.Rank);
        Assert.Single(registry.GetAll());
    }

    [Fact]
    public void Remove_ForgetsTheHero()
    {
        var registry = new StandingRegistry(_saveLine);
        registry.Save(new GentryStanding("hero", Dignity.Gentleman, 1f));

        registry.Remove("hero");

        Assert.Null(registry.Find("hero"));
        Assert.Empty(registry.GetAll());
    }

    [Fact]
    public void Read_ReproducesTheState_AfterWrite()
    {
        var registry = new StandingRegistry(_saveLine);
        registry.Save(new GentryStanding("a", Dignity.Knight, 12.5f, 99.25f));
        registry.Save(new GentryStanding("b", Dignity.Esquire, 3f));

        var restored = new StandingRegistry(_saveLine);
        restored.Read(registry.Write());

        Assert.Equal(registry.GetAll().OrderBy(standing => standing.HeroId), restored.GetAll().OrderBy(standing => standing.HeroId));
        Assert.Null(restored.Find("b")!.DistraintFinedUntilDay);
        Assert.Equal(99.25f, restored.Find("a")!.DistraintFinedUntilDay);
    }

    [Fact]
    public void Read_ClearsThePreviousState_WhenTheListIsEmpty()
    {
        var registry = new StandingRegistry(_saveLine);
        registry.Save(new GentryStanding("a", Dignity.Knight, 1f));

        registry.Read(new List<string>());

        Assert.Empty(registry.GetAll());
    }

    [Fact]
    public void Read_SkipsMalformedLinesAndKeepsTheValidOnes()
    {
        var registry = new StandingRegistry(_saveLine);
        var lines = new List<string>
        {
            "a|Knight|1|",
            "truncated|Knight",
            "",
            "c|NotARank|1|",
            "b|Esquire|2|"
        };

        registry.Read(lines);

        Assert.Equal(new[] { "a", "b" }, registry.GetAll().Select(standing => standing.HeroId).OrderBy(id => id));
    }
}

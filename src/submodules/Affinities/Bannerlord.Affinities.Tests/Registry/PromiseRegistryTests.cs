using Bannerlord.Affinities.Domain.Patronage;
using Bannerlord.Affinities.Registry;
using Xunit;

namespace Bannerlord.Affinities.Tests.RegistryTests;

public class PromiseRegistryTests
{
    private readonly SaveLine _saveLine = new();

    [Fact]
    public void GetAll_ReturnsNothing_ForANewRegistry()
    {
        var registry = new PromiseRegistry(_saveLine);

        Assert.Empty(registry.GetAll());
    }

    [Fact]
    public void Save_ReplacesThePromiseWithTheSameId()
    {
        var registry = new PromiseRegistry(_saveLine);
        var promise = new Promise("w:hero", "patron", "hero", "clan", "barony", "w", 5f);
        registry.Save(promise);

        registry.Save(promise with { Status = PromiseStatus.Kept });

        Assert.Equal(PromiseStatus.Kept, Assert.Single(registry.GetAll()).Status);
    }

    [Fact]
    public void Read_ReproducesTheState_AfterWrite_IncludingEveryStatus()
    {
        var registry = new PromiseRegistry(_saveLine);
        registry.Save(new Promise("p1", "patron", "h1", "c1", "t1", "w1", 5.5f));
        registry.Save(new Promise("p2", "patron", "h2", "c2", "t2", "w1", 6f, PromiseStatus.Kept));
        registry.Save(new Promise("p3", "patron", "h3", "c3", "t3", "w2", 7f, PromiseStatus.Broken));
        registry.Save(new Promise("p4", "patron", "h4", "c4", "t4", "w2", 8f, PromiseStatus.Void));

        var restored = new PromiseRegistry(_saveLine);
        restored.Read(registry.Write());

        Assert.Equal(
            registry.GetAll().OrderBy(promise => promise.Id),
            restored.GetAll().OrderBy(promise => promise.Id));
    }

    [Fact]
    public void Read_ClearsThePreviousState_WhenTheListIsEmpty()
    {
        var registry = new PromiseRegistry(_saveLine);
        registry.Save(new Promise("p1", "patron", "h1", "c1", "t1", "w1", 5f));

        registry.Read(new List<string>());

        Assert.Empty(registry.GetAll());
    }

    [Fact]
    public void Read_SkipsMalformedLinesAndKeepsTheValidOnes()
    {
        var registry = new PromiseRegistry(_saveLine);
        var lines = new List<string>
        {
            "p1|patron|h|c|t|w|1|Open",
            "p2|patron|h|c|t|w|1",
            "garbage",
            "p3|patron|h|c|t|w|1|Maybe",
            "p4|patron|h|c|t|w|2|Kept"
        };

        registry.Read(lines);

        Assert.Equal(new[] { "p1", "p4" }, registry.GetAll().Select(promise => promise.Id).OrderBy(id => id));
    }
}

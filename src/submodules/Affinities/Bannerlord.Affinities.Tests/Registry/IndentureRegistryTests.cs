using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Registry;
using Xunit;

namespace Bannerlord.Affinities.Tests.RegistryTests;

public class IndentureRegistryTests
{
    private readonly SaveLine _saveLine = new();

    [Fact]
    public void FindByRetainer_ReturnsNull_ForAHouseWithNoLord()
    {
        var registry = new IndentureRegistry(_saveLine);

        Assert.Null(registry.FindByRetainer("retainer"));
    }

    [Fact]
    public void Save_ReplacesTheIndentureOfTheSameRetainer_BecauseAHouseServesOneLord()
    {
        var registry = new IndentureRegistry(_saveLine);
        registry.Save(new Indenture("retainer", "lord1", 1000, 1f));

        registry.Save(new Indenture("retainer", "lord2", 2000, 9f));

        Assert.Equal("lord2", registry.FindByRetainer("retainer")!.LordClanId);
        Assert.Single(registry.GetAll());
    }

    [Fact]
    public void GetByLord_ReturnsOnlyTheRetainersOfThatLord()
    {
        var registry = new IndentureRegistry(_saveLine);
        registry.Save(new Indenture("r1", "lord1", 1000, 1f));
        registry.Save(new Indenture("r2", "lord1", 1000, 1f));
        registry.Save(new Indenture("r3", "lord2", 1000, 1f));

        var retainers = registry.GetByLord("lord1").Select(indenture => indenture.RetainerClanId);

        Assert.Equal(new[] { "r1", "r2" }, retainers.OrderBy(id => id));
        Assert.Empty(registry.GetByLord("nobody"));
    }

    [Fact]
    public void Remove_EndsTheIndenture()
    {
        var registry = new IndentureRegistry(_saveLine);
        registry.Save(new Indenture("r1", "lord1", 1000, 1f));
        registry.Save(new Indenture("r2", "lord1", 1000, 1f));

        registry.Remove("r1");

        Assert.Null(registry.FindByRetainer("r1"));
        Assert.Equal("r2", Assert.Single(registry.GetByLord("lord1")).RetainerClanId);
    }

    [Fact]
    public void Read_ReproducesTheState_AfterWrite()
    {
        var registry = new IndentureRegistry(_saveLine);
        registry.Save(new Indenture("r1", "lord1", 3500, 12.5f));
        registry.Save(new Indenture("r2", "lord2", 1000, 0f));

        var restored = new IndentureRegistry(_saveLine);
        restored.Read(registry.Write());

        Assert.Equal(registry.FindByRetainer("r1"), restored.FindByRetainer("r1"));
        Assert.Equal(registry.FindByRetainer("r2"), restored.FindByRetainer("r2"));
        Assert.Equal(2, restored.GetAll().Count);
    }

    [Fact]
    public void Read_ClearsThePreviousState_WhenTheListIsEmpty()
    {
        var registry = new IndentureRegistry(_saveLine);
        registry.Save(new Indenture("r1", "lord1", 1000, 1f));

        registry.Read(new List<string>());

        Assert.Empty(registry.GetAll());
    }

    [Fact]
    public void Read_SkipsMalformedLinesAndKeepsTheValidOnes()
    {
        var registry = new IndentureRegistry(_saveLine);

        registry.Read(new List<string> { "r1|lord|1000|1", "r2|lord|1000", "garbage", "r3|lord|2000|3" });

        Assert.Equal(new[] { "r1", "r3" }, registry.GetAll().Select(indenture => indenture.RetainerClanId).OrderBy(id => id));
    }
}

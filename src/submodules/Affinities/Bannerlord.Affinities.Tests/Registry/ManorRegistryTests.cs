using Bannerlord.Affinities.Domain.Estates;
using Bannerlord.Affinities.Registry;
using Xunit;

namespace Bannerlord.Affinities.Tests.RegistryTests;

public class ManorRegistryTests
{
    private readonly SaveLine _saveLine = new();

    [Fact]
    public void Find_ReturnsNull_ForAnUnknownManor()
    {
        var registry = new ManorRegistry(_saveLine);

        Assert.Null(registry.Find("nowhere"));
    }

    [Fact]
    public void InVillage_ReturnsTheManorsOfThatVillage_InTheOrderTheyWereFirstSaved()
    {
        var registry = new ManorRegistry(_saveLine);
        registry.Save(new Manor("m1", "Hall", "v1", "a", 100, true));
        registry.Save(new Manor("m2", "Grange", "v2", "b", 60, false));
        registry.Save(new Manor("m3", "Farm", "v1", "c", 60, false));

        var manors = registry.InVillage("v1");

        Assert.Equal(new[] { "m1", "m3" }, manors.Select(manor => manor.Id));
        Assert.Empty(registry.InVillage("elsewhere"));
    }

    [Fact]
    public void Save_ReplacesAManorWithoutIndexingItTwice()
    {
        var registry = new ManorRegistry(_saveLine);
        registry.Save(new Manor("m1", "Hall", "v1", "a", 100, true));

        registry.Save(new Manor("m1", "Hall", "v1", "b", 100, true));

        Assert.Equal("b", Assert.Single(registry.InVillage("v1")).HolderClanId);
        Assert.Single(registry.GetAll());
    }

    [Fact]
    public void HeldBy_ReturnsTheManorsOfThatHolder_AcrossVillages()
    {
        var registry = new ManorRegistry(_saveLine);
        registry.Save(new Manor("m1", "Hall", "v1", "a", 100, true));
        registry.Save(new Manor("m2", "Grange", "v2", "a", 60, false));
        registry.Save(new Manor("m3", "Farm", "v2", "b", 60, false));
        registry.Save(new Manor("m4", "Glebe", "v2", null, 0, false, true));

        Assert.Equal(new[] { "m1", "m2" }, registry.HeldBy("a").Select(manor => manor.Id).OrderBy(id => id));
        Assert.Empty(registry.HeldBy("nobody"));
    }

    [Fact]
    public void Read_ReproducesTheState_AfterWrite_IncludingEveryOptionalField()
    {
        var registry = new ManorRegistry(_saveLine);
        registry.Save(new Manor("m1", "Hall", "v1", "a", 5980, true));
        registry.Save(new Manor(
            "m2", "Grange", "v1", null, 3588, false, true, ManorStatus.InWardship, "guardian", 40.5f, 77.25f, 12));

        var restored = new ManorRegistry(_saveLine);
        restored.Read(registry.Write());

        Assert.Equal(registry.Find("m1"), restored.Find("m1"));
        Assert.Equal(registry.Find("m2"), restored.Find("m2"));
        Assert.Null(restored.Find("m2")!.HolderClanId);
        Assert.Null(restored.Find("m1")!.GuardianClanId);
        Assert.Null(restored.Find("m1")!.HostileSinceDay);
        Assert.Null(restored.Find("m1")!.LastLevyDay);
    }

    [Fact]
    public void Read_RebuildsTheVillageIndex()
    {
        var registry = new ManorRegistry(_saveLine);
        registry.Save(new Manor("m1", "Hall", "v1", "a", 100, true));
        registry.Save(new Manor("m2", "Grange", "v1", "a", 60, false));

        var restored = new ManorRegistry(_saveLine);
        restored.Read(registry.Write());

        Assert.Equal(2, restored.InVillage("v1").Count);
        Assert.Equal(2, restored.HeldBy("a").Count);
    }

    [Fact]
    public void Read_ClearsThePreviousStateAndIndex_WhenTheListIsEmpty()
    {
        var registry = new ManorRegistry(_saveLine);
        registry.Save(new Manor("m1", "Hall", "v1", "a", 100, true));

        registry.Read(new List<string>());

        Assert.Empty(registry.GetAll());
        Assert.Empty(registry.InVillage("v1"));
    }

    [Fact]
    public void Read_SkipsMalformedLinesAndKeepsTheValidOnes()
    {
        var registry = new ManorRegistry(_saveLine);
        var lines = new List<string>
        {
            "m1|Hall|v1|a|100|1|0|Held||||0",
            "m2|Hall|v1|a|100|1|0|Held",
            "garbage",
            "m3|Hall|v1|a|100|1|0|NotAStatus||||0",
            "m4|Hall|v1|a|100|1|0|InLivery|g|3|4|5"
        };

        registry.Read(lines);

        Assert.Equal(new[] { "m1", "m4" }, registry.GetAll().Select(manor => manor.Id).OrderBy(id => id));
        Assert.Equal(ManorStatus.InLivery, registry.Find("m4")!.Status);
    }
}

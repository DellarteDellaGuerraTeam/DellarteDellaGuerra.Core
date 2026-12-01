using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Registry;
using Xunit;

namespace Bannerlord.Affinities.Tests.RegistryTests;

public class OfficeRegistryTests
{
    private readonly SaveLine _saveLine = new();

    [Fact]
    public void Find_ReturnsNull_ForAnUnknownOffice()
    {
        var registry = new OfficeRegistry(_saveLine);

        Assert.Null(registry.Find("nowhere"));
    }

    [Fact]
    public void InShire_ReturnsTheOfficesOfThatShire_InTheOrderTheyWereFirstSaved()
    {
        var registry = new OfficeRegistry(_saveLine);
        registry.Save(new Office("o1", OfficeKind.Sheriff, "s1", "york"));
        registry.Save(new Office("o2", OfficeKind.Bailiff, "v1", "kent"));
        registry.Save(new Office("o3", OfficeKind.JusticeOfThePeace, "s1", "york"));

        var offices = registry.InShire("york");

        Assert.Equal(new[] { "o1", "o3" }, offices.Select(office => office.Id));
        Assert.Empty(registry.InShire("elsewhere"));
    }

    [Fact]
    public void Save_ReplacesAnOfficeWithoutIndexingItTwice()
    {
        var registry = new OfficeRegistry(_saveLine);
        registry.Save(new Office("o1", OfficeKind.Sheriff, "s1", "york"));

        registry.Save(new Office("o1", OfficeKind.Sheriff, "s1", "york", "holder"));

        Assert.Equal("holder", Assert.Single(registry.InShire("york")).HolderClanId);
        Assert.Single(registry.GetAll());
    }

    [Fact]
    public void Save_ListsAnOfficeUnderItsNewShireOnly_WhenItMovesToAnotherShire()
    {
        var registry = new OfficeRegistry(_saveLine);
        registry.Save(new Office("o1", OfficeKind.Steward, "t1", "suffolk", "holder"));

        registry.Save(new Office("o1", OfficeKind.Steward, "t1", "liberty", "holder"));

        Assert.Empty(registry.InShire("suffolk"));
        Assert.Equal("holder", Assert.Single(registry.InShire("liberty")).HolderClanId);
        Assert.Single(registry.GetAll());
    }

    [Fact]
    public void HeldBy_ReturnsTheOfficesOfThatHolder_AcrossShires()
    {
        var registry = new OfficeRegistry(_saveLine);
        registry.Save(new Office("o1", OfficeKind.Sheriff, "s1", "york", "a"));
        registry.Save(new Office("o2", OfficeKind.Bailiff, "v1", "kent", "a"));
        registry.Save(new Office("o3", OfficeKind.Steward, "t1", "kent", "b"));
        registry.Save(new Office("o4", OfficeKind.Constable, "c1", "kent"));

        Assert.Equal(new[] { "o1", "o2" }, registry.HeldBy("a").Select(office => office.Id).OrderBy(id => id));
        Assert.Empty(registry.HeldBy("nobody"));
    }

    [Fact]
    public void Read_ReproducesTheState_AfterWrite_IncludingVacantOffices()
    {
        var registry = new OfficeRegistry(_saveLine);
        registry.Save(new Office("o1", OfficeKind.Sheriff, "york", "york", "a", "patron", 10.5f, 375.25f));
        registry.Save(new Office("o2", OfficeKind.WardenOfTheMarches, "march", "march"));

        var restored = new OfficeRegistry(_saveLine);
        restored.Read(registry.Write());

        Assert.Equal(registry.Find("o1"), restored.Find("o1"));
        Assert.Equal(registry.Find("o2"), restored.Find("o2"));
        Assert.Null(restored.Find("o2")!.HolderClanId);
        Assert.Null(restored.Find("o2")!.GrantedByPatronId);
        Assert.Null(restored.Find("o2")!.HeldSinceDay);
        Assert.Null(restored.Find("o2")!.TermEndsDay);
    }

    [Fact]
    public void Read_RebuildsTheShireIndex()
    {
        var registry = new OfficeRegistry(_saveLine);
        registry.Save(new Office("o1", OfficeKind.Sheriff, "s1", "york", "a"));
        registry.Save(new Office("o2", OfficeKind.JusticeOfThePeace, "s1", "york", "a"));

        var restored = new OfficeRegistry(_saveLine);
        restored.Read(registry.Write());

        Assert.Equal(2, restored.InShire("york").Count);
        Assert.Equal(2, restored.HeldBy("a").Count);
    }

    [Fact]
    public void Read_ClearsThePreviousStateAndIndex_WhenTheListIsEmpty()
    {
        var registry = new OfficeRegistry(_saveLine);
        registry.Save(new Office("o1", OfficeKind.Sheriff, "s1", "york"));

        registry.Read(new List<string>());

        Assert.Empty(registry.GetAll());
        Assert.Empty(registry.InShire("york"));
    }

    [Fact]
    public void Read_SkipsMalformedLinesAndKeepsTheValidOnes()
    {
        var registry = new OfficeRegistry(_saveLine);
        var lines = new List<string>
        {
            "o1|Sheriff|s1|york||||",
            "o2|Sheriff|s1",
            "garbage",
            "o3|NoSuchOffice|s1|york||||",
            "o4|Bailiff|v1|kent|a|p|1|2"
        };

        registry.Read(lines);

        Assert.Equal(new[] { "o1", "o4" }, registry.GetAll().Select(office => office.Id).OrderBy(id => id));
    }
}

using Bannerlord.Affinities.Adapters;
using Xunit;

namespace Bannerlord.Affinities.Tests.AdaptersTests;

public class IdIndexTests
{
    private sealed record Thing(string Id, string Name);

    private readonly object _owner = new();
    private readonly List<Thing> _things = new();
    private readonly IdIndex<Thing> _idIndex;
    private int _drawnUp;

    public IdIndexTests()
    {
        _idIndex = new IdIndex<Thing>(Source, thing => thing.Id);
    }

    private IEnumerable<Thing> Source()
    {
        _drawnUp++;

        return _things;
    }

    private IdIndexStamp Stamp(double moment = 1d) => new(_owner, moment, _things.Count, 0);

    [Fact]
    public void Find_ReturnsTheThingWithThatId()
    {
        _things.Add(new Thing("a", "first"));
        _things.Add(new Thing("b", "second"));

        Assert.Equal("second", _idIndex.Find("b", Stamp())!.Name);
    }

    [Fact]
    public void Find_ReturnsNull_ForAnUnknownId()
    {
        _things.Add(new Thing("a", "first"));

        Assert.Null(_idIndex.Find("nobody", Stamp()));
    }

    [Fact]
    public void Find_ReturnsTheFirstThing_WhenTwoShareAnId()
    {
        _things.Add(new Thing("a", "first"));
        _things.Add(new Thing("a", "second"));

        Assert.Equal("first", _idIndex.Find("a", Stamp())!.Name);
    }

    [Fact]
    public void Find_SkipsThingsWithoutAnId()
    {
        var index = new IdIndex<Thing>(Source, thing => thing.Id == "" ? null : thing.Id);
        _things.Add(new Thing("", "nameless"));
        _things.Add(new Thing("a", "first"));

        Assert.Equal("first", index.Find("a", Stamp())!.Name);
    }

    [Fact]
    public void Find_WalksTheListsOnce_ForManyLookupsUnderTheSameStamp()
    {
        for (int i = 0; i < 100; i++)
        {
            _things.Add(new Thing("t" + i, "thing " + i));
        }

        for (int i = 0; i < 100; i++)
        {
            Assert.NotNull(_idIndex.Find("t" + i, Stamp()));
        }

        Assert.Equal(1, _drawnUp);
    }

    [Fact]
    public void Find_SeesANewThing_WhenTheListGrows()
    {
        _things.Add(new Thing("a", "first"));
        _idIndex.Find("a", Stamp());

        _things.Add(new Thing("b", "born"));

        Assert.Equal("born", _idIndex.Find("b", Stamp())!.Name);
    }

    [Fact]
    public void Find_DrawsUpAfresh_WhenTheMomentChanges()
    {
        _things.Add(new Thing("a", "first"));
        _idIndex.Find("a", Stamp(1d));

        _things[0] = new Thing("a", "replaced");

        Assert.Equal("replaced", _idIndex.Find("a", Stamp(2d))!.Name);
        Assert.Equal(2, _drawnUp);
    }

    [Fact]
    public void Find_DrawsUpAfresh_WhenTheListsBelongToAnotherOwner()
    {
        _things.Add(new Thing("a", "first"));
        _idIndex.Find("a", Stamp());

        _things[0] = new Thing("a", "of another campaign");

        Assert.Equal("of another campaign", _idIndex.Find("a", new IdIndexStamp(new object(), 1d, 1, 0))!.Name);
    }

    [Fact]
    public void Find_DrawsUpAfresh_WhenTheOtherListChangesLength()
    {
        _things.Add(new Thing("a", "first"));
        _idIndex.Find("a", new IdIndexStamp(_owner, 1d, 1, 0));

        _idIndex.Find("a", new IdIndexStamp(_owner, 1d, 1, 1));

        Assert.Equal(2, _drawnUp);
    }
}

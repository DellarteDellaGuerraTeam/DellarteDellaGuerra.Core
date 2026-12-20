using Bannerlord.Affinities.Domain.Quarrels;
using Bannerlord.Affinities.Domain.Quarrels.Port;
using Bannerlord.Affinities.Registry;
using Xunit;

namespace Bannerlord.Affinities.Tests.QuarrelsTests;

public class QuarrelRegistryTests
{
    [Fact]
    public void WriteThenRead_KeepsTheQuarrelsAndWhenThePlayerWasLastDrawnIn()
    {
        var registry = new QuarrelRegistry(new SaveLine());
        var quarrel = new Quarrel(
            registry.NextId(), "player", "clinton", "croft", "stoneleigh", "warwickshire", 10f, 17.5f, 31f, false,
            QuarrelPart.HisHolding, "croft", true);
        registry.Save(quarrel);
        registry.Save(new Quarrel(registry.NextId(), "beaumont", "clinton", "mill", "stoneleigh", "warwickshire", 3f, 10f, 24f, true));
        registry.NoteTouchingThePlayer(10f);

        var loaded = new QuarrelRegistry(new SaveLine());
        loaded.Read(registry.Write());

        Assert.Equal(quarrel, loaded.Find(1));
        Assert.Null(loaded.Find(2)!.HoldingId);
        Assert.Equal(QuarrelPart.None, loaded.Find(2)!.Part);
        Assert.Equal(10f, loaded.LastTouchingThePlayer());
        Assert.True(loaded.IsContested("croft"));
        Assert.Equal(3, loaded.NextId());
    }

    [Fact]
    public void WriteThenRead_KeepsTheSeasonsOtherHousesKeepThePlayersHoldings()
    {
        var registry = new QuarrelRegistry(new SaveLine());
        registry.Forfeit(new ForfeitSeason("croft", "clinton", 40.5f));

        var loaded = new QuarrelRegistry(new SaveLine());
        loaded.Read(registry.Write());

        Assert.Equal(new ForfeitSeason("croft", "clinton", 40.5f), loaded.SeasonOf("croft"));
        Assert.False(loaded.IsContested("croft"));
    }

    [Fact]
    public void WriteThenRead_KeepsTheThingOfEachShiresLastQuarrel_AndAnOlderSaveHasNone()
    {
        var registry = new QuarrelRegistry(new SaveLine());
        registry.NoteThing("warwickshire", "fishery");

        var loaded = new QuarrelRegistry(new SaveLine());
        loaded.Read(registry.Write());

        Assert.Equal("fishery", loaded.LastThingIn("warwickshire"));
        Assert.Null(loaded.LastThingIn("kent"));

        loaded.Read(new List<string>());
        Assert.Null(loaded.LastThingIn("warwickshire"));
    }

    [Fact]
    public void Read_HoldsNoSeason_ForASaveMadeBeforeSeasons()
    {
        var registry = new QuarrelRegistry(new SaveLine());
        registry.Forfeit(new ForfeitSeason("croft", "clinton", 40f));

        registry.Read(new List<string> { "Q|1|beaumont|clinton|mill|stoneleigh|warwickshire|3|10|24|1|None||0", "N|2" });

        Assert.Empty(registry.Seasons());
        Assert.Single(registry.All());
    }

    [Fact]
    public void Read_HoldsNoQuarrel_ForASaveMadeBeforeQuarrels()
    {
        var registry = new QuarrelRegistry(new SaveLine());
        registry.Save(new Quarrel(1, "beaumont", "clinton", "mill", "stoneleigh", "warwickshire", 3f, 10f, 24f, true));
        registry.NoteTouchingThePlayer(3f);

        registry.Read(new List<string>());

        Assert.Empty(registry.All());
        Assert.Null(registry.LastTouchingThePlayer());
        Assert.Equal(1, registry.NextId());
    }

    [Fact]
    public void WriteThenRead_KeepsTheMessengersWaiting_AndTheSuitorsRefused()
    {
        var registry = new MessengerRegistry(new SaveLine());
        var messenger = new Messenger(registry.NextId(), MessengerKind.HisManAtLaw, "4", 10f, 11f, 31f);
        registry.Save(messenger);
        registry.NoteSuitor(7f);
        registry.NoteRefused("grey", 8f);
        registry.NoteToldToWait("talbot", 9f);

        var loaded = new MessengerRegistry(new SaveLine());
        loaded.Read(registry.Write());

        Assert.Equal(messenger, Assert.Single(loaded.All()));
        Assert.Equal(7f, loaded.LastSuitor());
        Assert.Equal(8f, loaded.Refused("grey"));
        Assert.Equal(9f, loaded.ToldToWait("talbot"));
        Assert.Equal(2, loaded.NextId());
    }

    [Fact]
    public void Read_HasNoMessengerWaiting_ForASaveMadeBeforeMessengers()
    {
        var registry = new MessengerRegistry(new SaveLine());
        registry.Save(new Messenger(1, MessengerKind.LiveryOffered, "warwick", 1f, 1f, 8f));

        registry.Read(new List<string>());

        Assert.Empty(registry.All());
        Assert.Null(registry.LastSuitor());
    }
}

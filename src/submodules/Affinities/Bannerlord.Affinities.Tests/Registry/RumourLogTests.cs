using Bannerlord.Affinities.Domain.Talk;
using Bannerlord.Affinities.Registry;
using Xunit;

namespace Bannerlord.Affinities.Tests.RegistryTests;

public class RumourLogTests
{
    private readonly SaveLine _saveLine = new();

    [Fact]
    public void Read_RestoresWhatWasWritten_InTheSameOrder()
    {
        var log = new RumourLog(_saveLine);
        log.Add(new Rumour(1, 3.5f, RumourKind.OfficeGiven, "beaumont", "clarence", "kenilworth", "kenilworth:Bailiff", "warwick", "england"));
        log.Add(new Rumour(2, 4f, RumourKind.NameSunk, "willoughby"));

        var loaded = new RumourLog(_saveLine);
        loaded.Read(log.Write());

        Assert.Equal(log.All(), loaded.All());
    }

    [Fact]
    public void Read_LeavesOutALineOfAKindThisBuildDoesNotKnow()
    {
        var log = new RumourLog(_saveLine);

        log.Read(new List<string> { "1|3|QuarrelOverAMill|beaumont||||warwick|england", "2|3|LiveryTaken|grey|percy||||england" });

        Assert.Equal(new[] { 2 }, log.All().Select(rumour => rumour.Serial));
    }

    [Fact]
    public void Read_OfASaveWithNoTalk_LeavesTheLogEmpty()
    {
        var log = new RumourLog(_saveLine);
        log.Add(new Rumour(1, 3f, RumourKind.NameSunk, "willoughby"));

        log.Read(new List<string>());

        Assert.Empty(log.All());
    }

    [Fact]
    public void HeardRumours_SavesOnlyTheRumoursStillTalkedOf()
    {
        var log = new RumourLog(_saveLine);
        log.Add(new Rumour(5, 3f, RumourKind.NameSunk, "willoughby"));
        var heard = new HeardRumours(_saveLine, log);
        heard.Hear(2);
        heard.Hear(5);

        var loaded = new HeardRumours(_saveLine, log);
        loaded.Read(heard.Write());

        Assert.True(loaded.HasHeard(5));
        Assert.False(loaded.HasHeard(2));
    }
}

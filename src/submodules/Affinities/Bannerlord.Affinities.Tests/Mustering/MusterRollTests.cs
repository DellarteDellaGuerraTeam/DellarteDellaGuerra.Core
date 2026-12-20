using Bannerlord.Affinities.Domain.Mustering;
using Bannerlord.Affinities.Registry;
using Xunit;

namespace Bannerlord.Affinities.Tests.MusteringTests;

public class MusterRollTests
{
    [Fact]
    public void WriteThenRead_KeepsTheMustersAndWhatIsRememberedOfThePast()
    {
        var roll = new MusterRoll(new SaveLine());
        roll.Save(new MusterCall(
            "warwick", MusterCause.PrivateWar, "war-1", "willoughby", 10f, 24f, new[] { "beaumont", "player" },
            new[] { "beaumont" }, SummonsState.Awaited, 15f) { RodeClanIds = new[] { "beaumont", "player" }, SummonsWeighedDay = 12.5f });
        roll.Save(new MusterCall(
            "player", MusterCause.PlayerCall, null, null, 11f, 25f, new[] { "grey" }, new string[0],
            SummonsState.NotSummoned, 11f));
        roll.NoteGeneralCall("player", 11f);
        roll.NoteEnded("percy", 3.5f);
        roll.NoteShirk(new MusterShirk("percy", 2f));

        var loaded = new MusterRoll(new SaveLine());
        loaded.Read(roll.Write());

        MusterCall warwick = loaded.Find("warwick")!;
        Assert.Equal(MusterCause.PrivateWar, warwick.Cause);
        Assert.Equal("war-1", warwick.WarId);
        Assert.Equal("willoughby", warwick.EnemyClanId);
        Assert.Equal(new[] { "beaumont", "player" }, warwick.CalledClanIds);
        Assert.Equal(new[] { "beaumont" }, warwick.BattleClanIds);
        Assert.Equal(SummonsState.Awaited, warwick.PlayerSummons);
        Assert.Equal(15f, warwick.AnswerByDay);
        Assert.Equal(new[] { "beaumont", "player" }, warwick.RodeClanIds);
        Assert.Equal(12.5f, warwick.SummonsWeighedDay);
        Assert.Null(loaded.Find("player")!.WarId);
        Assert.Empty(loaded.Find("player")!.BattleClanIds);
        Assert.Equal(11f, loaded.LastGeneralCall("player"));
        Assert.Equal(3.5f, loaded.LastEnded("percy"));
        Assert.Equal(new MusterShirk("percy", 2f), loaded.Shirk());
    }

    [Fact]
    public void Read_ForgetsEverything_ForASaveMadeBeforeMusters()
    {
        var roll = new MusterRoll(new SaveLine());
        roll.NoteShirk(new MusterShirk("percy", 2f));

        roll.Read(new List<string>());

        Assert.True(roll.IsEmpty);
        Assert.Null(roll.Shirk());
        Assert.Null(roll.LastEnded("percy"));
    }

    [Fact]
    public void Read_TakesAMusterLineWrittenBeforeRidersWereKept_AsNobodyRiddenYet()
    {
        var roll = new MusterRoll(new SaveLine());

        roll.Read(new List<string> { "C|warwick|PrivateWar|war-1|willoughby|10|24|Awaited|15|beaumont|" });

        Assert.Empty(roll.Find("warwick")!.RodeClanIds);
        Assert.Equal(0f, roll.Find("warwick")!.SummonsWeighedDay);
    }

    [Fact]
    public void Read_SkipsALineItCannotRead()
    {
        var roll = new MusterRoll(new SaveLine());

        roll.Read(new List<string> { "C|warwick|NoSuchCause", "X|odd", "G|player|notanumber" });

        Assert.True(roll.IsEmpty);
        Assert.Null(roll.LastGeneralCall("player"));
    }
}

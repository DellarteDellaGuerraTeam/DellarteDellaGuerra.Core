using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Quarrels;
using Xunit;

namespace Bannerlord.Affinities.Tests.QuarrelsTests;

public class MessengerPostTests
{
    private readonly QuarrelParts _parts = new();

    [Fact]
    public void Send_SendsOneMessengerAboutAMatter_NotTwo()
    {
        Messenger first = _parts.Post.Send(MessengerKind.LiveryOffered, "warwick", 1f, 8f);
        Messenger second = _parts.Post.Send(MessengerKind.LiveryOffered, "warwick", 2f, 9f);

        Assert.Same(first, second);
        Assert.Single(_parts.Queue.All());
    }

    [Fact]
    public void Next_ShowsTheOldestFirst_OneAtATime()
    {
        _parts.Post.Send(MessengerKind.LiveryOffered, "warwick", 2f, 9f);
        Messenger oldest = _parts.Post.Send(MessengerKind.SuitorSeeksFee, "beauchamp", 1f, 8f);

        Assert.Equal(oldest.Id, _parts.Post.Next(3f)!.Id);
    }

    [Fact]
    public void Hold_PutsAMessengerOffForADay_AndHeComesBack()
    {
        Messenger messenger = _parts.Post.Send(MessengerKind.LiveryOffered, "warwick", 1f, 8f);

        _parts.Post.Hold(messenger.Id, 3f);

        Assert.Null(_parts.Post.Next(3.5f));
        Assert.Equal(messenger.Id, _parts.Post.Next(4f)!.Id);
    }

    [Fact]
    public void LetLapse_SendsAwayTheMessengersWhoseMatterLapsed()
    {
        _parts.Post.Send(MessengerKind.LiveryOffered, "warwick", 1f, 8f);

        Assert.Null(_parts.Post.Next(8f));
        _parts.Post.LetLapse(8f);

        Assert.Empty(_parts.Queue.All());
    }

    [Fact]
    public void QuarrelEnding_SendsAwayTheMessengersAboutTheQuarrel()
    {
        _parts.Retain("beaumont", QuarrelParts.Player);
        Quarrel quarrel = _parts.BeaumontAndClinton();
        Assert.Single(_parts.Queue.All());

        _parts.Ending.Dropped(quarrel, 12f);

        Assert.Empty(_parts.Queue.All());
    }

    [Fact]
    public void SuitorMessenger_SendsTheGreatestSuitor_AtMostOneAWeek()
    {
        MakeTheSuitorsOfThePlayer();

        Messenger messenger = _parts.SuitorMessenger.Send(QuarrelParts.Player, 7f)!;

        Assert.Equal(MessengerKind.SuitorSeeksFee, messenger.Kind);
        Assert.Equal("beauchamp", messenger.SubjectId);
        Assert.Equal(14f, messenger.LapseDay);
        Assert.Null(_parts.SuitorMessenger.Send(QuarrelParts.Player, 13.9f));
        Assert.NotNull(_parts.SuitorMessenger.Send(QuarrelParts.Player, 13.9f, evenIfTooSoon: true));
    }

    [Fact]
    public void SuitorMessenger_PassesOverAHouseRefusedInTheLastFourWeeks()
    {
        MakeTheSuitorsOfThePlayer();
        _parts.SuitorMessenger.Refuse("beauchamp", 7f);

        Assert.Equal("grey", _parts.SuitorMessenger.Send(QuarrelParts.Player, 7f)!.SubjectId);
        Assert.Equal("beauchamp", _parts.SuitorMessenger.Send(QuarrelParts.Player, 35f, evenIfTooSoon: true)!.SubjectId);
    }

    // The player as a baron; Beauchamp, a knight's house, and Grey, an esquire's, would take his fee.
    private void MakeTheSuitorsOfThePlayer()
    {
        _parts.Rig.World.PeerageByClan[QuarrelParts.Player] = Dignity.Baron;
        _parts.Rig.World.Houses.Clear();
        _parts.Rig.World.AddHouse("beauchamp", "richard").AddHouse("grey", "john_grey");
        _parts.Rig.StandingLadder.Place("richard", Dignity.Knight, 0f);
        _parts.Rig.StandingLadder.Place("john_grey", Dignity.Esquire, 0f);
        _parts.Rig.World.RealmByClan["grey"] = "england";
    }
}

using Bannerlord.Affinities.Domain.Mustering;
using Bannerlord.Affinities.Domain.Patronage.Port;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.MusteringTests;

public class CallMusterUseCaseTests
{
    private readonly MusterParts _parts = new(new Rig());

    [Fact]
    public void CallForFeud_CallsEveryRetainerForAFortnight_WhenTheLordLeadsAPrivateWar()
    {
        _parts.Lord("warwick", "beaumont", "clinton");
        _parts.Rig.World.AddFeud("warwick", new Feud("war-1", "willoughby"));

        MusterCall? called = _parts.CallMuster.CallForFeud("warwick", "player", 10f);

        Assert.NotNull(called);
        Assert.Equal(MusterCause.PrivateWar, called!.Cause);
        Assert.Equal("willoughby", called.EnemyClanId);
        Assert.Equal(new[] { "beaumont", "clinton" }, called.CalledClanIds);
        Assert.Equal(24f, called.EndDay);
        Assert.Same(called, _parts.Roll.Find("warwick"));
    }

    [Fact]
    public void CallForFeud_CallsNobody_WhenTheLordIsAtPeace()
    {
        _parts.Lord("warwick", "beaumont");

        Assert.Null(_parts.CallMuster.CallForFeud("warwick", "player", 10f));
        Assert.True(_parts.Roll.IsEmpty);
    }

    [Fact]
    public void CallForFeud_SummonsThePlayerToAnswerInFiveDays_WhenHeWearsTheLordsLivery()
    {
        _parts.Lord("warwick", "player");
        _parts.Rig.World.AddFeud("warwick", new Feud("war-1", "willoughby"));

        MusterCall called = _parts.CallMuster.CallForFeud("warwick", "player", 10f)!;

        Assert.Equal(SummonsState.Awaited, called.PlayerSummons);
        Assert.Equal(15f, called.AnswerByDay);
    }

    [Fact]
    public void CallForFeud_TellsTheTalkOfTheShire()
    {
        _parts.Lord("warwick", "beaumont");
        _parts.Rig.World.AddFeud("warwick", new Feud("war-1", "willoughby"));

        _parts.CallMuster.CallForFeud("warwick", "player", 10f);

        Assert.Single(_parts.Rumours.Heard);
        Assert.Equal("warwick", _parts.Rumours.Heard[0].Call.LordClanId);
    }

    [Fact]
    public void CallGeneral_CallsEveryHouseOfThePlayersLivery_AndJoinsThoseCalledOneByOne()
    {
        _parts.Lord("player", "beaumont", "clinton");
        _parts.CallMuster.CallOne("player", "beaumont", 3f);

        MusterCallResult result = _parts.CallMuster.CallGeneral("player", 5f);

        Assert.Equal(MusterCallResult.Joined, result);
        Assert.Equal(new[] { "beaumont", "clinton" }, _parts.Roll.Find("player")!.CalledClanIds);
        Assert.Equal(19f, _parts.Roll.Find("player")!.EndDay);
    }

    [Fact]
    public void CallGeneral_IsRefused_WithinTwentyEightDaysOfTheLastGeneralCall()
    {
        _parts.Lord("player", "beaumont");
        _parts.CallMuster.CallGeneral("player", 5f);
        _parts.EndMuster.End("player", 19f);

        Assert.Equal(MusterCallResult.TooSoon, _parts.CallMuster.CallGeneral("player", 30f));
        Assert.Equal(3, _parts.CallMuster.DaysUntilGeneralCall("player", 30f));
        Assert.Equal(MusterCallResult.Called, _parts.CallMuster.CallGeneral("player", 33f));
    }

    [Fact]
    public void CallGeneral_MayBeCalledAgainAtOnce_WhileThePlayerLeadsAPrivateWar()
    {
        _parts.Lord("player", "beaumont");
        _parts.Rig.World.AddFeud("player", new Feud("war-1", "willoughby"));
        _parts.CallMuster.CallGeneral("player", 5f);
        _parts.EndMuster.End("player", 6f);

        Assert.Equal(MusterCallResult.Called, _parts.CallMuster.CallGeneral("player", 7f));
    }

    [Fact]
    public void CallGeneral_IsRefused_WhenThePlayerRetainsNobodyOrHasCalledThemAll()
    {
        _parts.Lord("player");
        Assert.Equal(MusterCallResult.NoRetainers, _parts.CallMuster.CallGeneral("player", 5f));

        _parts.Lord("player", "beaumont");
        _parts.CallMuster.CallOne("player", "beaumont", 5f);

        Assert.Equal(MusterCallResult.AlreadyCalled, _parts.CallMuster.CallGeneral("player", 5f));
    }

    [Fact]
    public void CallOne_CallsOneHouseOfThePlayersLivery_WithoutCountingAsAGeneralCall()
    {
        _parts.Lord("player", "beaumont", "clinton");

        Assert.Equal(MusterCallResult.Called, _parts.CallMuster.CallOne("player", "beaumont", 5f));

        Assert.Equal(new[] { "beaumont" }, _parts.Roll.Find("player")!.CalledClanIds);
        Assert.Equal(MusterCause.PlayerCall, _parts.Roll.Find("player")!.Cause);
        Assert.Equal(0, _parts.CallMuster.DaysUntilGeneralCall("player", 5f));
        Assert.Empty(_parts.Rumours.Heard);
    }

    [Fact]
    public void CallOne_IsRefused_ForAHouseOfAnotherLivery()
    {
        _parts.Lord("player");
        _parts.Lord("warwick", "beaumont");

        Assert.Equal(MusterCallResult.NotRetainer, _parts.CallMuster.CallOne("player", "beaumont", 5f));
    }

    [Fact]
    public void CallStaged_CallsTheRetainersOfALordAtPeace_ForTheDaysAsked()
    {
        _parts.Lord("warwick", "beaumont");

        MusterCall called = _parts.CallMuster.CallStaged("warwick", "player", 10f, 2f)!;

        Assert.Equal(MusterCause.Console, called.Cause);
        Assert.Equal(12f, called.EndDay);
    }
}

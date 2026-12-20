using Bannerlord.Affinities.Domain.Mustering;
using Bannerlord.Affinities.Domain.Talk;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.TalkTests;

public class MusterGossipTests
{
    private readonly Rig _rig = new();
    private readonly MusterGossip _musterGossip;

    public MusterGossipTests()
    {
        _rig.World.RealmByClan["warwick"] = "england";
        _musterGossip = new MusterGossip(_rig.TalkOfTheShire);
    }

    private static MusterCall Call(MusterCause cause, string? enemyClanId) =>
        new("warwick", cause, null, enemyClanId, 3f, 17f, new List<string> { "beaumont" }, new List<string>(),
            SummonsState.NotSummoned, 0f);

    [Fact]
    public void Called_TellsTheTalkOfTheShire_WhoCalledAndAgainstWhom()
    {
        _musterGossip.Called(Call(MusterCause.PrivateWar, "willoughby"), 3f);

        Rumour rumour = Assert.Single(_rig.Rumours.Rumours);
        Assert.Equal(RumourKind.MusterCalled, rumour.Kind);
        Assert.Equal("warwick", rumour.HouseId);
        Assert.Equal("willoughby", rumour.OtherHouseId);
        Assert.Equal("england", rumour.RealmId);
        Assert.Equal(3f, rumour.Day);
    }

    [Fact]
    public void Called_NamesNoEnemy_ForAMusterOfNoWar()
    {
        _musterGossip.Called(Call(MusterCause.PlayerCall, null), 3f);

        Assert.Null(Assert.Single(_rig.Rumours.Rumours).OtherHouseId);
    }
}

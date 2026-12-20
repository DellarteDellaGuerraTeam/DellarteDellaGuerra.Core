using Bannerlord.Affinities.Domain.Mustering;
using Bannerlord.Affinities.Domain.Patronage.Port;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.MusteringTests;

public class CallFeudMustersUseCaseTests
{
    private readonly MusterParts _parts = new(new Rig());

    [Fact]
    public void Execute_CallsOutEveryLordAtPrivateWarWhoRetainsHouses()
    {
        _parts.Lord("warwick", "beaumont");
        _parts.Lord("percy", "grey");
        _parts.Rig.World.AddFeud("warwick", new Feud("war-1", "willoughby"));

        IReadOnlyList<MusterCall> called = _parts.CallFeudMusters.Execute("player", 10f);

        Assert.Equal(new[] { "warwick" }, called.Select(musterCall => musterCall.LordClanId));
    }

    [Fact]
    public void Execute_LeavesThePlayersHouseToCallItsOwnMen()
    {
        _parts.Lord("player", "beaumont");
        _parts.Rig.World.AddFeud("player", new Feud("war-1", "willoughby"));

        Assert.Empty(_parts.CallFeudMusters.Execute("player", 10f));
    }

    [Fact]
    public void Execute_WaitsAFortnightAfterAMusterEnded_BeforeCallingTheSameLordsMenAgain()
    {
        _parts.Lord("warwick", "beaumont");
        _parts.Rig.World.AddFeud("warwick", new Feud("war-1", "willoughby"));
        _parts.CallFeudMusters.Execute(null, 10f);
        _parts.EndMuster.EndDue(24f);

        Assert.Empty(_parts.CallFeudMusters.Execute(null, 37f));
        Assert.Single(_parts.CallFeudMusters.Execute(null, 38f));
    }

    [Fact]
    public void Execute_CallsNobodyTwice_WhileAMusterRuns()
    {
        _parts.Lord("warwick", "beaumont");
        _parts.Rig.World.AddFeud("warwick", new Feud("war-1", "willoughby"));
        _parts.CallFeudMusters.Execute(null, 10f);

        Assert.Empty(_parts.CallFeudMusters.Execute(null, 11f));
    }
}

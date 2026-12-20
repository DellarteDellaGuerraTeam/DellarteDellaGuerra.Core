using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.MusteringTests;

public class NoteMusterRiderUseCaseTests
{
    private readonly MusterParts _parts = new(new Rig());

    public NoteMusterRiderUseCaseTests()
    {
        _parts.Lord("player", "beaumont", "clinton");
        _parts.CallMuster.CallOne("player", "beaumont", 10f);
    }

    [Fact]
    public void Execute_WritesDownACalledHouseSentToItsLord_Once()
    {
        Assert.True(_parts.NoteRider.Execute("player", "beaumont"));
        Assert.False(_parts.NoteRider.Execute("player", "beaumont"));

        Assert.True(_parts.Roll.Find("player")!.Rode("beaumont"));
    }

    [Fact]
    public void Execute_WritesDownNothing_ForAHouseNotCalledOrALordWithNoMuster()
    {
        Assert.False(_parts.NoteRider.Execute("player", "clinton"));
        Assert.False(_parts.NoteRider.Execute("warwick", "beaumont"));
    }
}

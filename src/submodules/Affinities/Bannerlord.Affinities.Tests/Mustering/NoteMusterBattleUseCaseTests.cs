using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.MusteringTests;

public class NoteMusterBattleUseCaseTests
{
    private readonly MusterParts _parts = new(new Rig());

    public NoteMusterBattleUseCaseTests()
    {
        _parts.Lord("player", "beaumont", "clinton");
        _parts.CallMuster.CallGeneral("player", 10f);
    }

    [Fact]
    public void Execute_NotesTheCalledHousesThatStandOnTheirLordsSide()
    {
        Assert.Equal(1, _parts.NoteBattle.Execute(new[] { "player", "beaumont", "percy" }));

        Assert.True(_parts.Roll.Find("player")!.SawBattle("beaumont"));
        Assert.False(_parts.Roll.Find("player")!.SawBattle("clinton"));
    }

    [Fact]
    public void Execute_NotesNothing_WhenTheLordIsNotOnThatSide()
    {
        Assert.Equal(0, _parts.NoteBattle.Execute(new[] { "beaumont", "clinton" }));
    }

    [Fact]
    public void Execute_NotesAHouseOnce()
    {
        _parts.NoteBattle.Execute(new[] { "player", "beaumont" });

        Assert.Equal(0, _parts.NoteBattle.Execute(new[] { "player", "beaumont" }));
    }
}

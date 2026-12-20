using Bannerlord.Affinities.Domain.Quarrels;
using Xunit;

namespace Bannerlord.Affinities.Tests.QuarrelsTests;

public class StageQuarrelUseCaseTests
{
    private readonly QuarrelParts _parts = new();

    [Fact]
    public void Execute_BeginsAQuarrelBetweenTwoNeighbours_AtTheirSharedVillage()
    {
        (Quarrel? quarrel, StageRefusal? refusal) = _parts.Stage.Execute("clinton", "beaumont", null, QuarrelParts.Player, 5f);

        Assert.Null(refusal);
        Assert.Equal("stoneleigh", quarrel!.PlaceId);
        Assert.Equal("warwickshire", quarrel.ShireId);
    }

    [Fact]
    public void Execute_RefusesTwoHousesThatMayNotQuarrel()
    {
        _parts.Retain("clinton", "warwick");

        Assert.Equal(StageRefusal.MayNotQuarrel, _parts.Stage.Execute("clinton", "beaumont", null, QuarrelParts.Player, 5f).Refusal);
    }

    [Fact]
    public void Execute_WithThePlayersHouse_IsOverHisHolding_OrRefusedWhenHeHoldsNothing()
    {
        _parts.Retain(QuarrelParts.Player, "warwick");
        Assert.Equal(StageRefusal.NothingHeld, _parts.Stage.Execute(QuarrelParts.Player, "clinton", "stoneleigh", QuarrelParts.Player, 5f).Refusal);

        _parts.PlayersManor();
        Quarrel quarrel = _parts.Stage.Execute(QuarrelParts.Player, "clinton", "stoneleigh", QuarrelParts.Player, 5f).Quarrel!;

        Assert.Equal(QuarrelPart.HisHolding, quarrel.Part);
        Assert.Equal("croft", quarrel.HoldingId);
    }

    [Fact]
    public void Execute_RefusesASecondQuarrelTouchingThePlayer()
    {
        _parts.Retain("beaumont", QuarrelParts.Player);
        _parts.Stage.Execute("beaumont", "clinton", null, QuarrelParts.Player, 5f);

        Assert.Equal(StageRefusal.PlayerDrawnInAlready, _parts.Stage.Execute("beaumont", "clinton", null, QuarrelParts.Player, 5f).Refusal);
    }
}

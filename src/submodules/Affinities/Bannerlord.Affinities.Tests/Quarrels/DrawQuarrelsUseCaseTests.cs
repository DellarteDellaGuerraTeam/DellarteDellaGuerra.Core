using Bannerlord.Affinities.Domain.Estates;
using Bannerlord.Affinities.Domain.Quarrels;
using Xunit;

namespace Bannerlord.Affinities.Tests.QuarrelsTests;

public class DrawQuarrelsUseCaseTests
{
    private readonly QuarrelParts _parts = new();

    [Fact]
    public void Execute_ARealmFallsIntoAQuarrel_WhenItsWeeklyChanceFalls()
    {
        Quarrel quarrel = Assert.Single(_parts.DrawQuarrels.Execute(QuarrelParts.Player, 7f));

        Assert.Equal(("beaumont", "clinton"), (quarrel.FirstHouseId, quarrel.SecondHouseId));
        Assert.Equal(QuarrelPart.None, quarrel.Part);
    }

    [Fact]
    public void Execute_BeginsNothing_WhenTheChanceFails()
    {
        _parts.Draw.Then(_parts.Rules.ChanceForThePlayerAWeek, _parts.Rules.ChanceARealmAWeek);

        Assert.Empty(_parts.DrawQuarrels.Execute(QuarrelParts.Player, 7f));
    }

    [Fact]
    public void Execute_AShireHoldsOneQuarrelAtATime()
    {
        _parts.DrawQuarrels.Execute(QuarrelParts.Player, 7f);

        Assert.Empty(_parts.DrawQuarrels.Execute(QuarrelParts.Player, 14f));
        Assert.Single(_parts.Roll.All());
    }

    [Fact]
    public void Execute_LeavesThePlayersMenOutOfTheRealmsDraw()
    {
        _parts.Retain("beaumont", QuarrelParts.Player);
        _parts.Draw.Then(_parts.Rules.ChanceForThePlayerAWeek);

        Assert.Empty(_parts.DrawQuarrels.Execute(QuarrelParts.Player, 7f));
    }

    [Fact]
    public void Execute_DrawsThePlayerIn_ThroughHisMan_WhenHisChanceFalls()
    {
        _parts.Retain("beaumont", QuarrelParts.Player);

        Quarrel quarrel = Assert.Single(_parts.DrawQuarrels.Execute(QuarrelParts.Player, 7f));

        Assert.Equal(QuarrelPart.HisMan, quarrel.Part);
        Assert.Equal("beaumont", quarrel.FirstHouseId);
    }

    [Fact]
    public void Execute_DrawsThePlayerIn_OverHisOwnManor()
    {
        _parts.Retain(QuarrelParts.Player, "warwick");
        _parts.Rig.Manors.Save(new Manor("croft", "Croft manor", "stoneleigh", QuarrelParts.Player, 840, false));
        _parts.Draw.Then(0, 1);

        Quarrel quarrel = Assert.Single(_parts.DrawQuarrels.Execute(QuarrelParts.Player, 7f));

        Assert.Equal(QuarrelPart.HisHolding, quarrel.Part);
        Assert.Equal("croft", quarrel.HoldingId);
        Assert.Equal("clinton", quarrel.SecondHouseId);
    }

    [Fact]
    public void MayDrawInThePlayer_NotWhileAQuarrelTouchesHim_NorWithinAFortnightOfTheLast()
    {
        _parts.Retain("beaumont", QuarrelParts.Player);
        Quarrel quarrel = _parts.BeaumontAndClinton(day: 10f);

        Assert.False(_parts.DrawQuarrels.MayDrawInThePlayer(30f));

        _parts.Ending.Dropped(quarrel, 12f);

        Assert.False(_parts.DrawQuarrels.MayDrawInThePlayer(23.9f));
        Assert.True(_parts.DrawQuarrels.MayDrawInThePlayer(24f));
    }
}

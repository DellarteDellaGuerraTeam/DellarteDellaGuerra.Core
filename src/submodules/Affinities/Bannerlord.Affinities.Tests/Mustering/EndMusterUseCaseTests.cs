using Bannerlord.Affinities.Domain.Mustering;
using Bannerlord.Affinities.Domain.Patronage.Port;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.MusteringTests;

public class EndMusterUseCaseTests
{
    private readonly MusterParts _parts = new(new Rig());

    [Fact]
    public void EndDue_EndsAMuster_WhenItsFortnightIsOut()
    {
        _parts.Lord("warwick", "beaumont");
        _parts.Rig.World.AddFeud("warwick", new Feud("war-1", "willoughby"));
        _parts.CallMuster.CallForFeud("warwick", null, 10f);

        Assert.Empty(_parts.EndMuster.EndDue(23f));
        Assert.Single(_parts.EndMuster.EndDue(24f));
        Assert.True(_parts.Roll.IsEmpty);
        Assert.Equal(24f, _parts.Roll.LastEnded("warwick"));
    }

    [Fact]
    public void EndDue_EndsAMusterEarly_WhenItsPrivateWarIsOver()
    {
        _parts.Lord("warwick", "beaumont");
        _parts.Rig.World.AddFeud("warwick", new Feud("war-1", "willoughby"));
        _parts.CallMuster.CallForFeud("warwick", null, 10f);
        _parts.Rig.World.Feuds.Clear();

        Assert.Single(_parts.EndMuster.EndDue(11f));
    }

    [Fact]
    public void EndDue_EndsAMusterEarly_WhenTheLordsHouseIsGone()
    {
        _parts.Lord("player", "beaumont");
        _parts.CallMuster.CallGeneral("player", 10f);
        _parts.Rig.World.FallenHouses.Add("player");

        Assert.Single(_parts.EndMuster.EndDue(11f));
    }

    [Fact]
    public void End_CostsThePlayerAPointOfGoodLordshipForEachHouseThatSawNoBattle()
    {
        _parts.Lord("player", "beaumont", "clinton", "grey");
        _parts.Rig.GoodLordshipLedger.Set("player", 50);
        _parts.CallMuster.CallGeneral("player", 10f);
        _parts.Rode("player", "beaumont", "clinton", "grey");
        _parts.NoteBattle.Execute(new[] { "player", "clinton" });

        MusterEnding ending = _parts.EndMuster.End("player", 24f)!;

        Assert.Equal(new[] { "beaumont", "grey" }, ending.IdleClanIds);
        Assert.Equal(48, ending.GoodLordship);
        Assert.Equal(48, _parts.Rig.GoodLordship.ScoreOf("player"));
    }

    [Fact]
    public void End_DoesNotCountAHouseThatWasNeverFreeToRide()
    {
        _parts.Lord("player", "beaumont", "clinton");
        _parts.Rig.GoodLordshipLedger.Set("player", 50);
        _parts.CallMuster.CallGeneral("player", 10f);
        _parts.Rode("player", "clinton");

        MusterEnding ending = _parts.EndMuster.End("player", 24f)!;

        Assert.Equal(new[] { "clinton" }, ending.IdleClanIds);
        Assert.Equal(49, ending.GoodLordship);
    }

    [Fact]
    public void End_DoesNotJudgeALordAtPrivateWar()
    {
        _parts.Lord("warwick", "beaumont");
        _parts.Rig.GoodLordshipLedger.Set("warwick", 50);
        _parts.Rig.World.AddFeud("warwick", new Feud("war-1", "willoughby"));
        _parts.CallMuster.CallForFeud("warwick", null, 10f);

        MusterEnding ending = _parts.EndMuster.End("warwick", 24f)!;

        Assert.Empty(ending.IdleClanIds);
        Assert.Equal(50, _parts.Rig.GoodLordship.ScoreOf("warwick"));
    }

    [Fact]
    public void End_DoesNotCountAHouseThatHasLeftTheLivery()
    {
        _parts.Lord("player", "beaumont");
        _parts.Rig.GoodLordshipLedger.Set("player", 50);
        _parts.CallMuster.CallGeneral("player", 10f);
        _parts.Rode("player", "beaumont");
        _parts.Rig.Indentures.Remove("beaumont");

        Assert.Empty(_parts.EndMuster.End("player", 24f)!.IdleClanIds);
    }

    [Fact]
    public void End_LapsesThePlayersSummons_WhenItIsStillAwaited()
    {
        _parts.Lord("warwick", "player");
        _parts.Rig.World.AddFeud("warwick", new Feud("war-1", "willoughby"));
        _parts.CallMuster.CallForFeud("warwick", "player", 10f);

        Assert.True(_parts.EndMuster.End("warwick", 12f)!.SummonsLapsed);
    }

    [Fact]
    public void SendHome_JudgesThatHouseAlone_AndEndsTheMusterWithTheLast()
    {
        _parts.Lord("player", "beaumont", "clinton");
        _parts.Rig.GoodLordshipLedger.Set("player", 50);
        _parts.CallMuster.CallGeneral("player", 10f);
        _parts.Rode("player", "beaumont", "clinton");

        MusterEnding first = _parts.EndMuster.SendHome("player", "beaumont", 12f)!;

        Assert.Equal(new[] { "beaumont" }, first.IdleClanIds);
        Assert.Equal(new[] { "clinton" }, _parts.Roll.Find("player")!.CalledClanIds);

        _parts.EndMuster.SendHome("player", "clinton", 12f);

        Assert.Null(_parts.Roll.Find("player"));
        Assert.Equal(48, _parts.Rig.GoodLordship.ScoreOf("player"));
    }

    [Fact]
    public void SendHome_DoesNothing_ForAHouseNotCalled()
    {
        _parts.Lord("player", "beaumont");

        Assert.Null(_parts.EndMuster.SendHome("player", "beaumont", 12f));
    }
}

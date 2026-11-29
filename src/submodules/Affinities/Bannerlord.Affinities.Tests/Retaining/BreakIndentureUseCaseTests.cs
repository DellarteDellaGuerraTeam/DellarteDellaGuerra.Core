using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.RetainingTests;

public class BreakIndentureUseCaseTests
{
    [Fact]
    public void Execute_ReturnsNull_WhenTheHouseServesNobody()
    {
        var rig = new Rig();

        var ended = rig.BreakIndenture.Execute("retainer", dismissedByLord: true);

        Assert.Null(ended);
    }

    [Fact]
    public void Execute_JudgesNobody_WhenTheHouseServesNobody()
    {
        var rig = new Rig();

        rig.BreakIndenture.Execute("retainer", dismissedByLord: true);

        Assert.Null(rig.GoodLordshipLedger.Find("retainer"));
    }

    [Fact]
    public void Execute_RemovesAndReturnsTheIndenture_WhenTheRetainerWalksAway()
    {
        var rig = new Rig();
        rig.Indentures.Save(new Indenture("retainer", "lord", 2000, 4f));

        var ended = rig.BreakIndenture.Execute("retainer", dismissedByLord: false);

        Assert.Equal(new Indenture("retainer", "lord", 2000, 4f), ended);
        Assert.Null(rig.Indentures.FindByRetainer("retainer"));
    }

    [Fact]
    public void Execute_CostsTheLordNothing_WhenTheRetainerWalksAway()
    {
        var rig = new Rig();
        rig.Indentures.Save(new Indenture("retainer", "lord", 2000, 4f));

        rig.BreakIndenture.Execute("retainer", dismissedByLord: false);

        Assert.Null(rig.GoodLordshipLedger.Find("lord"));
    }

    [Fact]
    public void Execute_RemovesTheIndentureAndLowersTheLordsScoreByFive_WhenTheLordDismissesTheRetainer()
    {
        var rig = new Rig();
        rig.Indentures.Save(new Indenture("retainer", "lord", 2000, 4f));

        var ended = rig.BreakIndenture.Execute("retainer", dismissedByLord: true);

        Assert.Equal("lord", ended!.LordClanId);
        Assert.Null(rig.Indentures.FindByRetainer("retainer"));
        Assert.Equal(45, rig.GoodLordship.ScoreOf("lord"));
    }

    [Fact]
    public void Execute_LeavesTheLordsOtherRetainersBound_WhenOneIsDismissed()
    {
        var rig = new Rig();
        rig.Indentures.Save(new Indenture("one", "lord", 2000, 4f));
        rig.Indentures.Save(new Indenture("two", "lord", 2000, 4f));

        rig.BreakIndenture.Execute("one", dismissedByLord: true);

        Assert.Equal("lord", rig.Affinity.LordOf("two"));
    }
}

using Bannerlord.Affinities.Domain.Quarrels;
using Bannerlord.Affinities.Domain.Talk;
using Xunit;

namespace Bannerlord.Affinities.Tests.QuarrelsTests;

public class HisMansQuarrelUseCaseTests
{
    private readonly QuarrelParts _parts = new();
    private readonly Quarrel _quarrel;

    public HisMansQuarrelUseCaseTests()
    {
        _parts.Retain("beaumont", QuarrelParts.Player);
        _quarrel = _parts.BeaumontAndClinton(day: 10f);
    }

    [Fact]
    public void Stakes_StatesWhatEachWayCosts_AndTheChanceOfEach()
    {
        IReadOnlyList<ChoiceStakes> stakes = _parts.HisMans.Stakes(_quarrel, QuarrelParts.Player);

        Assert.Equal(new[] { QuarrelChoice.Maintain, QuarrelChoice.LoveDay, QuarrelChoice.LeaveToTheLaw }, stakes.Select(each => each.Choice));
        Assert.Equal(500, stakes[0].Cost);
        Assert.Equal(50, stakes[0].Chance);
        Assert.Equal(250, stakes[1].Cost);
        Assert.Null(stakes[1].Chance);
        Assert.Equal(67, stakes[2].Chance);
        Assert.All(stakes, each => Assert.True(each.IsOpen));
    }

    [Fact]
    public void Maintain_CostsGoldByTheDegreeOfTheHouses_AndRaisesHisNameMore_WhenHisManWins()
    {
        QuarrelOutcome outcome = _parts.HisMans.Maintain(_quarrel, QuarrelParts.Player, 12f);

        Assert.Equal(QuarrelEndKind.Maintained, outcome.End!.Kind);
        Assert.Equal("beaumont", outcome.End.WinnerId);
        Assert.Equal(500, outcome.GoldSpent);
        Assert.Equal(4500, _parts.Rig.World.GoldOf(QuarrelParts.Hero));
        Assert.Equal(53, outcome.LordshipAfter);
        Assert.Equal(-5, _parts.Duty.Regard.Of("willoughby"));
        Assert.Equal(49, _parts.Rig.GoodLordship.ScoreOf("willoughby"));
        Assert.Null(_parts.Roll.Find(_quarrel.Id));
        Assert.Empty(_parts.Queue.All());
    }

    [Fact]
    public void Maintain_RaisesHisNameForTrying_WhenHisManLoses()
    {
        _parts.Draw.Then(99);

        QuarrelOutcome outcome = _parts.HisMans.Maintain(_quarrel, QuarrelParts.Player, 12f);

        Assert.Equal("clinton", outcome.End!.WinnerId);
        Assert.Equal(51, outcome.LordshipAfter);
        Assert.Equal(51, _parts.Rig.GoodLordship.ScoreOf("willoughby"));
    }

    [Fact]
    public void Maintain_IsRefused_WhenThePlayerCannotPay()
    {
        _parts.Rig.World.Gold[QuarrelParts.Hero] = 499;

        QuarrelOutcome outcome = _parts.HisMans.Maintain(_quarrel, QuarrelParts.Player, 12f);

        Assert.Equal(QuarrelRefusal.CannotPay, outcome.Refusal);
        Assert.NotNull(_parts.Roll.Find(_quarrel.Id));
        Assert.Equal(QuarrelRefusal.CannotPay, _parts.HisMans.Stakes(_quarrel, QuarrelParts.Player)[0].Refusal);
    }

    [Fact]
    public void LoveDay_CostsHalfOfMaintaining_MakesThemFriends_WithNobodyTheLoser_AndLeavesHisNameAsItWas()
    {
        QuarrelOutcome outcome = _parts.HisMans.LoveDay(_quarrel, QuarrelParts.Player, 12f);

        Assert.Equal(QuarrelEndKind.LoveDay, outcome.End!.Kind);
        Assert.Null(outcome.End.WinnerId);
        Assert.Equal(250, outcome.GoldSpent);
        Assert.Equal(4750, _parts.Rig.World.GoldOf(QuarrelParts.Hero));
        Assert.Equal(50, _parts.Rig.GoodLordship.ScoreOf(QuarrelParts.Player));
        Assert.Equal(50, _parts.Rig.GoodLordship.ScoreOf("willoughby"));
        Assert.Equal(RumourKind.QuarrelLoveDay, _parts.Rig.Rumours.Rumours.Last().Kind);
    }

    [Fact]
    public void LoveDay_IsRefused_WhenTheOtherSidesLordDislikesThePlayer()
    {
        _parts.Rig.World.Relations[(QuarrelParts.Player, "willoughby")] = -1;

        QuarrelOutcome outcome = _parts.HisMans.LoveDay(_quarrel, QuarrelParts.Player, 12f);

        Assert.Equal(QuarrelRefusal.OtherLordDislikesYou, outcome.Refusal);
        Assert.Equal(QuarrelRefusal.OtherLordDislikesYou, _parts.HisMans.Stakes(_quarrel, QuarrelParts.Player)[1].Refusal);
    }

    [Fact]
    public void LeaveToTheLaw_LowersHisName_AndHisManThinksTheLessOfHim_AndGoesToLawAlone()
    {
        QuarrelOutcome outcome = _parts.HisMans.LeaveToTheLaw(_quarrel, QuarrelParts.Player, 12f);

        Assert.Equal(QuarrelEndKind.LeftAlone, outcome.End!.Kind);
        Assert.Equal(48, outcome.LordshipAfter);
        Assert.Equal(-5, _parts.Duty.Regard.Of("beaumont"));
        Assert.Equal(5000, _parts.Rig.World.GoldOf(QuarrelParts.Hero));
    }

    [Fact]
    public void Maintain_ThePlayersOwnOffices_CountForHisSide()
    {
        _parts.Duty.MakeSheriff();

        Assert.Equal(90, _parts.HisMans.Maintained(_quarrel, QuarrelParts.Player).FirstChance);
        Assert.Equal(67, _parts.HisMans.Alone(_quarrel).FirstChance);
    }
}

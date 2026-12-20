using Bannerlord.Affinities.Domain.Quarrels;
using Bannerlord.Affinities.Domain.Talk;
using Bannerlord.Affinities.Tests.DutiesTests;
using Xunit;

namespace Bannerlord.Affinities.Tests.QuarrelsTests;

public class CourtQuarrelUseCaseTests
{
    private readonly QuarrelParts _parts = new();
    private readonly Quarrel _quarrel;

    public CourtQuarrelUseCaseTests()
    {
        _parts.Duty.MakeSheriff();
        _quarrel = _parts.BeaumontAndClinton(day: 10f);
    }

    [Fact]
    public void Judge_AsTheRightLies_IsACaseAtHisCourt_AndItsWinnerWinsTheQuarrel()
    {
        QuarrelOutcome outcome = _parts.Answer.Execute(_quarrel.Id, QuarrelChoice.ForFirst, QuarrelParts.Player, 12f);

        Assert.Equal(QuarrelEndKind.Judged, outcome.End!.Kind);
        Assert.Equal("beaumont", outcome.End.WinnerId);
        Assert.True(outcome.CaseStakes!.Value.IsJust);
        Assert.Equal(4, _parts.Rig.Favour.FavourWith(QuarrelParts.Hero, DutyRig.Crown));
        Assert.Equal(-5, _parts.Duty.Regard.Of("clinton"));
        Assert.Single(_parts.Duty.Judgements.Judgements);
        Assert.Null(_parts.Roll.Find(_quarrel.Id));
    }

    [Fact]
    public void Judge_AgainstTheRight_IsASoldJudgement_WithItsDouceur()
    {
        QuarrelOutcome outcome = _parts.Answer.Execute(_quarrel.Id, QuarrelChoice.ForSecond, QuarrelParts.Player, 12f);

        Assert.Equal("clinton", outcome.End!.WinnerId);
        Assert.True(outcome.CaseStakes!.Value.IsSold);
        Assert.Equal(5500, _parts.Rig.World.GoldOf(QuarrelParts.Hero));
        Assert.Contains(_parts.Rig.Rumours.Rumours, rumour => rumour.Kind == RumourKind.JudgementSold);
    }

    [Fact]
    public void Stakes_ShowWhatEachJudgementBrings_BeforeItIsGiven()
    {
        IReadOnlyList<ChoiceStakes> stakes = _parts.Court.Stakes(_quarrel, QuarrelParts.Player);

        Assert.Equal(new[] { QuarrelChoice.ForFirst, QuarrelChoice.ForSecond, QuarrelChoice.LetTheLawRun }, stakes.Select(each => each.Choice));
        Assert.True(stakes[0].CaseStakes!.Value.IsJust);
        Assert.Equal(500, stakes[1].CaseStakes!.Value.Douceur);
        Assert.Equal(50, stakes[2].Chance);
    }

    [Fact]
    public void Judge_IsRefused_WhenThePlayerNoLongerSitsInThatShire()
    {
        _parts.Rig.Offices.Save(_parts.Rig.Offices.Find(DutyRig.Sheriff)! with { HolderClanId = null });

        Assert.Equal(QuarrelRefusal.NotYourCourt, _parts.Court.Judge(_quarrel, true, QuarrelParts.Player, 12f).Refusal);
        Assert.NotNull(_parts.Roll.Find(_quarrel.Id));
    }

    [Fact]
    public void Answer_RefusesAChoiceThatIsNotThePlayersPart()
    {
        Assert.Equal(QuarrelRefusal.NotYourQuarrel, _parts.Answer.Execute(_quarrel.Id, QuarrelChoice.Maintain, QuarrelParts.Player, 12f).Refusal);
        Assert.Equal(QuarrelRefusal.NotYourQuarrel, _parts.Answer.Execute(99, QuarrelChoice.ForFirst, QuarrelParts.Player, 12f).Refusal);
    }
}

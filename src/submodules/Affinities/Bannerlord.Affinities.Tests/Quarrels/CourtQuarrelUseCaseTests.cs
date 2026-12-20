using Bannerlord.Affinities.Domain.Duties;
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
    public void Judge_AsTheRightLies_WithNoCourtDue_IsJudgedAtHisBench_ButEarnsNoDutyDone()
    {
        QuarrelOutcome outcome = _parts.Answer.Execute(_quarrel.Id, QuarrelChoice.ForFirst, QuarrelParts.Player, 12f);

        Assert.Equal(QuarrelEndKind.Judged, outcome.End!.Kind);
        Assert.Equal("beaumont", outcome.End.WinnerId);
        Assert.True(outcome.CaseStakes!.Value.IsJust);
        Assert.Null(outcome.ServedAs);
        Assert.Equal(0, _parts.Rig.Favour.FavourWith(QuarrelParts.Hero, DutyRig.Crown));
        Assert.Equal(5000, _parts.Rig.World.GoldOf(QuarrelParts.Hero));
        Assert.Equal(-5, _parts.Duty.Regard.Of("clinton"));
        Assert.Equal(new[] { false }, _parts.Duty.Judgements.Of(DutyRig.Sheriff));
        Assert.Null(_parts.Roll.Find(_quarrel.Id));
    }

    [Fact]
    public void Judge_WhenTheCountyCourtIsDue_ServesAsIt_PayingItsPerquisitesAndFavour_AndDroppingItsDrawnCase()
    {
        _parts.Duty.Duties.Save(new Duty(DutyRig.Sheriff, DutyKind.HoldCountyCourt, 8f, 18f, "warwick", 0, false,
            _parts.Duty.Cases.Make("beauchamp", null, "common", "warwick", true, QuarrelParts.Player)));

        Assert.Equal(4, _parts.Court.Stakes(_quarrel, QuarrelParts.Player)[0].CaseStakes!.Value.PatronFavour);

        QuarrelOutcome outcome = _parts.Answer.Execute(_quarrel.Id, QuarrelChoice.ForFirst, QuarrelParts.Player, 12f);

        Assert.Equal(DutyKind.HoldCountyCourt, outcome.ServedAs);
        Assert.Equal(4, _parts.Rig.Favour.FavourWith(QuarrelParts.Hero, DutyRig.Crown));
        Assert.Equal(5600, _parts.Rig.World.GoldOf(QuarrelParts.Hero));
        Assert.Null(_parts.Duty.Duties.Find(DutyRig.Sheriff));
        Assert.Equal(0, _parts.Duty.Regard.Of("beauchamp"));
        Assert.Equal(-5, _parts.Duty.Regard.Of("clinton"));
    }

    [Fact]
    public void Stakes_WithNoCourtDue_PromiseNoFavourForAJustJudgement()
    {
        Assert.Equal(0, _parts.Court.Stakes(_quarrel, QuarrelParts.Player)[0].CaseStakes!.Value.PatronFavour);
        Assert.Null(_parts.Court.CourtDueOf(_quarrel, QuarrelParts.Player));
    }

    [Fact]
    public void Judge_AgainstTheRight_CountsTowardTheOfficesHabit_LikeAnySoldJudgement()
    {
        _parts.Duty.Judgements.Record(DutyRig.Sheriff, true);
        _parts.Rig.Favour.Set(QuarrelParts.Hero, DutyRig.Crown, 20);

        QuarrelOutcome outcome = _parts.Answer.Execute(_quarrel.Id, QuarrelChoice.ForSecond, QuarrelParts.Player, 12f);

        Assert.True(outcome.CaseStakes!.Value.MakesAHabit);
        Assert.Equal(new[] { true, true }, _parts.Duty.Judgements.Of(DutyRig.Sheriff));
        Assert.Equal(12, _parts.Rig.Favour.FavourWith(QuarrelParts.Hero, DutyRig.Crown));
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

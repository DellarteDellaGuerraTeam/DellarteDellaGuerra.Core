using Bannerlord.Affinities.Domain.Quarrels;
using Bannerlord.Affinities.Domain.Talk;
using Xunit;

namespace Bannerlord.Affinities.Tests.QuarrelsTests;

public class QuarrelRoundUseCaseTests
{
    private readonly QuarrelParts _parts = new();

    [Fact]
    public void Execute_SettlesAQuarrelOfOthersOnItsDay_ByTheWeightOfTheirLords()
    {
        Quarrel quarrel = _parts.BeaumontAndClinton(day: 10f);
        Assert.Empty(_parts.Round.Execute(QuarrelParts.Player, 16.9f));

        QuarrelOutcome outcome = Assert.Single(_parts.Round.Execute(QuarrelParts.Player, 17f));

        Assert.Equal(QuarrelEndKind.ByWeight, outcome.End!.Kind);
        Assert.Equal("beaumont", outcome.End.WinnerId);
        Assert.Equal(50, outcome.Chance);
        Assert.Null(_parts.Roll.Find(quarrel.Id));
    }

    [Fact]
    public void Execute_TheWinnersLordIsThoughtTheBetterLord_TheLosersTheWorse_AndTheShireHearsWhoWon()
    {
        _parts.BeaumontAndClinton(day: 10f);

        _parts.Round.Execute(QuarrelParts.Player, 17f);

        Assert.Equal(51, _parts.Rig.GoodLordship.ScoreOf("warwick"));
        Assert.Equal(49, _parts.Rig.GoodLordship.ScoreOf("willoughby"));
        Rumour rumour = _parts.Rig.Rumours.Rumours.Last();
        Assert.Equal(RumourKind.QuarrelSettled, rumour.Kind);
        Assert.Equal(("beaumont", "clinton"), (rumour.HouseId, rumour.OtherHouseId));
    }

    [Fact]
    public void Execute_DropsAQuarrel_WhenItsHousesGoToWar()
    {
        Quarrel quarrel = _parts.BeaumontAndClinton(day: 10f);
        _parts.Rig.World.SetAtWar("beaumont", "clinton");

        QuarrelOutcome outcome = Assert.Single(_parts.Round.Execute(QuarrelParts.Player, 11f));

        Assert.Equal(QuarrelEndKind.Dropped, outcome.End!.Kind);
        Assert.Null(outcome.End.WinnerId);
        Assert.Null(_parts.Roll.Find(quarrel.Id));
        Assert.Equal(50, _parts.Rig.GoodLordship.ScoreOf("warwick"));
    }

    [Fact]
    public void Execute_HisMansQuarrelUnansweredWhenItsDaysRunOut_EndsAsIfHeLeftHisManToTheLaw()
    {
        _parts.Retain("beaumont", QuarrelParts.Player);
        _parts.BeaumontAndClinton(day: 10f);
        Assert.Empty(_parts.Round.Execute(QuarrelParts.Player, 30f));

        QuarrelOutcome outcome = Assert.Single(_parts.Round.Execute(QuarrelParts.Player, 31f));

        Assert.Equal(QuarrelEndKind.LeftAlone, outcome.End!.Kind);
        Assert.Equal(48, outcome.LordshipAfter);
        Assert.Empty(_parts.Queue.All());
    }

    [Fact]
    public void Execute_AQuarrelBeforeHisCourt_WaitsForHisJudgement_UntilItsDaysRunOut()
    {
        _parts.Duty.MakeSheriff();
        _parts.BeaumontAndClinton(day: 10f);

        Assert.Empty(_parts.Round.Execute(QuarrelParts.Player, 20f));
        QuarrelOutcome outcome = Assert.Single(_parts.Round.Execute(QuarrelParts.Player, 31f));

        Assert.Equal(QuarrelEndKind.ByWeight, outcome.End!.Kind);
    }

    [Fact]
    public void Execute_AQuarrelBeforeHisCourt_GoesBackToTheLordsWeight_WhenHeLeavesTheBench()
    {
        _parts.Duty.MakeSheriff();
        Quarrel quarrel = _parts.BeaumontAndClinton(day: 10f);
        _parts.Rig.Offices.Save(_parts.Rig.Offices.Find(quarrel.ShireId + ":Sheriff")! with { HolderClanId = null });

        QuarrelOutcome outcome = Assert.Single(_parts.Round.Execute(QuarrelParts.Player, 17f));

        Assert.Equal(QuarrelEndKind.ByWeight, outcome.End!.Kind);
        Assert.Equal(QuarrelPart.None, outcome.End.Quarrel.Part);
        Assert.Empty(_parts.Queue.All());
    }

    [Fact]
    public void Execute_LetsTheMessengersWhoseMatterLapsedGo()
    {
        _parts.Post.Send(MessengerKind.SuitorSeeksFee, "beauchamp", 1f, 8f);

        _parts.Round.Execute(QuarrelParts.Player, 8f);

        Assert.Empty(_parts.Queue.All());
    }
}

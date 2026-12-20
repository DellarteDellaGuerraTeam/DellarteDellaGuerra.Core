using Bannerlord.Affinities.Domain.Mustering;
using Bannerlord.Affinities.Domain.Patronage.Port;
using Bannerlord.Affinities.Domain.Service;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.MusteringTests;

public class AnswerSummonsUseCaseTests
{
    private readonly MusterParts _parts = new(new Rig());

    public AnswerSummonsUseCaseTests()
    {
        _parts.Lord("warwick", "player");
        _parts.Rig.World.AddFeud("warwick", new Feud("war-1", "willoughby"));
        _parts.Rig.Favour.Set("player-head", "warwick", 30);
        _parts.CallMuster.CallForFeud("warwick", "player", 10f);
    }

    [Fact]
    public void Execute_AnswersTheSummonsWithSixFavour_WhenThePlayerComesWithinReachInTime()
    {
        _parts.Rig.World.Attending.Add(("player-head", "warwick-head"));

        SummonsOutcome outcome = Assert.Single(_parts.AnswerSummons.Execute("player-head", "player", 12f));

        Assert.Equal(SummonsState.Answered, outcome.State);
        Assert.Equal(36, outcome.Favour);
        Assert.Equal(DeedKind.MusterAnswered, _parts.Rig.DeedLog.Deeds.Single().Kind);
    }

    [Fact]
    public void Execute_JudgesTheAnswerOnce()
    {
        _parts.Rig.World.Attending.Add(("player-head", "warwick-head"));
        _parts.AnswerSummons.Execute("player-head", "player", 12f);

        Assert.Empty(_parts.AnswerSummons.Execute("player-head", "player", 13f));
    }

    [Fact]
    public void Execute_WaitsForThePlayer_UntilFiveDaysHavePassed()
    {
        Assert.Empty(_parts.AnswerSummons.Execute("player-head", "player", 14.9f));
        Assert.Equal(SummonsState.Awaited, _parts.Roll.Find("warwick")!.PlayerSummons);
    }

    [Fact]
    public void Execute_CostsEightFavourAndIsRemembered_WhenThePlayerDoesNotCome()
    {
        SummonsOutcome outcome = Assert.Single(_parts.AnswerSummons.Execute("player-head", "player", 15f));

        Assert.Equal(SummonsState.Shirked, outcome.State);
        Assert.Equal(22, outcome.Favour);
        Assert.Equal(new MusterShirk("warwick", 15f), _parts.Roll.Shirk());
    }

    [Fact]
    public void Execute_ReleasesTheSummons_WhenThePlayerHasLeftTheLordsLivery()
    {
        _parts.Rig.Indentures.Remove("player");

        Assert.Empty(_parts.AnswerSummons.Execute("player-head", "player", 20f));
        Assert.Equal(SummonsState.NotSummoned, _parts.Roll.Find("warwick")!.PlayerSummons);
        Assert.Empty(_parts.Rig.DeedLog.Deeds);
    }

    [Fact]
    public void Execute_GivesBackTheTime_WhileTheLordCannotBeJoined()
    {
        _parts.AnswerSummons.Execute("player-head", "player", 11f);
        _parts.Reach.Unreachable.Add("warwick-head");
        _parts.AnswerSummons.Execute("player-head", "player", 14f);
        _parts.Reach.Unreachable.Clear();

        Assert.Empty(_parts.AnswerSummons.Execute("player-head", "player", 17f));
        Assert.Equal(18f, _parts.Roll.Find("warwick")!.AnswerByDay);
        Assert.Equal(SummonsState.Shirked, Assert.Single(_parts.AnswerSummons.Execute("player-head", "player", 18f)).State);
    }

    [Fact]
    public void Execute_GivesBackTheTime_WhileThePlayerIsHeld()
    {
        _parts.Rig.World.HeldHeroes.Add("player-head");

        Assert.Empty(_parts.AnswerSummons.Execute("player-head", "player", 13f));
        Assert.Equal(18f, _parts.Roll.Find("warwick")!.AnswerByDay);
        Assert.Empty(_parts.Rig.DeedLog.Deeds);
    }

    [Fact]
    public void Execute_MovesTheDayBackByFiveDaysAtMost_SoASummonsCannotBePutOffForEver()
    {
        _parts.Reach.Unreachable.Add("warwick-head");

        Assert.Empty(_parts.AnswerSummons.Execute("player-head", "player", 16f));
        Assert.Equal(20f, _parts.Roll.Find("warwick")!.AnswerByDay);
        Assert.Empty(_parts.AnswerSummons.Execute("player-head", "player", 19.9f));
        Assert.Equal(20f, _parts.Roll.Find("warwick")!.AnswerByDay);
        Assert.Equal(SummonsState.Shirked, Assert.Single(_parts.AnswerSummons.Execute("player-head", "player", 20f)).State);
    }

    [Fact]
    public void Execute_JudgesNothing_WhenTheMusterIsOverBeforeTheDailyRoundEndsIt()
    {
        _parts.Rig.World.Feuds.Clear();

        Assert.Empty(_parts.AnswerSummons.Execute("player-head", "player", 15f));
        Assert.Empty(_parts.Rig.DeedLog.Deeds);
        Assert.Null(_parts.Roll.Shirk());
        Assert.True(_parts.EndMuster.EndDue(15f).Single().SummonsLapsed);
    }
}

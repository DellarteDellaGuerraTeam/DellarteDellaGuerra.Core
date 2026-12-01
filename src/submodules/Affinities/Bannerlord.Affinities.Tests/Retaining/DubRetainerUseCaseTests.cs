using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.RetainingTests;

public class DubRetainerUseCaseTests
{
    private readonly Rig _rig = new();
    private readonly HouseBuilder _houses;

    public DubRetainerUseCaseTests()
    {
        _houses = new HouseBuilder(_rig);
        _houses.House("lord", Dignity.Baron);
        _houses.House("esquire", Dignity.Esquire);
        _houses.Retain("esquire", "lord", 2000);
        _rig.VictoryRoll.Save(new SharedVictory("esquire", "lord", 90f));
    }

    [Fact]
    public void Execute_MakesTheHeadAKnightAndProclaimsIt_WhenTheHouseWonABattleAtItsLordsSide()
    {
        DubRetainerResult result = _rig.DubRetainer.Execute("lord", "esquire", 100f);

        Assert.Equal(DubRetainerResult.Dubbed, result);
        Assert.Equal(Dignity.Knight, _rig.StandingLadder.RankOf("esquire-head"));
        Assert.Equal(100f, _rig.Standings.Find("esquire-head")!.SinceDay);
        Assert.Equal(("esquire-head", Dignity.Esquire, Dignity.Knight), Assert.Single(_rig.World.Proclamations));
    }

    [Fact]
    public void Execute_MakesTheHouseReadAsAKnightsHouse_WhenItsHeadIsDubbed()
    {
        _rig.DubRetainer.Execute("lord", "esquire", 100f);

        Assert.Equal(Dignity.Knight, _rig.DignityRoll.Of("esquire"));
    }

    [Fact]
    public void Execute_RaisesTheLordsGoodLordshipByThree_WhenHeDubsHisMan()
    {
        _rig.DubRetainer.Execute("lord", "esquire", 100f);

        Assert.Equal(53, _rig.GoodLordship.ScoreOf("lord"));
    }

    [Fact]
    public void Execute_AsksNoFavourOfTheHouse()
    {
        DubRetainerResult result = _rig.DubRetainer.Execute("lord", "esquire", 100f);

        Assert.Equal(DubRetainerResult.Dubbed, result);
        Assert.Equal(0, _rig.Favour.FavourWith("esquire-head", "lord"));
    }

    [Fact]
    public void Execute_LeavesTheIndentureAndItsFeeAsTheyWere_UntilTheFeesAreReRated()
    {
        _rig.DubRetainer.Execute("lord", "esquire", 100f);

        Assert.Equal(new Indenture("esquire", "lord", 2000, 0f), _rig.Indentures.FindByRetainer("esquire"));
    }

    [Fact]
    public void Execute_GivesTheNewKnightAKnightsFee_WhenTheFeesAreReRatedAfterwards()
    {
        _rig.DubRetainer.Execute("lord", "esquire", 100f);

        _rig.ReRateFees.Execute();

        Assert.Equal(3500, _rig.Indentures.FindByRetainer("esquire")!.AnnualFee);
    }

    [Theory]
    [InlineData(70f, true)]
    [InlineData(69f, false)]
    public void Execute_CountsAVictoryOfTheLastThirtyDaysOnly(float victoryDay, bool expected)
    {
        _rig.VictoryRoll.Save(new SharedVictory("esquire", "lord", victoryDay));

        DubRetainerResult result = _rig.DubRetainer.Execute("lord", "esquire", 100f);

        Assert.Equal(expected, result == DubRetainerResult.Dubbed);
        Assert.Equal(!expected, result == DubRetainerResult.NoRecentVictory);
    }

    [Fact]
    public void Execute_RefusesAsNoRecentVictory_WhenTheHouseNeverWonAtItsLordsSide()
    {
        _houses.House("green", Dignity.Esquire);
        _houses.Retain("green", "lord", 2000);

        DubRetainerResult result = _rig.DubRetainer.Execute("lord", "green", 100f);

        Assert.Equal(DubRetainerResult.NoRecentVictory, result);
        Assert.Equal(Dignity.Esquire, _rig.StandingLadder.RankOf("green-head"));
        Assert.Null(_rig.GoodLordshipLedger.Find("lord"));
    }

    [Fact]
    public void Execute_RefusesAsNoRecentVictory_WhenTheVictoryWasWonAtAnotherLordsSide()
    {
        _rig.VictoryRoll.Save(new SharedVictory("esquire", "former-lord", 95f));

        DubRetainerResult result = _rig.DubRetainer.Execute("lord", "esquire", 100f);

        Assert.Equal(DubRetainerResult.NoRecentVictory, result);
    }

    [Fact]
    public void Execute_RefusesAsNotRetained_WhenTheHouseWearsAnotherLordsLivery()
    {
        DubRetainerResult result = _rig.DubRetainer.Execute("stranger", "esquire", 100f);

        Assert.Equal(DubRetainerResult.NotRetained, result);
        Assert.Equal(Dignity.Esquire, _rig.StandingLadder.RankOf("esquire-head"));
    }

    [Theory]
    [InlineData(Dignity.Gentleman)]
    [InlineData(Dignity.Knight)]
    [InlineData(Dignity.Baron)]
    public void Execute_RefusesAsNotAnEsquiresHouse_WhenTheHouseIsOfAnotherDegree(Dignity dignity)
    {
        _houses.House("lord", Dignity.Earl);
        _houses.House("other", dignity);
        _houses.Retain("other", "lord");
        _rig.VictoryRoll.Save(new SharedVictory("other", "lord", 95f));

        DubRetainerResult result = _rig.DubRetainer.Execute("lord", "other", 100f);

        Assert.Equal(DubRetainerResult.NotAnEsquiresHouse, result);
        Assert.Empty(_rig.World.Proclamations);
    }

    [Fact]
    public void Execute_RefusesAsLordNotAKnight_WhenTheLordIsHimselfBelowAKnight()
    {
        _houses.House("squire-lord", Dignity.Esquire);
        _houses.Retain("esquire", "squire-lord", 2000);
        _rig.VictoryRoll.Save(new SharedVictory("esquire", "squire-lord", 95f));

        DubRetainerResult result = _rig.DubRetainer.Execute("squire-lord", "esquire", 100f);

        Assert.Equal(DubRetainerResult.LordNotAKnight, result);
    }

    [Fact]
    public void Execute_LetsAKnightDubTheEsquireOfHisLivery()
    {
        _houses.House("knight-lord", Dignity.Knight);
        _houses.Retain("esquire", "knight-lord", 2000);
        _rig.VictoryRoll.Save(new SharedVictory("esquire", "knight-lord", 95f));

        DubRetainerResult result = _rig.DubRetainer.Execute("knight-lord", "esquire", 100f);

        Assert.Equal(DubRetainerResult.Dubbed, result);
    }

    [Fact]
    public void Execute_RefusesASecondDubbing_BecauseTheHouseIsAKnightsNow()
    {
        _rig.DubRetainer.Execute("lord", "esquire", 100f);

        DubRetainerResult result = _rig.DubRetainer.Execute("lord", "esquire", 101f);

        Assert.Equal(DubRetainerResult.NotAnEsquiresHouse, result);
        Assert.Equal(53, _rig.GoodLordship.ScoreOf("lord"));
    }

    [Fact]
    public void Refusal_IsNull_WhenTheLordCouldDubTheHeadOfTheHouse()
    {
        DubRetainerResult? refusal = _rig.DubRetainer.Refusal("lord", "esquire", 100f);

        Assert.Null(refusal);
    }

    [Fact]
    public void Refusal_IsNotAnEsquiresHouse_WhenTheRetainedHouseHasNoHead()
    {
        _rig.World.HeadByClan.Remove("esquire");

        DubRetainerResult? refusal = _rig.DubRetainer.Refusal("lord", "esquire", 100f);

        Assert.Equal(DubRetainerResult.NotAnEsquiresHouse, refusal);
    }

    [Fact]
    public void Execute_DubsNobodyAndJudgesNobody_WhenTheRetainedHouseHasNoHead()
    {
        _rig.World.HeadByClan.Remove("esquire");

        DubRetainerResult result = _rig.DubRetainer.Execute("lord", "esquire", 100f);

        Assert.Equal(DubRetainerResult.NotAnEsquiresHouse, result);
        Assert.Empty(_rig.World.Proclamations);
        Assert.Equal(50, _rig.GoodLordship.ScoreOf("lord"));
    }

    [Fact]
    public void Refusal_IsNull_WhenTheLordsHouseHasNoHeadAndSoReadsAsAKnights()
    {
        _houses.House("headless", Dignity.Esquire);
        _houses.Retain("esquire", "headless", 2000);
        _rig.VictoryRoll.Save(new SharedVictory("esquire", "headless", 95f));
        _rig.World.HeadByClan.Remove("headless");

        DubRetainerResult? refusal = _rig.DubRetainer.Refusal("headless", "esquire", 100f);

        Assert.Null(refusal);
    }

    [Fact]
    public void Execute_KeepsAKnightsRetainerInHisLivery_AfterTheWeeklyReview()
    {
        _houses.House("knight-lord", Dignity.Knight);
        _houses.Retain("esquire", "knight-lord", 2000);
        _rig.VictoryRoll.Save(new SharedVictory("esquire", "knight-lord", 95f));
        _rig.DubRetainer.Execute("knight-lord", "esquire", 100f);

        AffinityReview review = _rig.ReviewAffinities.Execute(null);

        Assert.Empty(review.Outgrown);
        Assert.Equal("knight-lord", _rig.Affinity.LordOf("esquire"));
    }
}

using Xunit;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Service;
using Bannerlord.Affinities.Domain.Standing;
using Bannerlord.Affinities.Tests.Fakes;

namespace Bannerlord.Affinities.Tests.StandingTests;

public class DubKnightUseCaseTests
{
    [Fact]
    public void Execute_ReturnsDubbed_WhenAnEsquireHasEnoughFavourAndARecentVictory()
    {
        Rig rig = ReadyEsquire(60);

        DubbingResult result = rig.DubKnight.Execute("hero", "lord", 100f);

        Assert.Equal(DubbingResult.Dubbed, result);
    }

    [Fact]
    public void Execute_RaisesToKnightAndProclaimsIt_WhenDubbed()
    {
        Rig rig = ReadyEsquire(60);

        rig.DubKnight.Execute("hero", "lord", 100f);

        Assert.Equal(Dignity.Knight, rig.StandingLadder.RankOf("hero"));
        Assert.Equal(100f, rig.Standings.Find("hero")!.SinceDay);
        Assert.Equal(("hero", Dignity.Esquire, Dignity.Knight), Assert.Single(rig.World.Proclamations));
    }

    [Fact]
    public void Execute_SpendsTwentyFavour_WhenDubbed()
    {
        Rig rig = ReadyEsquire(60);

        rig.DubKnight.Execute("hero", "lord", 100f);

        Assert.Equal(40, rig.Favour.FavourWith("hero", "lord"));
    }

    [Fact]
    public void Execute_ReturnsDubbed_WhenFavourIsExactlyTheThreshold()
    {
        Rig rig = ReadyEsquire(40);

        DubbingResult result = rig.DubKnight.Execute("hero", "lord", 100f);

        Assert.Equal(DubbingResult.Dubbed, result);
        Assert.Equal(20, rig.Favour.FavourWith("hero", "lord"));
    }

    [Fact]
    public void Execute_ReturnsFavourTooLow_WhenFavourIsOneBelowTheThreshold()
    {
        Rig rig = ReadyEsquire(39);

        DubbingResult result = rig.DubKnight.Execute("hero", "lord", 100f);

        Assert.Equal(DubbingResult.FavourTooLow, result);
        Assert.Equal(39, rig.Favour.FavourWith("hero", "lord"));
        Assert.Equal(Dignity.Esquire, rig.StandingLadder.RankOf("hero"));
        Assert.Empty(rig.World.Proclamations);
    }

    [Fact]
    public void Execute_ReturnsFavourTooLow_WhenTheFavourIsWithAnotherLord()
    {
        Rig rig = ReadyEsquire(60);
        rig.Favour.Set("hero", "lord", 10);
        rig.Favour.Set("hero", "other", 90);

        DubbingResult result = rig.DubKnight.Execute("hero", "lord", 100f);

        Assert.Equal(DubbingResult.FavourTooLow, result);
    }

    [Fact]
    public void Execute_ReturnsDubbed_WhenTheVictoryWasExactlyThirtyDaysAgo()
    {
        Rig rig = ReadyEsquire(60, victoryDay: 70f);

        DubbingResult result = rig.DubKnight.Execute("hero", "lord", 100f);

        Assert.Equal(DubbingResult.Dubbed, result);
    }

    [Fact]
    public void Execute_ReturnsNoRecentVictory_WhenTheVictoryWasThirtyOneDaysAgo()
    {
        Rig rig = ReadyEsquire(60, victoryDay: 69f);

        DubbingResult result = rig.DubKnight.Execute("hero", "lord", 100f);

        Assert.Equal(DubbingResult.NoRecentVictory, result);
        Assert.Equal(60, rig.Favour.FavourWith("hero", "lord"));
        Assert.Equal(Dignity.Esquire, rig.StandingLadder.RankOf("hero"));
        Assert.Empty(rig.World.Proclamations);
    }

    [Fact]
    public void Execute_ReturnsDubbed_WhenTheVictoryWasWonTheSameDay()
    {
        Rig rig = ReadyEsquire(60, victoryDay: 100f);

        DubbingResult result = rig.DubKnight.Execute("hero", "lord", 100f);

        Assert.Equal(DubbingResult.Dubbed, result);
    }

    [Fact]
    public void Execute_ReturnsDubbed_WhenAnOldVictoryIsFollowedByARecentOne()
    {
        Rig rig = ReadyEsquire(60, victoryDay: 10f);
        rig.DeedLog.Record(new Deed("hero", "lord", DeedKind.BattleWon, 95f));

        DubbingResult result = rig.DubKnight.Execute("hero", "lord", 100f);

        Assert.Equal(DubbingResult.Dubbed, result);
    }

    [Fact]
    public void Execute_ReturnsNoRecentVictory_WhenTheVictoryWasWonAtAnotherLordsSide()
    {
        Rig rig = ReadyEsquire(60, victoryDay: null);
        rig.DeedLog.Record(new Deed("hero", "other", DeedKind.BattleWon, 99f));

        DubbingResult result = rig.DubKnight.Execute("hero", "lord", 100f);

        Assert.Equal(DubbingResult.NoRecentVictory, result);
    }

    [Theory]
    [InlineData(DeedKind.BattleLost)]
    [InlineData(DeedKind.TournamentWon)]
    [InlineData(DeedKind.WeekOfService)]
    [InlineData(DeedKind.OfficeServed)]
    [InlineData(DeedKind.SkirmishWon)]
    [InlineData(DeedKind.PeaceKept)]
    public void Execute_ReturnsNoRecentVictory_WhenTheRecentDeedIsNotAVictory(DeedKind kind)
    {
        Rig rig = ReadyEsquire(60, victoryDay: null);
        rig.DeedLog.Record(new Deed("hero", "lord", kind, 99f));

        DubbingResult result = rig.DubKnight.Execute("hero", "lord", 100f);

        Assert.Equal(DubbingResult.NoRecentVictory, result);
    }

    [Fact]
    public void Execute_ReturnsNoRecentVictory_WhenTheHeroHasNoDeeds()
    {
        Rig rig = ReadyEsquire(60, victoryDay: null);

        DubbingResult result = rig.DubKnight.Execute("hero", "lord", 100f);

        Assert.Equal(DubbingResult.NoRecentVictory, result);
    }

    [Fact]
    public void Execute_ReturnsNoRecentVictory_WhenAnotherHeroWonTheBattle()
    {
        Rig rig = ReadyEsquire(60, victoryDay: null);
        rig.DeedLog.Record(new Deed("rival", "lord", DeedKind.BattleWon, 99f));

        DubbingResult result = rig.DubKnight.Execute("hero", "lord", 100f);

        Assert.Equal(DubbingResult.NoRecentVictory, result);
    }

    [Theory]
    [InlineData(Dignity.Commoner)]
    [InlineData(Dignity.Gentleman)]
    [InlineData(Dignity.Knight)]
    [InlineData(Dignity.Baron)]
    public void Execute_ReturnsNotAnEsquire_WhenTheHeroIsAnyOtherRank(Dignity rank)
    {
        Rig rig = ReadyEsquire(60);
        rig.StandingLadder.Place("hero", rank, 1f);

        DubbingResult result = rig.DubKnight.Execute("hero", "lord", 100f);

        Assert.Equal(DubbingResult.NotAnEsquire, result);
        Assert.Equal(rank, rig.StandingLadder.RankOf("hero"));
        Assert.Equal(60, rig.Favour.FavourWith("hero", "lord"));
        Assert.Empty(rig.World.Proclamations);
    }

    [Fact]
    public void Execute_ReturnsNotAnEsquire_WhenTheHeroIsACommonerWithNoFavourAndNoDeeds()
    {
        var rig = new Rig();

        DubbingResult result = rig.DubKnight.Execute("hero", "lord", 100f);

        Assert.Equal(DubbingResult.NotAnEsquire, result);
    }

    [Fact]
    public void Execute_ReturnsFavourTooLow_WhenFavourAndVictoryAreBothMissing()
    {
        Rig rig = ReadyEsquire(10, victoryDay: null);

        DubbingResult result = rig.DubKnight.Execute("hero", "lord", 100f);

        Assert.Equal(DubbingResult.FavourTooLow, result);
    }

    [Fact]
    public void Execute_ReturnsDubbed_WhenASkirmishFollowsABattleWonWithinTheWindow()
    {
        Rig rig = ReadyEsquire(60, victoryDay: 90f);
        rig.DeedLog.Record(new Deed("hero", "lord", DeedKind.SkirmishWon, 99f));

        DubbingResult result = rig.DubKnight.Execute("hero", "lord", 100f);

        Assert.Equal(DubbingResult.Dubbed, result);
    }

    [Fact]
    public void Refusal_IsNull_WhenTheLordWouldDubTheEsquire()
    {
        Rig rig = ReadyEsquire(60);

        DubbingResult? refusal = rig.DubKnight.Refusal("hero", "lord", 100f);

        Assert.Null(refusal);
    }

    [Fact]
    public void Refusal_SpendsNoFavourAndRaisesNobody_WhenTheLordWouldDubTheEsquire()
    {
        Rig rig = ReadyEsquire(60);

        rig.DubKnight.Refusal("hero", "lord", 100f);

        Assert.Equal(60, rig.Favour.FavourWith("hero", "lord"));
        Assert.Equal(Dignity.Esquire, rig.StandingLadder.RankOf("hero"));
    }

    [Fact]
    public void Refusal_IsNoRecentVictory_WhenTheOnlyRecentWinWasASkirmish()
    {
        Rig rig = ReadyEsquire(60, victoryDay: null);
        rig.DeedLog.Record(new Deed("hero", "lord", DeedKind.SkirmishWon, 99f));

        DubbingResult? refusal = rig.DubKnight.Refusal("hero", "lord", 100f);

        Assert.Equal(DubbingResult.NoRecentVictory, refusal);
    }

    [Fact]
    public void Refusal_IsFavourTooLow_WhenTheEsquireLacksTheFavour()
    {
        Rig rig = ReadyEsquire(39);

        DubbingResult? refusal = rig.DubKnight.Refusal("hero", "lord", 100f);

        Assert.Equal(DubbingResult.FavourTooLow, refusal);
    }

    [Fact]
    public void Refusal_IsNotAnEsquire_WhenTheHeroIsAGentleman()
    {
        Rig rig = ReadyEsquire(60);
        rig.StandingLadder.Place("hero", Dignity.Gentleman, 1f);

        DubbingResult? refusal = rig.DubKnight.Refusal("hero", "lord", 100f);

        Assert.Equal(DubbingResult.NotAnEsquire, refusal);
    }

    [Theory]
    [InlineData(Dignity.Commoner)]
    [InlineData(Dignity.Gentleman)]
    [InlineData(Dignity.Esquire)]
    public void Execute_RefusesWithLordNotAKnight_WhenTheLordsHouseIsBelowAKnights(Dignity lordRank)
    {
        Rig rig = ReadyEsquire(60);
        LordOfRank(rig, lordRank);

        DubbingResult result = rig.DubKnight.Execute("hero", "lord", 100f);

        Assert.Equal(DubbingResult.LordNotAKnight, result);
        Assert.Equal(Dignity.Esquire, rig.StandingLadder.RankOf("hero"));
    }

    [Fact]
    public void Execute_SpendsNoFavour_WhenTheLordIsNoKnight()
    {
        Rig rig = ReadyEsquire(60);
        LordOfRank(rig, Dignity.Esquire);

        rig.DubKnight.Execute("hero", "lord", 100f);

        Assert.Equal(60, rig.Favour.FavourWith("hero", "lord"));
    }

    [Theory]
    [InlineData(Dignity.Knight)]
    [InlineData(Dignity.Baron)]
    public void Execute_Dubs_WhenTheLordsHouseIsAKnightsOrGreater(Dignity lordRank)
    {
        Rig rig = ReadyEsquire(60);
        LordOfRank(rig, lordRank);

        DubbingResult result = rig.DubKnight.Execute("hero", "lord", 100f);

        Assert.Equal(DubbingResult.Dubbed, result);
    }

    [Fact]
    public void Refusal_IsNotAnEsquire_BeforeLordNotAKnight()
    {
        Rig rig = ReadyEsquire(60);
        rig.StandingLadder.Place("hero", Dignity.Gentleman, 1f);
        LordOfRank(rig, Dignity.Esquire);

        DubbingResult? refusal = rig.DubKnight.Refusal("hero", "lord", 100f);

        Assert.Equal(DubbingResult.NotAnEsquire, refusal);
    }

    [Fact]
    public void Refusal_IsLordNotAKnight_BeforeFavourTooLow()
    {
        Rig rig = ReadyEsquire(0);
        LordOfRank(rig, Dignity.Esquire);

        DubbingResult? refusal = rig.DubKnight.Refusal("hero", "lord", 100f);

        Assert.Equal(DubbingResult.LordNotAKnight, refusal);
    }

    [Theory]
    [InlineData(Dignity.Esquire, false)]
    [InlineData(Dignity.Knight, true)]
    public void MakesKnights_IsTrueOnlyForAKnightsHouseOrGreater(Dignity lordRank, bool expected)
    {
        var rig = new Rig();
        LordOfRank(rig, lordRank);

        Assert.Equal(expected, rig.DubKnight.MakesKnights("lord"));
    }

    [Fact]
    public void Execute_RemembersTheFavourSpentOnTheDubbing()
    {
        Rig rig = ReadyEsquire(60);

        rig.DubKnight.Execute("hero", "lord", 100f);

        Assert.Equal(
            new FavourChange("hero", "lord", 60, 40, FavourCause.Knighthood, null, 100f),
            Assert.Single(rig.FavourHistory.Changes));
    }

    private static void LordOfRank(Rig rig, Dignity rank)
    {
        rig.World.AddHouse("lord", "lord-head");

        if (rank >= Dignity.Baron)
        {
            rig.World.PeerageByClan["lord"] = rank;
        }
        else
        {
            rig.StandingLadder.Place("lord-head", rank, 0f);
        }
    }

    private static Rig ReadyEsquire(int favour, float? victoryDay = 90f)
    {
        var rig = new Rig();
        rig.StandingLadder.Place("hero", Dignity.Esquire, 1f);
        rig.Favour.Set("hero", "lord", favour);

        if (victoryDay is not null)
        {
            rig.DeedLog.Record(new Deed("hero", "lord", DeedKind.BattleWon, victoryDay.Value));
        }

        return rig;
    }
}

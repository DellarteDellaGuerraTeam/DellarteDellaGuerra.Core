using Xunit;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Estates;
using Bannerlord.Affinities.Domain.Standing;
using Bannerlord.Affinities.Tests.Fakes;

namespace Bannerlord.Affinities.Tests.StandingTests;

public class DistraintUseCaseTests
{
    [Theory]
    [InlineData(Dignity.Gentleman)]
    [InlineData(Dignity.Esquire)]
    public void IsDue_ReturnsTrue_WhenAGentlemanOrEsquireHasEnoughIncome(Dignity rank)
    {
        Rig rig = Landed(rank, 12000);

        bool due = rig.Distraint.IsDue("hero", "house", 10f);

        Assert.True(due);
    }

    [Fact]
    public void IsDue_ReturnsFalse_WhenIncomeIsOneBelowTheThreshold()
    {
        Rig rig = Landed(Dignity.Esquire, 11999);

        bool due = rig.Distraint.IsDue("hero", "house", 10f);

        Assert.False(due);
    }

    [Fact]
    public void IsDue_ReturnsTrue_WhenIncomeIsOneAboveTheThreshold()
    {
        Rig rig = Landed(Dignity.Esquire, 12001);

        bool due = rig.Distraint.IsDue("hero", "house", 10f);

        Assert.True(due);
    }

    [Fact]
    public void IsDue_AddsUpTheRentOfAllManorsHeld_WhenTheHouseHoldsSeveral()
    {
        Rig rig = Landed(Dignity.Esquire, 6000);
        rig.Manors.Save(new Manor("manor-2", "Second", "village-2", "house", 6000, false));

        bool due = rig.Distraint.IsDue("hero", "house", 10f);

        Assert.True(due);
    }

    [Fact]
    public void IsDue_ReturnsFalse_WhenTheRichManorIsHeldByAnotherHouse()
    {
        Rig rig = Landed(Dignity.Esquire, 0);
        rig.Manors.Save(new Manor("manor-2", "Second", "village-2", "other", 20000, false));

        bool due = rig.Distraint.IsDue("hero", "house", 10f);

        Assert.False(due);
    }

    [Fact]
    public void IsDue_ReturnsFalse_WhenTheRichManorIsInWardship()
    {
        Rig rig = Landed(Dignity.Esquire, 0);
        rig.Manors.Save(new Manor("manor-2", "Second", "village-2", "house", 20000, false, Status: ManorStatus.InWardship));

        bool due = rig.Distraint.IsDue("hero", "house", 10f);

        Assert.False(due);
    }

    [Theory]
    [InlineData(Dignity.Commoner)]
    [InlineData(Dignity.Knight)]
    [InlineData(Dignity.Baron)]
    public void IsDue_ReturnsFalse_WhenTheHeroIsNeitherGentlemanNorEsquire(Dignity rank)
    {
        Rig rig = Landed(rank, 50000);

        bool due = rig.Distraint.IsDue("hero", "house", 10f);

        Assert.False(due);
    }

    [Fact]
    public void IsDue_ReturnsFalse_WhenTheFineStillHoldsOneDayBeforeItEnds()
    {
        Rig rig = Landed(Dignity.Esquire, 12000);
        rig.Standings.Save(rig.Standings.Find("hero")! with { DistraintFinedUntilDay = 94f });

        bool due = rig.Distraint.IsDue("hero", "house", 93f);

        Assert.False(due);
    }

    [Fact]
    public void IsDue_ReturnsTrue_WhenTheFineEndsToday()
    {
        Rig rig = Landed(Dignity.Esquire, 12000);
        rig.Standings.Save(rig.Standings.Find("hero")! with { DistraintFinedUntilDay = 94f });

        bool due = rig.Distraint.IsDue("hero", "house", 94f);

        Assert.True(due);
    }

    [Fact]
    public void TakeKnighthood_ReturnsKnightedAndTakesTheFee_WhenGoldIsExactlyTheFee()
    {
        Rig rig = Landed(Dignity.Esquire, 12000);
        rig.World.Gold["hero"] = 30000;

        DistraintResult result = rig.Distraint.TakeKnighthood("hero", "house", 10f);

        Assert.Equal(DistraintResult.Knighted, result);
        Assert.Equal(0, rig.World.GoldOf("hero"));
    }

    [Fact]
    public void TakeKnighthood_RaisesToKnightAndProclaimsIt_WhenKnighted()
    {
        Rig rig = Landed(Dignity.Gentleman, 12000);
        rig.World.Gold["hero"] = 31000;

        rig.Distraint.TakeKnighthood("hero", "house", 10f);

        Assert.Equal(Dignity.Knight, rig.StandingLadder.RankOf("hero"));
        Assert.Equal(1000, rig.World.GoldOf("hero"));
        Assert.Equal(("hero", Dignity.Gentleman, Dignity.Knight), Assert.Single(rig.World.Proclamations));
    }

    [Fact]
    public void TakeKnighthood_ReturnsCannotAfford_WhenGoldIsOneBelowTheFee()
    {
        Rig rig = Landed(Dignity.Esquire, 12000);
        rig.World.Gold["hero"] = 29999;

        DistraintResult result = rig.Distraint.TakeKnighthood("hero", "house", 10f);

        Assert.Equal(DistraintResult.CannotAfford, result);
        Assert.Equal(29999, rig.World.GoldOf("hero"));
        Assert.Equal(Dignity.Esquire, rig.StandingLadder.RankOf("hero"));
        Assert.Empty(rig.World.Proclamations);
    }

    [Fact]
    public void TakeKnighthood_ReturnsNotDue_WhenIncomeIsBelowTheThreshold()
    {
        Rig rig = Landed(Dignity.Esquire, 11999);
        rig.World.Gold["hero"] = 90000;

        DistraintResult result = rig.Distraint.TakeKnighthood("hero", "house", 10f);

        Assert.Equal(DistraintResult.NotDue, result);
        Assert.Equal(90000, rig.World.GoldOf("hero"));
        Assert.Equal(Dignity.Esquire, rig.StandingLadder.RankOf("hero"));
    }

    [Fact]
    public void TakeKnighthood_ReturnsNotDue_WhenTheHeroIsAlreadyAKnight()
    {
        Rig rig = Landed(Dignity.Knight, 50000);
        rig.World.Gold["hero"] = 90000;

        DistraintResult result = rig.Distraint.TakeKnighthood("hero", "house", 10f);

        Assert.Equal(DistraintResult.NotDue, result);
        Assert.Equal(90000, rig.World.GoldOf("hero"));
    }

    [Fact]
    public void PayFine_ReturnsFinedAndTakesTheFine_WhenGoldIsExactlyTheFine()
    {
        Rig rig = Landed(Dignity.Esquire, 12000);
        rig.World.Gold["hero"] = 15000;

        DistraintResult result = rig.Distraint.PayFine("hero", "house", 10f);

        Assert.Equal(DistraintResult.Fined, result);
        Assert.Equal(0, rig.World.GoldOf("hero"));
    }

    [Fact]
    public void PayFine_KeepsTheRankAndSilencesTheQuestionUntilAYearLater_WhenFined()
    {
        Rig rig = Landed(Dignity.Esquire, 12000);
        rig.World.Gold["hero"] = 15500;

        rig.Distraint.PayFine("hero", "house", 10f);

        Assert.Equal(94f, rig.Standings.Find("hero")!.DistraintFinedUntilDay);
        Assert.Equal(Dignity.Esquire, rig.StandingLadder.RankOf("hero"));
        Assert.Equal(500, rig.World.GoldOf("hero"));
        Assert.Empty(rig.World.Proclamations);
    }

    [Fact]
    public void PayFine_MakesTheQuestionDueAgainExactlyOneYearLater_WhenFined()
    {
        Rig rig = Landed(Dignity.Esquire, 12000);
        rig.World.Gold["hero"] = 15000;
        rig.Distraint.PayFine("hero", "house", 10f);

        bool dueAfter83Days = rig.Distraint.IsDue("hero", "house", 93f);
        bool dueAfter84Days = rig.Distraint.IsDue("hero", "house", 94f);

        Assert.False(dueAfter83Days);
        Assert.True(dueAfter84Days);
    }

    [Fact]
    public void PayFine_ReturnsNotDue_WhenTheFineAlreadyHolds()
    {
        Rig rig = Landed(Dignity.Esquire, 12000);
        rig.World.Gold["hero"] = 30000;
        rig.Distraint.PayFine("hero", "house", 10f);

        DistraintResult result = rig.Distraint.PayFine("hero", "house", 50f);

        Assert.Equal(DistraintResult.NotDue, result);
        Assert.Equal(15000, rig.World.GoldOf("hero"));
    }

    [Fact]
    public void TakeKnighthood_ReturnsNotDue_WhenTheFineAlreadyHolds()
    {
        Rig rig = Landed(Dignity.Esquire, 12000);
        rig.World.Gold["hero"] = 50000;
        rig.Distraint.PayFine("hero", "house", 10f);

        DistraintResult result = rig.Distraint.TakeKnighthood("hero", "house", 50f);

        Assert.Equal(DistraintResult.NotDue, result);
        Assert.Equal(Dignity.Esquire, rig.StandingLadder.RankOf("hero"));
        Assert.Equal(35000, rig.World.GoldOf("hero"));
    }

    [Fact]
    public void PayFine_ReturnsCannotAfford_WhenGoldIsOneBelowTheFine()
    {
        Rig rig = Landed(Dignity.Esquire, 12000);
        rig.World.Gold["hero"] = 14999;

        DistraintResult result = rig.Distraint.PayFine("hero", "house", 10f);

        Assert.Equal(DistraintResult.CannotAfford, result);
        Assert.Equal(14999, rig.World.GoldOf("hero"));
        Assert.Null(rig.Standings.Find("hero")!.DistraintFinedUntilDay);
    }

    [Fact]
    public void PayFine_ReturnsNotDue_WhenIncomeIsBelowTheThreshold()
    {
        Rig rig = Landed(Dignity.Gentleman, 11999);
        rig.World.Gold["hero"] = 90000;

        DistraintResult result = rig.Distraint.PayFine("hero", "house", 10f);

        Assert.Equal(DistraintResult.NotDue, result);
        Assert.Equal(90000, rig.World.GoldOf("hero"));
    }

    [Fact]
    public void PayFine_ReturnsNotDue_WhenTheHeroIsACommoner()
    {
        var rig = new Rig();
        rig.World.AddHouse("house", "hero", 90000);
        rig.Manors.Save(new Manor("manor-1", "First", "village-1", "house", 20000, false));

        DistraintResult result = rig.Distraint.PayFine("hero", "house", 10f);

        Assert.Equal(DistraintResult.NotDue, result);
        Assert.Equal(90000, rig.World.GoldOf("hero"));
    }

    private static Rig Landed(Dignity rank, int annualRent)
    {
        var rig = new Rig();
        rig.World.AddHouse("house", "hero");
        rig.StandingLadder.Place("hero", rank, 1f);
        rig.Manors.Save(new Manor("manor-1", "First", "village-1", "house", annualRent, false));

        return rig;
    }
}

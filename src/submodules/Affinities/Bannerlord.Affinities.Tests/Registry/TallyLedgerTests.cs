using Bannerlord.Affinities.Registry;
using Xunit;

namespace Bannerlord.Affinities.Tests.RegistryTests;

/// <summary>The four ledgers kept as plain tallies: favour, service days, good lordship and see treasuries.</summary>
public class TallyLedgerTests
{
    private readonly SaveLine _saveLine = new();

    [Fact]
    public void FavourLedger_ReturnsZero_ForAPairNeverSet()
    {
        var ledger = new FavourLedger(_saveLine);

        Assert.Equal(0, ledger.FavourWith("hero", "patron"));
        Assert.Empty(ledger.PatronsOf("hero"));
    }

    [Fact]
    public void FavourLedger_KeepsFavourPerPatron()
    {
        var ledger = new FavourLedger(_saveLine);
        ledger.Set("hero", "p1", 10);
        ledger.Set("hero", "p2", -4);
        ledger.Set("other", "p1", 99);

        Assert.Equal(10, ledger.FavourWith("hero", "p1"));
        Assert.Equal(-4, ledger.FavourWith("hero", "p2"));
        Assert.Equal(new[] { "p1", "p2" }, ledger.PatronsOf("hero").OrderBy(id => id));
    }

    [Fact]
    public void FavourLedger_Read_ReproducesTheState_AfterWrite()
    {
        var ledger = new FavourLedger(_saveLine);
        ledger.Set("hero", "p1", 10);
        ledger.Set("hero", "p2", -4);

        var restored = new FavourLedger(_saveLine);
        restored.Read(ledger.Write());

        Assert.Equal(10, restored.FavourWith("hero", "p1"));
        Assert.Equal(-4, restored.FavourWith("hero", "p2"));
    }

    [Fact]
    public void FavourLedger_Read_ClearsThePreviousState_WhenTheListIsEmpty()
    {
        var ledger = new FavourLedger(_saveLine);
        ledger.Set("hero", "p1", 10);

        ledger.Read(new List<string>());

        Assert.Equal(0, ledger.FavourWith("hero", "p1"));
        Assert.Empty(ledger.PatronsOf("hero"));
    }

    [Fact]
    public void FavourLedger_Read_SkipsMalformedLinesAndKeepsTheValidOnes()
    {
        var ledger = new FavourLedger(_saveLine);

        ledger.Read(new List<string> { "hero|p1|5", "hero|p2", "junk", "hero|p3|7" });

        Assert.Equal(5, ledger.FavourWith("hero", "p1"));
        Assert.Equal(0, ledger.FavourWith("hero", "p2"));
        Assert.Equal(7, ledger.FavourWith("hero", "p3"));
    }

    [Fact]
    public void ServiceRoll_CountsOneDayPerCall_ForEachHouse()
    {
        var roll = new ServiceRoll(_saveLine);

        roll.AddDay("hero", "house");
        roll.AddDay("hero", "house");
        roll.AddDay("hero", "other");

        Assert.Equal(2, roll.DaysServed("hero", "house"));
        Assert.Equal(1, roll.DaysServed("hero", "other"));
        Assert.Equal(0, roll.DaysServed("stranger", "house"));
    }

    [Fact]
    public void ServiceRoll_TotalsTheDaysOfAHeroOverEveryHouse()
    {
        var roll = new ServiceRoll(_saveLine);

        roll.AddDay("hero", "house");
        roll.AddDay("hero", "house");
        roll.AddDay("hero", "other");
        roll.AddDay("fellow", "house");

        Assert.Equal(3, roll.TotalDaysServed("hero"));
        Assert.Equal(1, roll.TotalDaysServed("fellow"));
        Assert.Equal(0, roll.TotalDaysServed("stranger"));
    }

    [Fact]
    public void ServiceRoll_Read_KeepsTheTotalOfAHero_AfterWrite()
    {
        var roll = new ServiceRoll(_saveLine);
        roll.AddDay("hero", "house");
        roll.AddDay("hero", "other");

        var restored = new ServiceRoll(_saveLine);
        restored.Read(roll.Write());

        Assert.Equal(2, restored.TotalDaysServed("hero"));
    }

    [Fact]
    public void ServiceRoll_Read_ReproducesTheState_AfterWrite()
    {
        var roll = new ServiceRoll(_saveLine);
        roll.AddDay("hero", "house");
        roll.AddDay("hero", "house");

        var restored = new ServiceRoll(_saveLine);
        restored.Read(roll.Write());

        Assert.Equal(2, restored.DaysServed("hero", "house"));
    }

    [Fact]
    public void ServiceRoll_Read_ClearsThePreviousState_WhenTheListIsEmpty()
    {
        var roll = new ServiceRoll(_saveLine);
        roll.AddDay("hero", "house");

        roll.Read(new List<string>());

        Assert.Equal(0, roll.DaysServed("hero", "house"));
    }

    [Fact]
    public void ServiceRoll_Read_SkipsMalformedLinesAndKeepsTheValidOnes()
    {
        var roll = new ServiceRoll(_saveLine);

        roll.Read(new List<string> { "hero|a|3", "hero", "hero|b|4" });

        Assert.Equal(3, roll.DaysServed("hero", "a"));
        Assert.Equal(4, roll.DaysServed("hero", "b"));
    }

    [Fact]
    public void GoodLordshipLedger_ReturnsNull_ForALordNeverJudged()
    {
        var ledger = new GoodLordshipLedger(_saveLine);

        Assert.Null(ledger.Find("lord"));
    }

    [Fact]
    public void GoodLordshipLedger_KeepsTheLatestScore()
    {
        var ledger = new GoodLordshipLedger(_saveLine);
        ledger.Set("lord", 30);

        ledger.Set("lord", 45);

        Assert.Equal(45, ledger.Find("lord"));
    }

    [Fact]
    public void GoodLordshipLedger_Read_ReproducesTheState_AfterWrite()
    {
        var ledger = new GoodLordshipLedger(_saveLine);
        ledger.Set("a", 0);
        ledger.Set("b", 100);

        var restored = new GoodLordshipLedger(_saveLine);
        restored.Read(ledger.Write());

        Assert.Equal(0, restored.Find("a"));
        Assert.Equal(100, restored.Find("b"));
    }

    [Fact]
    public void GoodLordshipLedger_Read_ClearsThePreviousState_WhenTheListIsEmpty()
    {
        var ledger = new GoodLordshipLedger(_saveLine);
        ledger.Set("a", 10);

        ledger.Read(new List<string>());

        Assert.Null(ledger.Find("a"));
    }

    [Fact]
    public void GoodLordshipLedger_Read_SkipsMalformedLinesAndKeepsTheValidOnes()
    {
        var ledger = new GoodLordshipLedger(_saveLine);

        ledger.Read(new List<string> { "a|10", "lonely", "b|20" });

        Assert.Equal(10, ledger.Find("a"));
        Assert.Null(ledger.Find("lonely"));
        Assert.Equal(20, ledger.Find("b"));
    }

    [Fact]
    public void SeeTreasury_StartsEmpty_AndAddsEachDeposit()
    {
        var treasury = new SeeTreasury(_saveLine);

        Assert.Equal(0, treasury.BalanceOf("see"));

        treasury.Deposit("see", 100);
        treasury.Deposit("see", 250);

        Assert.Equal(350, treasury.BalanceOf("see"));
        Assert.Equal(0, treasury.BalanceOf("other"));
    }

    [Fact]
    public void SeeTreasury_Read_ReproducesTheState_AfterWrite()
    {
        var treasury = new SeeTreasury(_saveLine);
        treasury.Deposit("see", 350);
        treasury.Deposit("york", 5);

        var restored = new SeeTreasury(_saveLine);
        restored.Read(treasury.Write());

        Assert.Equal(350, restored.BalanceOf("see"));
        Assert.Equal(5, restored.BalanceOf("york"));
    }

    [Fact]
    public void SeeTreasury_Read_ClearsThePreviousState_WhenTheListIsEmpty()
    {
        var treasury = new SeeTreasury(_saveLine);
        treasury.Deposit("see", 350);

        treasury.Read(new List<string>());

        Assert.Equal(0, treasury.BalanceOf("see"));
    }

    [Fact]
    public void SeeTreasury_Read_SkipsMalformedLinesAndKeepsTheValidOnes()
    {
        var treasury = new SeeTreasury(_saveLine);

        treasury.Read(new List<string> { "a|10", "", "b|20" });

        Assert.Equal(10, treasury.BalanceOf("a"));
        Assert.Equal(20, treasury.BalanceOf("b"));
    }
}

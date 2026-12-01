using Bannerlord.Affinities.Domain.Service;
using Bannerlord.Affinities.Domain.Standing;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.StandingTests;

public class ArmsPriceTests
{
    private readonly Rig _rig = new();
    private readonly ArmsPrice _armsPrice;

    public ArmsPriceTests()
    {
        _armsPrice = new ArmsPrice(_rig.ServiceRoll, _rig.StandingRules);
    }

    [Fact]
    public void Of_IsTheFullPrice_WhenTheHeroNeverServedAsASoldier()
    {
        Assert.Equal(50000, _armsPrice.Of("hero"));
    }

    [Theory]
    [InlineData(1, 49500)]
    [InlineData(45, 27500)]
    [InlineData(89, 5500)]
    public void Of_FallsByFiveHundredForEachDayServed(int days, int expected)
    {
        _rig.ServiceRoll.Set("hero", "house", days);

        Assert.Equal(expected, _armsPrice.Of("hero"));
    }

    [Fact]
    public void Of_IsTheFloor_WhenNinetyDaysBringThePriceExactlyToIt()
    {
        _rig.ServiceRoll.Set("hero", "house", 90);

        Assert.Equal(5000, _armsPrice.Of("hero"));
    }

    [Theory]
    [InlineData(91)]
    [InlineData(1000)]
    public void Of_StaysAtTheFloor_WhenTheHeroServedLonger(int days)
    {
        _rig.ServiceRoll.Set("hero", "house", days);

        Assert.Equal(5000, _armsPrice.Of("hero"));
    }

    [Fact]
    public void Of_IsTheFullPriceForAnotherHero_WhenOnlyHisFellowServed()
    {
        _rig.ServiceRoll.Set("fellow", "house", 40);

        Assert.Equal(50000, _armsPrice.Of("hero"));
    }

    [Theory]
    [InlineData(5, 500)]
    [InlineData(7, 300)]
    [InlineData(9, 300)]
    public void Of_FollowsTheRulesRecord_WhenItsFiguresAreChanged(int days, int expected)
    {
        var rules = new StandingRules(ArmsGrantCost: 1000, ArmsDiscountPerDayServed: 100, ArmsGrantFloor: 300);
        var armsPrice = new ArmsPrice(_rig.ServiceRoll, rules);
        _rig.ServiceRoll.Set("hero", "house", days);

        Assert.Equal(expected, armsPrice.Of("hero"));
    }

    [Fact]
    public void DaysServed_AddsTheDaysUnderEveryLord()
    {
        _rig.ServiceRoll.Set("hero", "house-a", 10);
        _rig.ServiceRoll.Set("hero", "house-b", 5);

        Assert.Equal(15, _armsPrice.DaysServed("hero"));
        Assert.Equal(42500, _armsPrice.Of("hero"));
    }

    [Fact]
    public void DaysServed_KeepsTheDays_WhenTheSoldierTakesHisLeave()
    {
        Serve("lord-a", "house-a", days: 10, fromDay: 0f);

        _rig.Discharge.Execute("hero", 10f);

        Assert.Null(_rig.Enlistments.Find("hero"));
        Assert.Equal(10, _armsPrice.DaysServed("hero"));
        Assert.Equal(45000, _armsPrice.Of("hero"));
    }

    [Fact]
    public void DaysServed_KeepsTheDays_WhenTheSoldierIsStruckOffAsADeserter()
    {
        Serve("lord-a", "house-a", days: 10, fromDay: 0f);
        _rig.World.Attending.Clear();

        EnlistmentDay day = _rig.TickEnlistment.Execute("hero", 30f);

        Assert.Equal(EnlistmentDay.Deserted, day);
        Assert.Equal(10, _armsPrice.DaysServed("hero"));
    }

    [Fact]
    public void DaysServed_CountsNoDay_WhileTheSoldierIsAwayFromHisLord()
    {
        Serve("lord-a", "house-a", days: 10, fromDay: 0f);
        _rig.World.Attending.Clear();

        EnlistmentDay day = _rig.TickEnlistment.Execute("hero", 11f);

        Assert.Equal(EnlistmentDay.Absent, day);
        Assert.Equal(10, _armsPrice.DaysServed("hero"));
    }

    [Fact]
    public void DaysServed_CountsTheDaysUnderBothLords_WhenTheSoldierLeftOneAndEnlistedWithAnother()
    {
        Serve("lord-a", "house-a", days: 10, fromDay: 0f);
        _rig.Discharge.Execute("hero", 10f);

        Serve("lord-b", "house-b", days: 5, fromDay: 20f);

        Assert.Equal(15, _armsPrice.DaysServed("hero"));
        Assert.Equal(42500, _armsPrice.Of("hero"));
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(10, 5000)]
    [InlineData(90, 45000)]
    [InlineData(200, 45000)]
    public void SavedBy_IsWhatTheDaysHaveTakenOffTheFullPrice(int days, int expected)
    {
        _rig.ServiceRoll.Set("hero", "house", days);

        Assert.Equal(expected, _armsPrice.SavedBy("hero"));
    }

    [Fact]
    public void Of_IsTheFullPriceForTheHeir_WhenOnlyTheDeadManServed()
    {
        _rig.World.AddHouse("house", "father");
        _rig.ServiceRoll.Set("father", "lord-house", 40);

        _rig.Succession.Execute("father", "house", "son", 25f, 100f);

        Assert.Equal(0, _armsPrice.DaysServed("son"));
        Assert.Equal(50000, _armsPrice.Of("son"));
    }

    [Fact]
    public void Of_CountsTheHeirsOwnDays_WhenHeServedBeforeHeInherited()
    {
        _rig.World.AddHouse("house", "father");
        _rig.ServiceRoll.Set("father", "lord-house", 40);
        _rig.ServiceRoll.Set("son", "lord-house", 6);

        _rig.Succession.Execute("father", "house", "son", 25f, 100f);

        Assert.Equal(47000, _armsPrice.Of("son"));
    }

    private void Serve(string lordHeroId, string lordClanId, int days, float fromDay)
    {
        _rig.Enlistments.Save(new Enlistment("hero", lordHeroId, lordClanId, fromDay, fromDay, 0));
        _rig.World.Attending.Add(("hero", lordHeroId));

        for (int day = 1; day <= days; day++)
        {
            _rig.TickEnlistment.Execute("hero", fromDay + day);
        }
    }
}

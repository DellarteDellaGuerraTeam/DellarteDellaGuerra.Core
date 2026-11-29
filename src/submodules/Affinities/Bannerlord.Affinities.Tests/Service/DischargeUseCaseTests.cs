using Xunit;
using Bannerlord.Affinities.Domain.Service;
using Bannerlord.Affinities.Tests.Fakes;

namespace Bannerlord.Affinities.Tests.ServiceTests;

public class DischargeUseCaseTests
{
    [Fact]
    public void Execute_ReturnsNotEnlisted_WhenTheHeroServesNobody()
    {
        var rig = new Rig();

        DischargeResult result = rig.Discharge.Execute("hero", 50f);

        Assert.Equal(DischargeResult.NotEnlisted, result);
        Assert.Empty(rig.DeedLog.Deeds);
    }

    [Fact]
    public void Execute_ReturnsHonourableAndRemovesTheEnlistment_WhenTheMinimumTermIsServedExactly()
    {
        Rig rig = Enlisted(daysServed: 21);
        rig.Favour.Set("hero", "lord-house", 30);

        DischargeResult result = rig.Discharge.Execute("hero", 50f);

        Assert.Equal(DischargeResult.Honourable, result);
        Assert.Null(rig.Enlistments.Find("hero"));
    }

    [Fact]
    public void Execute_CostsNoFavour_WhenTheDischargeIsHonourable()
    {
        Rig rig = Enlisted(daysServed: 21);
        rig.Favour.Set("hero", "lord-house", 30);

        rig.Discharge.Execute("hero", 50f);

        Assert.Equal(30, rig.Favour.FavourWith("hero", "lord-house"));
        Assert.Empty(rig.DeedLog.Deeds);
    }

    [Fact]
    public void Execute_ReturnsHonourable_WhenTheTermIsServedOneDayOver()
    {
        Rig rig = Enlisted(daysServed: 22);

        DischargeResult result = rig.Discharge.Execute("hero", 50f);

        Assert.Equal(DischargeResult.Honourable, result);
    }

    [Fact]
    public void Execute_ReturnsEarlyAndRemovesTheEnlistment_WhenTheTermIsOneDayShort()
    {
        Rig rig = Enlisted(daysServed: 20);

        DischargeResult result = rig.Discharge.Execute("hero", 50f);

        Assert.Equal(DischargeResult.Early, result);
        Assert.Null(rig.Enlistments.Find("hero"));
    }

    [Fact]
    public void Execute_RecordsAnEarlyDischargeDeedWithTheLordsHouse_WhenTheDischargeIsEarly()
    {
        Rig rig = Enlisted(daysServed: 5);

        rig.Discharge.Execute("hero", 50f);

        Assert.Equal(
            new Deed("hero", "lord-house", DeedKind.EarlyDischarge, 50f),
            Assert.Single(rig.DeedLog.DeedsOf("hero")));
    }

    [Fact]
    public void Execute_CostsTenFavour_WhenTheDischargeIsEarly()
    {
        Rig rig = Enlisted(daysServed: 5);
        rig.Favour.Set("hero", "lord-house", 30);

        rig.Discharge.Execute("hero", 50f);

        Assert.Equal(20, rig.Favour.FavourWith("hero", "lord-house"));
    }

    [Fact]
    public void Execute_LeavesFavourAtZero_WhenAnEarlyDischargeComesWithLittleFavour()
    {
        Rig rig = Enlisted(daysServed: 5);
        rig.Favour.Set("hero", "lord-house", 4);

        rig.Discharge.Execute("hero", 50f);

        Assert.Equal(0, rig.Favour.FavourWith("hero", "lord-house"));
    }

    [Fact]
    public void Execute_ReturnsEarly_WhenTheHeroHasServedNoDaysAtAll()
    {
        Rig rig = Enlisted(daysServed: 0);

        DischargeResult result = rig.Discharge.Execute("hero", 50f);

        Assert.Equal(DischargeResult.Early, result);
    }

    [Fact]
    public void Execute_ReturnsNotEnlisted_WhenTheHeroIsDischargedTwice()
    {
        Rig rig = Enlisted(daysServed: 5);
        rig.Discharge.Execute("hero", 50f);

        DischargeResult result = rig.Discharge.Execute("hero", 51f);

        Assert.Equal(DischargeResult.NotEnlisted, result);
        Assert.Single(rig.DeedLog.Deeds);
    }

    [Fact]
    public void Execute_ReturnsReleasedAndRemovesTheEnlistment_WhenTheTermIsShortAndTheLordKeepsNoCompany()
    {
        Rig rig = Enlisted(daysServed: 5);
        rig.World.LordsWithoutCompany.Add("lord");

        DischargeResult result = rig.Discharge.Execute("hero", 50f);

        Assert.Equal(DischargeResult.Released, result);
        Assert.Null(rig.Enlistments.Find("hero"));
    }

    [Fact]
    public void Execute_CostsNoFavourAndRecordsNoDeed_WhenTheSoldierIsReleased()
    {
        Rig rig = Enlisted(daysServed: 5);
        rig.World.LordsWithoutCompany.Add("lord");
        rig.Favour.Set("hero", "lord-house", 30);

        rig.Discharge.Execute("hero", 50f);

        Assert.Equal(30, rig.Favour.FavourWith("hero", "lord-house"));
        Assert.Empty(rig.DeedLog.Deeds);
    }

    [Fact]
    public void Execute_ReturnsHonourable_WhenTheTermIsServedAndTheLordKeepsNoCompany()
    {
        Rig rig = Enlisted(daysServed: 21);
        rig.World.LordsWithoutCompany.Add("lord");

        DischargeResult result = rig.Discharge.Execute("hero", 50f);

        Assert.Equal(DischargeResult.Honourable, result);
        Assert.Empty(rig.DeedLog.Deeds);
    }

    [Fact]
    public void Execute_ReturnsEarlyAndRecordsTheDeed_WhenAnotherLordKeepsNoCompanyButTheSoldiersLordDoes()
    {
        Rig rig = Enlisted(daysServed: 5);
        rig.World.LordsWithoutCompany.Add("other-lord");

        DischargeResult result = rig.Discharge.Execute("hero", 50f);

        Assert.Equal(DischargeResult.Early, result);
        Assert.Equal(DeedKind.EarlyDischarge, Assert.Single(rig.DeedLog.Deeds).Kind);
    }

    private static Rig Enlisted(int daysServed)
    {
        var rig = new Rig();
        rig.Enlistments.Save(new Enlistment("hero", "lord", "lord-house", 1f, 1f, daysServed));

        return rig;
    }
}

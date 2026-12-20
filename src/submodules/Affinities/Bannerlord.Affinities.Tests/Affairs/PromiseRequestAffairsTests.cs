using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Patronage;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.AffairsTests;

public class PromiseRequestAffairsTests
{
    private readonly PromiseRequestAffairs _promiseRequestAffairs;

    public PromiseRequestAffairsTests()
    {
        var rig = new Rig();
        var parts = new AffairsParts(rig);
        _promiseRequestAffairs = new PromiseRequestAffairs(
            parts.CampaignLookup, rig.FeudBaronies, rig.World, rig.Promises, rig.MakePromise, rig.PatronageRules,
            parts.Names, rig.TalkOfTheShire);
    }

    [Fact]
    public void PromiseRefusal_NamesTheEnemyWhoseLandsLieInAnotherRealm()
    {
        Assert.Equal(
            "courtenay's lands lie in another realm, and no barony there could be held of him.",
            _promiseRequestAffairs.PromiseRefusal(PromiseResult.OutsideHisRealm, "courtenay"));
    }

    [Fact]
    public void PromiseRefusal_SaysHisEnemiesHoldOnlyTheLandsTheirHousesAreNamedFor_WhenEveryEnemyDoes()
    {
        Assert.Equal(
            "His enemies hold only the lands their houses are named for, and those are not his to promise.",
            _promiseRequestAffairs.PromiseRefusal(PromiseResult.OnlyHouseTitle, "clifford", everyEnemyHoldsOnlyHouseTitle: true));
    }

    [Fact]
    public void PromiseRefusal_NamesTheHouse_WhenOnlyOneOfSeveralEnemiesHoldsOnlyItsHouseTitle()
    {
        Assert.Equal(
            "clifford holds only the lands the house is named for, and those are not his to promise.",
            _promiseRequestAffairs.PromiseRefusal(PromiseResult.OnlyHouseTitle, "clifford", everyEnemyHoldsOnlyHouseTitle: false));
    }

    [Fact]
    public void PromiseRefusal_KeepsTheOldLine_WhenTheEnemyHoldsNoBaronyAtAll()
    {
        Assert.Equal(
            "His enemy holds no barony he could give you.",
            _promiseRequestAffairs.PromiseRefusal(PromiseResult.NothingToPromise, "clifford"));
    }
}

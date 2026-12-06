using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Patronage;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.AffairsTests;

public class PatronageAffairsTests
{
    private readonly PatronageAffairs _patronageAffairs;

    public PatronageAffairsTests()
    {
        var rig = new Rig();
        var parts = new AffairsParts(rig);
        _patronageAffairs = new PatronageAffairs(
            parts.CampaignLookup, rig.FeudBaronies, rig.World, rig.Promises, rig.Affinity, rig.SeekIndenture,
            rig.BreakIndenture, rig.DubKnight, rig.PetitionManor, rig.MakePromise, rig.PatronageRules, rig.StandingRules,
            parts.DistraintOfficers, parts.Names);
    }

    [Fact]
    public void PromiseRefusal_NamesTheEnemyWhoseLandsLieInAnotherRealm()
    {
        Assert.Equal(
            "courtenay's lands lie in another realm, and no barony there could be held of him.",
            _patronageAffairs.PromiseRefusal(PromiseResult.OutsideHisRealm, "courtenay"));
    }

    [Fact]
    public void PromiseRefusal_SaysHisEnemiesHoldOnlyTheLandsTheirHousesAreNamedFor_WhenEveryEnemyDoes()
    {
        Assert.Equal(
            "His enemies hold only the lands their houses are named for, and those are not his to promise.",
            _patronageAffairs.PromiseRefusal(PromiseResult.OnlyHouseTitle, "clifford", everyEnemyHoldsOnlyHouseTitle: true));
    }

    [Fact]
    public void PromiseRefusal_NamesTheHouse_WhenOnlyOneOfSeveralEnemiesHoldsOnlyItsHouseTitle()
    {
        Assert.Equal(
            "clifford holds only the lands the house is named for, and those are not his to promise.",
            _patronageAffairs.PromiseRefusal(PromiseResult.OnlyHouseTitle, "clifford", everyEnemyHoldsOnlyHouseTitle: false));
    }

    [Fact]
    public void ManorAnswer_TellsTheGrantFirst_AndLeavesTheKingsOfficersToFollowIt()
    {
        Outcome outcome = _patronageAffairs.ManorAnswer(ManorPetitionResult.Granted, "neville");

        Assert.True(outcome.Succeeded);
        Assert.Equal("neville grants you a manor for your service. It costs you 40 of his favour.", outcome.Message);
        Assert.NotNull(outcome.Then);
    }

    [Fact]
    public void ManorAnswer_SetsNothingGoing_WhenTheManorIsRefused()
    {
        Assert.Null(_patronageAffairs.ManorAnswer(ManorPetitionResult.FavourTooLow, "neville").Then);
    }

    [Fact]
    public void PromiseRefusal_KeepsTheOldLine_WhenTheEnemyHoldsNoBaronyAtAll()
    {
        Assert.Equal(
            "His enemy holds no barony he could give you.",
            _patronageAffairs.PromiseRefusal(PromiseResult.NothingToPromise, "clifford"));
    }
}

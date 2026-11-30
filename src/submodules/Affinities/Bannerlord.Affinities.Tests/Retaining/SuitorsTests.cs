using System.Linq;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Patronage;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.RetainingTests;

public class SuitorsTests
{
    private readonly Rig _rig = new();

    public SuitorsTests()
    {
        ArrangeRealm("lord", Dignity.Earl);
    }

    [Fact]
    public void Of_ListsAFreeLesserHouseOfTheLordsRealm()
    {
        ArrangeRealm("gentleman", Dignity.Gentleman);

        var suitors = _rig.Suitors.Of("lord");

        Assert.Equal(new[] { "gentleman" }, suitors);
    }

    [Fact]
    public void Of_LeavesOutAHouseOfAnotherRealm()
    {
        ArrangeRealm("stranger", Dignity.Gentleman, "other-realm");

        var suitors = _rig.Suitors.Of("lord");

        Assert.Empty(suitors);
    }

    [Fact]
    public void Of_LeavesOutAHouseOfNoRealm()
    {
        new HouseBuilder(_rig).House("landless", Dignity.Gentleman);

        var suitors = _rig.Suitors.Of("lord");

        Assert.Empty(suitors);
    }

    [Fact]
    public void Of_LeavesOutAHouseOfNoLesserDegreeThanTheLord()
    {
        ArrangeRealm("equal", Dignity.Earl);
        ArrangeRealm("greater", Dignity.Duke);

        var suitors = _rig.Suitors.Of("lord");

        Assert.Empty(suitors);
    }

    [Fact]
    public void Of_LeavesOutAHouseAtWarWithTheLord()
    {
        ArrangeRealm("enemy", Dignity.Gentleman);
        _rig.World.SetAtWar("enemy", "lord");

        var suitors = _rig.Suitors.Of("lord");

        Assert.Empty(suitors);
    }

    [Fact]
    public void Of_LeavesOutAHouseThatIsNotGentle()
    {
        ArrangeRealm("commoner", Dignity.Commoner);

        var suitors = _rig.Suitors.Of("lord");

        Assert.Empty(suitors);
    }

    [Fact]
    public void Of_LeavesOutAHouseThatDislikesTheLord()
    {
        ArrangeRealm("gentleman", Dignity.Gentleman);
        _rig.World.Relations[("gentleman", "lord")] = -1;

        var suitors = _rig.Suitors.Of("lord");

        Assert.Empty(suitors);
    }

    [Fact]
    public void Of_IsEmpty_WhenTheLordsLiveryIsFull()
    {
        ArrangeRealm("knight", Dignity.Knight);
        ArrangeRealm("gentleman", Dignity.Gentleman);
        FillLivery("knight", 2);

        var suitors = _rig.Suitors.Of("knight");

        Assert.Empty(suitors);
    }

    [Fact]
    public void Of_ListsAHouseThatServesAnotherLord_WhenTheLordsNameIsBetterByTheMargin()
    {
        ArrangeRealm("old-lord", Dignity.Earl);
        ArrangeRealm("gentleman", Dignity.Gentleman);
        new HouseBuilder(_rig).Retain("gentleman", "old-lord");
        _rig.GoodLordshipLedger.Set("lord", 60);

        var suitors = _rig.Suitors.Of("lord");

        Assert.Equal(new[] { "gentleman" }, suitors);
    }

    [Fact]
    public void Of_LeavesOutAHouseThatServesAnotherLord_WhenTheLordsNameIsBetterByLessThanTheMargin()
    {
        ArrangeRealm("old-lord", Dignity.Earl);
        ArrangeRealm("gentleman", Dignity.Gentleman);
        new HouseBuilder(_rig).Retain("gentleman", "old-lord");
        _rig.GoodLordshipLedger.Set("lord", 59);

        var suitors = _rig.Suitors.Of("lord");

        Assert.Empty(suitors);
    }

    [Fact]
    public void Of_LeavesOutAHouseHeldByItsLordsWordOfABarony_HoweverGoodTheLordsName()
    {
        ArrangeRealm("old-lord", Dignity.Earl);
        ArrangeRealm("knight", Dignity.Knight);
        new HouseBuilder(_rig).Retain("knight", "old-lord");
        _rig.GoodLordshipLedger.Set("lord", 100);
        _rig.Promises.Save(new Promise("war-1:knight-head", "old-lord", "knight-head", "knight", "barony-1", "war-1", 5f));

        var suitors = _rig.Suitors.Of("lord");

        Assert.Empty(suitors);
    }

    [Fact]
    public void Of_LeavesOutTheHousesTheLordRetainsAlready()
    {
        ArrangeRealm("gentleman", Dignity.Gentleman);
        new HouseBuilder(_rig).Retain("gentleman", "lord");
        _rig.GoodLordshipLedger.Set("lord", 100);

        var suitors = _rig.Suitors.Of("lord");

        Assert.Empty(suitors);
    }

    [Fact]
    public void Of_LeavesOutAHouseTheHostDoesNotCountAmongTheHouses()
    {
        ArrangeRealm("gentleman", Dignity.Gentleman);
        _rig.World.Houses.Remove("gentleman");

        var suitors = _rig.Suitors.Of("lord");

        Assert.Empty(suitors);
    }

    [Fact]
    public void Of_PutsTheHighestDegreeFirst_ThenTheLowestId()
    {
        ArrangeRealm("gentleman-b", Dignity.Gentleman);
        ArrangeRealm("knight", Dignity.Knight);
        ArrangeRealm("gentleman-a", Dignity.Gentleman);
        ArrangeRealm("baron", Dignity.Baron);

        var suitors = _rig.Suitors.Of("lord");

        Assert.Equal(new[] { "baron", "knight", "gentleman-a", "gentleman-b" }, suitors);
    }

    [Fact]
    public void Of_NamesTheHousesTheWeeklyRoundSendsToTheLord_WhenHeIsTheOnlyGreaterHouseOfTheRealm()
    {
        ArrangeRealm("willing", Dignity.Gentleman);
        ArrangeRealm("hostile", Dignity.Gentleman);
        ArrangeRealm("unfriendly", Dignity.Gentleman);
        ArrangeRealm("stranger", Dignity.Gentleman, "other-realm");
        _rig.World.SetAtWar("hostile", "lord");
        _rig.World.Relations[("unfriendly", "lord")] = -5;
        var suitors = _rig.Suitors.Of("lord");

        RetainingRound round = _rig.LordsRetain.Execute(_rig.World.Houses.ToList(), null, 0f);

        Assert.Equal(suitors, round.Sealed.Where(indenture => indenture.LordClanId == "lord").Select(indenture => indenture.RetainerClanId));
        Assert.Equal(new[] { "willing" }, suitors);
    }

    [Fact]
    public void Refusal_IsNull_WhenTheHouseWouldTakeTheLordsFee()
    {
        ArrangeRealm("gentleman", Dignity.Gentleman);

        RetainSuitorResult? refusal = _rig.Suitors.Refusal("gentleman", "lord");

        Assert.Null(refusal);
    }

    [Fact]
    public void Refusal_IsOtherRealm_WhenTheHouseIsOfAnotherRealmOrOfNone()
    {
        ArrangeRealm("stranger", Dignity.Gentleman, "other-realm");
        new HouseBuilder(_rig).House("landless", Dignity.Gentleman);

        Assert.Equal(RetainSuitorResult.OtherRealm, _rig.Suitors.Refusal("stranger", "lord"));
        Assert.Equal(RetainSuitorResult.OtherRealm, _rig.Suitors.Refusal("landless", "lord"));
    }

    [Fact]
    public void Refusal_IsUnfit_WhenTheSealWouldNeverBeGiven()
    {
        ArrangeRealm("equal", Dignity.Earl);

        RetainSuitorResult? refusal = _rig.Suitors.Refusal("equal", "lord");

        Assert.Equal(RetainSuitorResult.Unfit, refusal);
    }

    [Fact]
    public void Refusal_IsLiveryFull_WhenTheLordRetainsAsManyHousesAsHisDegreeAllows()
    {
        ArrangeRealm("knight", Dignity.Knight);
        ArrangeRealm("gentleman", Dignity.Gentleman);
        FillLivery("knight", 2);

        RetainSuitorResult? refusal = _rig.Suitors.Refusal("gentleman", "knight");

        Assert.Equal(RetainSuitorResult.LiveryFull, refusal);
    }

    [Fact]
    public void Refusal_IsUnwilling_WhenTheHouseWouldNotServeTheLord()
    {
        ArrangeRealm("gentleman", Dignity.Gentleman);
        _rig.World.Relations[("gentleman", "lord")] = -1;

        RetainSuitorResult? refusal = _rig.Suitors.Refusal("gentleman", "lord");

        Assert.Equal(RetainSuitorResult.Unwilling, refusal);
    }

    [Fact]
    public void HasRoom_IsTrue_WhenTheLordIsOneHouseBelowHisLimit()
    {
        ArrangeRealm("knight", Dignity.Knight);
        FillLivery("knight", 1);

        bool hasRoom = _rig.Suitors.HasRoom("knight");

        Assert.True(hasRoom);
    }

    [Fact]
    public void HasRoom_IsFalse_WhenTheLordRetainsAsManyHousesAsHisDegreeAllows()
    {
        ArrangeRealm("knight", Dignity.Knight);
        FillLivery("knight", 2);

        bool hasRoom = _rig.Suitors.HasRoom("knight");

        Assert.False(hasRoom);
    }

    [Fact]
    public void Of_LeavesOutAHouseThatServesNobody_WhenTheLordsNameIsBelowTwentyFive()
    {
        ArrangeRealm("gentleman", Dignity.Gentleman);
        _rig.GoodLordshipLedger.Set("lord", 24);

        var suitors = _rig.Suitors.Of("lord");

        Assert.Empty(suitors);
    }

    [Fact]
    public void Of_ListsAHouse_ThoughTheLordCouldNotShowItASeasonOfItsFee()
    {
        ArrangeRealm("gentleman", Dignity.Gentleman);
        _rig.World.Gold["lord-head"] = 0;

        var suitors = _rig.Suitors.Of("lord");

        Assert.Equal(new[] { "gentleman" }, suitors);
    }

    [Fact]
    public void Of_LeavesOutAHouseWhoseLordsNameIsFarWorse_WhenTheLordsOwnNameIsBelowTwentyFive()
    {
        ArrangeRealm("old-lord", Dignity.Earl);
        ArrangeRealm("gentleman", Dignity.Gentleman);
        new HouseBuilder(_rig).Retain("gentleman", "old-lord");
        _rig.GoodLordshipLedger.Set("old-lord", 10);
        _rig.GoodLordshipLedger.Set("lord", 24);

        var suitors = _rig.Suitors.Of("lord");

        Assert.Empty(suitors);
    }

    [Fact]
    public void KeptAwayByIllWill_ListsAHouseThatOnlyItsIllWillKeepsFromTheLordsFee()
    {
        ArrangeRealm("gentleman", Dignity.Gentleman);
        ArrangeRealm("friend", Dignity.Gentleman);
        _rig.World.Relations[("gentleman", "lord")] = -1;

        var keptAway = _rig.Suitors.KeptAwayByIllWill("lord");

        Assert.Equal(new[] { "gentleman" }, keptAway);
    }

    [Fact]
    public void KeptAwayByIllWill_LeavesOutAHouseThatWouldNotComeOverEvenIfItLikedTheLord()
    {
        ArrangeRealm("old-lord", Dignity.Earl);
        ArrangeRealm("gentleman", Dignity.Gentleman);
        new HouseBuilder(_rig).Retain("gentleman", "old-lord");
        _rig.World.Relations[("gentleman", "lord")] = -50;

        var keptAway = _rig.Suitors.KeptAwayByIllWill("lord");

        Assert.Empty(keptAway);
    }

    [Fact]
    public void KeptAwayByIllWill_LeavesOutHousesTheLordCouldNotRetainAnyway()
    {
        ArrangeRealm("stranger", Dignity.Gentleman, "other-realm");
        ArrangeRealm("equal", Dignity.Earl);
        ArrangeRealm("commoner", Dignity.Commoner);
        _rig.World.Relations[("stranger", "lord")] = -50;
        _rig.World.Relations[("equal", "lord")] = -50;
        _rig.World.Relations[("commoner", "lord")] = -50;

        var keptAway = _rig.Suitors.KeptAwayByIllWill("lord");

        Assert.Empty(keptAway);
    }

    [Fact]
    public void KeptAwayByIllWill_IsEmpty_WhenTheLordsNameIsBelowTwentyFive()
    {
        ArrangeRealm("gentleman", Dignity.Gentleman);
        _rig.World.Relations[("gentleman", "lord")] = -1;
        _rig.GoodLordshipLedger.Set("lord", 24);

        var keptAway = _rig.Suitors.KeptAwayByIllWill("lord");

        Assert.Empty(keptAway);
    }

    [Fact]
    public void KeptAwayByIllWill_IsEmpty_WhenTheLordsLiveryIsFull()
    {
        ArrangeRealm("knight", Dignity.Knight);
        ArrangeRealm("gentleman", Dignity.Gentleman);
        FillLivery("knight", 2);
        _rig.World.Relations[("gentleman", "knight")] = -1;

        var keptAway = _rig.Suitors.KeptAwayByIllWill("knight");

        Assert.Empty(keptAway);
    }

    private void ArrangeRealm(string clanId, Dignity dignity, string realmId = "realm")
    {
        new HouseBuilder(_rig).House(clanId, dignity);
        _rig.World.RealmByClan[clanId] = realmId;
    }

    private void FillLivery(string lordClanId, int houses)
    {
        for (int index = 1; index <= houses; index++)
        {
            new HouseBuilder(_rig).Retain($"{lordClanId}-man-{index}", lordClanId);
        }
    }
}

using Bannerlord.Affinities.Domain.Offices;
using System.Linq;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Patronage;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.RetainingTests;

public class LordsRetainUseCaseTests
{
    [Fact]
    public void Execute_RetainsTheHouseByTheLordWithTheBestGoodLordship()
    {
        var rig = new Rig();
        ArrangeRealm(rig, "gentleman", Dignity.Gentleman);
        ArrangeRealm(rig, "lord-a", Dignity.Knight);
        ArrangeRealm(rig, "lord-b", Dignity.Knight);
        rig.GoodLordshipLedger.Set("lord-a", 60);
        rig.GoodLordshipLedger.Set("lord-b", 70);

        var sealedIndentures = rig.LordsRetain.Execute(new[] { "gentleman", "lord-a", "lord-b" }, null, 3f).Sealed;

        Assert.Equal("lord-b", rig.Affinity.LordOf("gentleman"));
        Assert.Contains(sealedIndentures, indenture => indenture.RetainerClanId == "gentleman");
    }

    [Fact]
    public void Execute_PrefersTheBetterLiked_WhenGoodLordshipTies()
    {
        var rig = new Rig();
        ArrangeRealm(rig, "gentleman", Dignity.Gentleman);
        ArrangeRealm(rig, "lord-a", Dignity.Knight);
        ArrangeRealm(rig, "lord-b", Dignity.Knight);
        rig.World.Relations[("gentleman", "lord-a")] = 5;
        rig.World.Relations[("gentleman", "lord-b")] = 30;

        rig.LordsRetain.Execute(new[] { "gentleman", "lord-a", "lord-b" }, null, 0f);

        Assert.Equal("lord-b", rig.Affinity.LordOf("gentleman"));
    }

    [Fact]
    public void Execute_PrefersTheLowestId_WhenGoodLordshipAndRelationTie()
    {
        var rig = new Rig();
        ArrangeRealm(rig, "gentleman", Dignity.Gentleman);
        ArrangeRealm(rig, "lord-b", Dignity.Knight);
        ArrangeRealm(rig, "lord-a", Dignity.Knight);

        rig.LordsRetain.Execute(new[] { "gentleman", "lord-b", "lord-a" }, null, 0f);

        Assert.Equal("lord-a", rig.Affinity.LordOf("gentleman"));
    }

    [Fact]
    public void Execute_RanksGoodLordshipAboveRelation()
    {
        var rig = new Rig();
        ArrangeRealm(rig, "gentleman", Dignity.Gentleman);
        ArrangeRealm(rig, "liked", Dignity.Knight);
        ArrangeRealm(rig, "respected", Dignity.Knight);
        rig.World.Relations[("gentleman", "liked")] = 90;
        rig.GoodLordshipLedger.Set("respected", 51);

        rig.LordsRetain.Execute(new[] { "gentleman", "liked", "respected" }, null, 0f);

        Assert.Equal("respected", rig.Affinity.LordOf("gentleman"));
    }

    [Fact]
    public void Execute_IgnoresALordOfAnotherRealm_EvenWithTheBestName()
    {
        var rig = new Rig();
        ArrangeRealm(rig, "gentleman", Dignity.Gentleman);
        ArrangeRealm(rig, "near", Dignity.Knight);
        ArrangeRealm(rig, "far", Dignity.Knight, "other-realm");
        rig.GoodLordshipLedger.Set("far", 100);

        rig.LordsRetain.Execute(new[] { "gentleman", "near", "far" }, null, 0f);

        Assert.Equal("near", rig.Affinity.LordOf("gentleman"));
    }

    [Fact]
    public void Execute_RetainsNobody_WhenTheHouseBelongsToNoRealm()
    {
        var rig = new Rig();
        var houses = new HouseBuilder(rig);
        houses.House("gentleman", Dignity.Gentleman);
        ArrangeRealm(rig, "lord", Dignity.Knight);

        var sealedIndentures = rig.LordsRetain.Execute(new[] { "gentleman", "lord" }, null, 0f).Sealed;

        Assert.Empty(sealedIndentures);
    }

    [Fact]
    public void Execute_LeavesTheExemptHouseUnretained()
    {
        var rig = new Rig();
        ArrangeRealm(rig, "player", Dignity.Gentleman);
        ArrangeRealm(rig, "lord", Dignity.Knight);

        var sealedIndentures = rig.LordsRetain.Execute(new[] { "player", "lord" }, "player", 0f).Sealed;

        Assert.Empty(sealedIndentures);
        Assert.Null(rig.Affinity.LordOf("player"));
    }

    [Fact]
    public void Execute_NeverChoosesTheExemptHouseAsLord()
    {
        var rig = new Rig();
        ArrangeRealm(rig, "gentleman", Dignity.Gentleman);
        ArrangeRealm(rig, "player", Dignity.Knight);
        ArrangeRealm(rig, "lord", Dignity.Knight);
        rig.GoodLordshipLedger.Set("player", 100);

        rig.LordsRetain.Execute(new[] { "gentleman", "player", "lord" }, "player", 0f);

        Assert.Equal("lord", rig.Affinity.LordOf("gentleman"));
    }

    [Fact]
    public void Execute_LeavesTheOldLordForABetterOne_WhenHisNameIsBetterByTheMargin()
    {
        var rig = new Rig();
        ArrangeRealm(rig, "gentleman", Dignity.Gentleman);
        ArrangeRealm(rig, "old-lord", Dignity.Knight);
        ArrangeRealm(rig, "better-lord", Dignity.Knight);
        new HouseBuilder(rig).Retain("gentleman", "old-lord");
        rig.GoodLordshipLedger.Set("better-lord", 60);

        RetainingRound round = rig.LordsRetain.Execute(new[] { "gentleman", "old-lord", "better-lord" }, null, 4f);

        Assert.Equal("better-lord", rig.Affinity.LordOf("gentleman"));
        Assert.Equal(new Indenture("gentleman", "better-lord", 1000, 4f), Assert.Single(round.Sealed));
        Assert.Equal(new Indenture("gentleman", "old-lord", 1000, 0f), Assert.Single(round.Left));
    }

    [Fact]
    public void Execute_KeepsOnlyTheNewIndenture_WhenAHouseChangesLords()
    {
        var rig = new Rig();
        ArrangeRealm(rig, "gentleman", Dignity.Gentleman);
        ArrangeRealm(rig, "old-lord", Dignity.Knight);
        ArrangeRealm(rig, "better-lord", Dignity.Knight);
        new HouseBuilder(rig).Retain("gentleman", "old-lord");
        rig.GoodLordshipLedger.Set("better-lord", 100);

        rig.LordsRetain.Execute(new[] { "gentleman", "old-lord", "better-lord" }, null, 0f);

        Indenture only = Assert.Single(rig.Indentures.GetAll(), indenture => indenture.RetainerClanId == "gentleman");
        Assert.Equal("better-lord", only.LordClanId);
        Assert.Empty(rig.Indentures.GetByLord("old-lord"));
    }

    [Fact]
    public void Execute_LeavesTheHouseWithItsLord_WhenTheOtherLordIsBetterByLessThanTheMargin()
    {
        var rig = new Rig();
        ArrangeRealm(rig, "gentleman", Dignity.Gentleman);
        ArrangeRealm(rig, "old-lord", Dignity.Knight);
        ArrangeRealm(rig, "better-lord", Dignity.Knight);
        new HouseBuilder(rig).Retain("gentleman", "old-lord");
        rig.GoodLordshipLedger.Set("better-lord", 59);

        RetainingRound round = rig.LordsRetain.Execute(new[] { "gentleman", "old-lord", "better-lord" }, null, 0f);

        Assert.Equal("old-lord", rig.Affinity.LordOf("gentleman"));
        Assert.Empty(round.Sealed);
        Assert.Empty(round.Left);
    }

    [Fact]
    public void Execute_ChoosesTheBestOfTheLordsBeyondTheMargin_WhenAHouseChangesLords()
    {
        var rig = new Rig();
        ArrangeRealm(rig, "gentleman", Dignity.Gentleman);
        ArrangeRealm(rig, "old-lord", Dignity.Knight);
        ArrangeRealm(rig, "good-lord", Dignity.Knight);
        ArrangeRealm(rig, "best-lord", Dignity.Knight);
        new HouseBuilder(rig).Retain("gentleman", "old-lord");
        rig.GoodLordshipLedger.Set("good-lord", 70);
        rig.GoodLordshipLedger.Set("best-lord", 90);

        rig.LordsRetain.Execute(new[] { "gentleman", "old-lord", "good-lord", "best-lord" }, null, 0f);

        Assert.Equal("best-lord", rig.Affinity.LordOf("gentleman"));
    }

    [Fact]
    public void Execute_DoesNotMoveTheHouse_WhenTheBetterLordIsOfAnotherRealm()
    {
        var rig = new Rig();
        ArrangeRealm(rig, "gentleman", Dignity.Gentleman);
        ArrangeRealm(rig, "old-lord", Dignity.Knight);
        ArrangeRealm(rig, "far-lord", Dignity.Knight, "other-realm");
        new HouseBuilder(rig).Retain("gentleman", "old-lord");
        rig.GoodLordshipLedger.Set("far-lord", 100);

        RetainingRound round = rig.LordsRetain.Execute(new[] { "gentleman", "old-lord", "far-lord" }, null, 0f);

        Assert.Equal("old-lord", rig.Affinity.LordOf("gentleman"));
        Assert.Empty(round.Left);
    }

    [Fact]
    public void Execute_DoesNotMoveTheHouse_WhenTheBetterLordIsNotOfGreaterDegree()
    {
        var rig = new Rig();
        ArrangeRealm(rig, "knight", Dignity.Knight);
        ArrangeRealm(rig, "old-lord", Dignity.Earl);
        ArrangeRealm(rig, "equal-knight", Dignity.Knight);
        new HouseBuilder(rig).Retain("knight", "old-lord");
        rig.GoodLordshipLedger.Set("equal-knight", 100);

        RetainingRound round = rig.LordsRetain.Execute(new[] { "knight", "old-lord", "equal-knight" }, null, 0f);

        Assert.Equal("old-lord", rig.Affinity.LordOf("knight"));
        Assert.Empty(round.Left);
    }

    [Fact]
    public void Execute_DoesNotMoveTheHouse_WhenItDislikesTheBetterLord()
    {
        var rig = new Rig();
        ArrangeRealm(rig, "gentleman", Dignity.Gentleman);
        ArrangeRealm(rig, "old-lord", Dignity.Knight);
        ArrangeRealm(rig, "hated", Dignity.Knight);
        new HouseBuilder(rig).Retain("gentleman", "old-lord");
        rig.GoodLordshipLedger.Set("hated", 100);
        rig.World.Relations[("gentleman", "hated")] = -1;

        RetainingRound round = rig.LordsRetain.Execute(new[] { "gentleman", "old-lord", "hated" }, null, 0f);

        Assert.Equal("old-lord", rig.Affinity.LordOf("gentleman"));
        Assert.Empty(round.Left);
    }

    [Fact]
    public void Execute_DoesNotMoveTheHouse_WhenItIsAtWarWithTheBetterLord()
    {
        var rig = new Rig();
        ArrangeRealm(rig, "gentleman", Dignity.Gentleman);
        ArrangeRealm(rig, "old-lord", Dignity.Knight);
        ArrangeRealm(rig, "enemy", Dignity.Knight);
        new HouseBuilder(rig).Retain("gentleman", "old-lord");
        rig.GoodLordshipLedger.Set("enemy", 100);
        rig.World.SetAtWar("gentleman", "enemy");

        RetainingRound round = rig.LordsRetain.Execute(new[] { "gentleman", "old-lord", "enemy" }, null, 0f);

        Assert.Equal("old-lord", rig.Affinity.LordOf("gentleman"));
        Assert.Empty(round.Left);
    }

    [Fact]
    public void Execute_DoesNotMoveTheHouse_WhenTheBetterLordWouldMakeALoop()
    {
        var rig = new Rig();
        var houses = new HouseBuilder(rig);
        ArrangeRealm(rig, "a", Dignity.Gentleman);
        ArrangeRealm(rig, "old-lord", Dignity.Knight);
        ArrangeRealm(rig, "b", Dignity.Earl);
        houses.Retain("a", "old-lord");
        houses.Retain("b", "a");
        rig.GoodLordshipLedger.Set("b", 100);

        RetainingRound round = rig.LordsRetain.Execute(new[] { "a", "old-lord", "b" }, null, 0f);

        Assert.Equal("old-lord", rig.Affinity.LordOf("a"));
        Assert.Empty(round.Left);
    }

    [Fact]
    public void Execute_MovesNoHouseOfAnExemptHouse_AndNeverTakesTheExemptHouseAsALord()
    {
        var rig = new Rig();
        ArrangeRealm(rig, "player", Dignity.Gentleman);
        ArrangeRealm(rig, "old-lord", Dignity.Knight);
        ArrangeRealm(rig, "better-lord", Dignity.Knight);
        new HouseBuilder(rig).Retain("player", "old-lord");
        rig.GoodLordshipLedger.Set("better-lord", 100);

        RetainingRound round = rig.LordsRetain.Execute(new[] { "player", "old-lord", "better-lord" }, "player", 0f);

        Assert.Equal("old-lord", rig.Affinity.LordOf("player"));
        Assert.Empty(round.Left);
    }

    [Fact]
    public void Execute_LetsAHouseRetainedByTheExemptHouseLeaveItForABetterLord()
    {
        var rig = new Rig();
        ArrangeRealm(rig, "gentleman", Dignity.Gentleman);
        ArrangeRealm(rig, "player", Dignity.Knight);
        ArrangeRealm(rig, "better-lord", Dignity.Knight);
        new HouseBuilder(rig).Retain("gentleman", "player");
        rig.GoodLordshipLedger.Set("better-lord", 100);

        RetainingRound round = rig.LordsRetain.Execute(new[] { "gentleman", "player", "better-lord" }, "player", 0f);

        Assert.Equal("better-lord", rig.Affinity.LordOf("gentleman"));
        Assert.Equal("player", Assert.Single(round.Left).LordClanId);
    }

    [Fact]
    public void Execute_NeverTakesTheExemptHouseAsTheNewLord_WhenAHouseChangesLords()
    {
        var rig = new Rig();
        ArrangeRealm(rig, "gentleman", Dignity.Gentleman);
        ArrangeRealm(rig, "old-lord", Dignity.Knight);
        ArrangeRealm(rig, "player", Dignity.Knight);
        new HouseBuilder(rig).Retain("gentleman", "old-lord");
        rig.GoodLordshipLedger.Set("player", 100);

        rig.LordsRetain.Execute(new[] { "gentleman", "old-lord", "player" }, "player", 0f);

        Assert.Equal("old-lord", rig.Affinity.LordOf("gentleman"));
    }

    [Fact]
    public void Execute_ChangesLordsForAtMostThreeHouses_InOneRound()
    {
        var rig = new Rig();
        ArrangeRealm(rig, "old-lord", Dignity.Earl);
        ArrangeRealm(rig, "better-lord", Dignity.Earl);
        rig.GoodLordshipLedger.Set("better-lord", 100);
        var houses = new HouseBuilder(rig);
        string[] retainers = { "house-1", "house-2", "house-3", "house-4", "house-5" };

        foreach (string retainer in retainers)
        {
            ArrangeRealm(rig, retainer, Dignity.Gentleman);
            houses.Retain(retainer, "old-lord");
        }

        RetainingRound round = rig.LordsRetain.Execute(
            retainers.Concat(new[] { "old-lord", "better-lord" }).ToArray(), null, 0f);

        Assert.Equal(3, round.Left.Count);
        Assert.Equal(3, round.Sealed.Count);
        Assert.Equal(3, rig.Indentures.GetByLord("better-lord").Count);
        Assert.Equal(2, rig.Indentures.GetByLord("old-lord").Count);
    }

    [Fact]
    public void Execute_LetsTheRemainingHousesChangeLordsInTheNextRound_WhenTheCapWasReached()
    {
        var rig = new Rig();
        ArrangeRealm(rig, "old-lord", Dignity.Earl);
        ArrangeRealm(rig, "better-lord", Dignity.Earl);
        rig.GoodLordshipLedger.Set("better-lord", 100);
        var houses = new HouseBuilder(rig);
        string[] retainers = { "house-1", "house-2", "house-3", "house-4" };

        foreach (string retainer in retainers)
        {
            ArrangeRealm(rig, retainer, Dignity.Gentleman);
            houses.Retain(retainer, "old-lord");
        }

        string[] everyone = retainers.Concat(new[] { "old-lord", "better-lord" }).ToArray();
        rig.LordsRetain.Execute(everyone, null, 0f);

        RetainingRound second = rig.LordsRetain.Execute(everyone, null, 1f);

        Assert.Equal("house-4", Assert.Single(second.Left).RetainerClanId);
        Assert.Empty(rig.Indentures.GetByLord("old-lord"));
    }

    [Fact]
    public void Execute_DoesNotLimitHousesThatServeNobody_ByTheCapOnChangingLords()
    {
        var rig = new Rig();
        ArrangeRealm(rig, "lord", Dignity.Earl);
        string[] houses = { "house-1", "house-2", "house-3", "house-4", "house-5", "house-6" };

        foreach (string house in houses)
        {
            ArrangeRealm(rig, house, Dignity.Gentleman);
        }

        RetainingRound round = rig.LordsRetain.Execute(houses.Concat(new[] { "lord" }).ToArray(), null, 0f);

        Assert.Equal(6, round.Sealed.Count);
        Assert.Empty(round.Left);
    }

    [Fact]
    public void Execute_SealsFreeHousesAfterTheCapOnChangingLordsIsReached()
    {
        var rig = new Rig();
        ArrangeRealm(rig, "old-lord", Dignity.Earl);
        ArrangeRealm(rig, "better-lord", Dignity.Earl);
        rig.GoodLordshipLedger.Set("better-lord", 100);
        var houses = new HouseBuilder(rig);
        string[] retainers = { "house-1", "house-2", "house-3", "house-4" };

        foreach (string retainer in retainers)
        {
            ArrangeRealm(rig, retainer, Dignity.Gentleman);
            houses.Retain(retainer, "old-lord");
        }

        ArrangeRealm(rig, "free-house", Dignity.Gentleman);

        rig.LordsRetain.Execute(
            retainers.Concat(new[] { "free-house", "old-lord", "better-lord" }).ToArray(), null, 0f);

        Assert.Equal("better-lord", rig.Affinity.LordOf("free-house"));
    }

    [Fact]
    public void Execute_SkipsALordTheHouseDislikes_AndTakesTheNextBest()
    {
        var rig = new Rig();
        ArrangeRealm(rig, "gentleman", Dignity.Gentleman);
        ArrangeRealm(rig, "hated", Dignity.Knight);
        ArrangeRealm(rig, "decent", Dignity.Knight);
        rig.GoodLordshipLedger.Set("hated", 100);
        rig.GoodLordshipLedger.Set("decent", 40);
        rig.World.Relations[("gentleman", "hated")] = -1;

        rig.LordsRetain.Execute(new[] { "gentleman", "hated", "decent" }, null, 0f);

        Assert.Equal("decent", rig.Affinity.LordOf("gentleman"));
    }

    [Fact]
    public void Execute_SkipsALordWhoseSealWouldBeRefused()
    {
        var rig = new Rig();
        ArrangeRealm(rig, "gentleman", Dignity.Gentleman);
        ArrangeRealm(rig, "enemy", Dignity.Earl);
        ArrangeRealm(rig, "friend", Dignity.Knight);
        rig.GoodLordshipLedger.Set("enemy", 100);
        rig.World.SetAtWar("gentleman", "enemy");

        rig.LordsRetain.Execute(new[] { "gentleman", "enemy", "friend" }, null, 0f);

        Assert.Equal("friend", rig.Affinity.LordOf("gentleman"));
    }

    [Fact]
    public void Execute_RetainsNobody_WhenNoLordOutranksTheHouse()
    {
        var rig = new Rig();
        ArrangeRealm(rig, "knight-a", Dignity.Knight);
        ArrangeRealm(rig, "knight-b", Dignity.Knight);

        var sealedIndentures = rig.LordsRetain.Execute(new[] { "knight-a", "knight-b" }, null, 0f).Sealed;

        Assert.Empty(sealedIndentures);
    }

    [Fact]
    public void Execute_ConsidersOnlyTheHousesGiven_WhenChoosingALord()
    {
        var rig = new Rig();
        ArrangeRealm(rig, "gentleman", Dignity.Gentleman);
        ArrangeRealm(rig, "absent-lord", Dignity.Earl);

        var sealedIndentures = rig.LordsRetain.Execute(new[] { "gentleman" }, null, 0f).Sealed;

        Assert.Empty(sealedIndentures);
    }

    [Fact]
    public void Execute_SealsWithTheRetainersFeeAndTheGivenDay_AndReturnsTheIndentures()
    {
        var rig = new Rig();
        ArrangeRealm(rig, "gentleman", Dignity.Gentleman);
        ArrangeRealm(rig, "esquire", Dignity.Esquire);
        ArrangeRealm(rig, "lord", Dignity.Earl);

        var sealedIndentures = rig.LordsRetain.Execute(new[] { "gentleman", "esquire", "lord" }, null, 8f).Sealed;

        Assert.Equal(2, sealedIndentures.Count);
        Assert.Equal(1000, rig.Indentures.FindByRetainer("gentleman")!.AnnualFee);
        Assert.Equal(2000, rig.Indentures.FindByRetainer("esquire")!.AnnualFee);
        Assert.All(sealedIndentures, indenture => Assert.Equal(8f, indenture.SealedDay));
    }

    [Fact]
    public void Execute_ReturnsNothing_WhenNoHousesAreGiven()
    {
        var rig = new Rig();

        var sealedIndentures = rig.LordsRetain.Execute(Array.Empty<string>(), null, 0f).Sealed;

        Assert.Empty(sealedIndentures);
    }

    [Fact]
    public void Execute_PassesOverALordWhoRetainsAsManyHousesAsHisDegreeAllows_ForAFreeHouse()
    {
        var rig = new Rig();
        ArrangeRealm(rig, "gentleman", Dignity.Gentleman);
        ArrangeRealm(rig, "full-lord", Dignity.Knight);
        FillLivery(rig, "full-lord", 2);

        RetainingRound round = rig.LordsRetain.Execute(new[] { "gentleman", "full-lord" }, null, 0f);

        Assert.Empty(round.Sealed);
        Assert.Null(rig.Affinity.LordOf("gentleman"));
        Assert.Equal(2, rig.Indentures.GetByLord("full-lord").Count);
    }

    [Fact]
    public void Execute_TakesTheNextBestLordWithRoom_WhenTheBestLordIsFull_ForAFreeHouse()
    {
        var rig = new Rig();
        ArrangeRealm(rig, "gentleman", Dignity.Gentleman);
        ArrangeRealm(rig, "full-lord", Dignity.Knight);
        ArrangeRealm(rig, "roomy-lord", Dignity.Knight);
        FillLivery(rig, "full-lord", 2);
        rig.GoodLordshipLedger.Set("full-lord", 100);
        rig.GoodLordshipLedger.Set("roomy-lord", 60);

        rig.LordsRetain.Execute(new[] { "gentleman", "full-lord", "roomy-lord" }, null, 0f);

        Assert.Equal("roomy-lord", rig.Affinity.LordOf("gentleman"));
    }

    [Fact]
    public void Execute_LeavesTheHouseWithItsOldLord_WhenTheBetterLordIsFull()
    {
        var rig = new Rig();
        ArrangeRealm(rig, "gentleman", Dignity.Gentleman);
        ArrangeRealm(rig, "old-lord", Dignity.Knight);
        ArrangeRealm(rig, "full-lord", Dignity.Knight);
        new HouseBuilder(rig).Retain("gentleman", "old-lord");
        FillLivery(rig, "full-lord", 2);
        rig.GoodLordshipLedger.Set("full-lord", 100);

        RetainingRound round = rig.LordsRetain.Execute(new[] { "gentleman", "old-lord", "full-lord" }, null, 0f);

        Assert.Equal("old-lord", rig.Affinity.LordOf("gentleman"));
        Assert.Empty(round.Left);
        Assert.Empty(round.Sealed);
    }

    [Fact]
    public void Execute_MovesTheHouseToTheNextBestLordWithRoom_WhenTheBestLordIsFull()
    {
        var rig = new Rig();
        ArrangeRealm(rig, "gentleman", Dignity.Gentleman);
        ArrangeRealm(rig, "old-lord", Dignity.Knight);
        ArrangeRealm(rig, "full-lord", Dignity.Knight);
        ArrangeRealm(rig, "roomy-lord", Dignity.Knight);
        new HouseBuilder(rig).Retain("gentleman", "old-lord");
        FillLivery(rig, "full-lord", 2);
        rig.GoodLordshipLedger.Set("full-lord", 100);
        rig.GoodLordshipLedger.Set("roomy-lord", 80);

        RetainingRound round = rig.LordsRetain.Execute(
            new[] { "gentleman", "old-lord", "full-lord", "roomy-lord" }, null, 0f);

        Assert.Equal("roomy-lord", rig.Affinity.LordOf("gentleman"));
        Assert.Equal("old-lord", Assert.Single(round.Left).LordClanId);
    }

    [Fact]
    public void Execute_LetsALordOneBelowHisLimitTakeOneMoreHouse()
    {
        var rig = new Rig();
        ArrangeRealm(rig, "gentleman", Dignity.Gentleman);
        ArrangeRealm(rig, "lord", Dignity.Knight);
        FillLivery(rig, "lord", 1);

        rig.LordsRetain.Execute(new[] { "gentleman", "lord" }, null, 0f);

        Assert.Equal("lord", rig.Affinity.LordOf("gentleman"));
        Assert.Equal(2, rig.Indentures.GetByLord("lord").Count);
    }

    [Fact]
    public void Execute_StopsTakingHouses_WhenTheLordReachesHisLimitInTheRound()
    {
        var rig = new Rig();
        ArrangeRealm(rig, "lord", Dignity.Knight);
        string[] houses = { "house-1", "house-2", "house-3" };

        foreach (string house in houses)
        {
            ArrangeRealm(rig, house, Dignity.Gentleman);
        }

        RetainingRound round = rig.LordsRetain.Execute(houses.Concat(new[] { "lord" }).ToArray(), null, 0f);

        Assert.Equal(2, round.Sealed.Count);
        Assert.Equal(2, rig.Indentures.GetByLord("lord").Count);
    }

    [Fact]
    public void Execute_LetsAHigherDegreeTakeMoreHouses_ThanALowerOne()
    {
        var rig = new Rig();
        ArrangeRealm(rig, "gentleman", Dignity.Gentleman);
        ArrangeRealm(rig, "baron", Dignity.Baron);
        FillLivery(rig, "baron", 4);

        rig.LordsRetain.Execute(new[] { "gentleman", "baron" }, null, 0f);

        Assert.Equal("baron", rig.Affinity.LordOf("gentleman"));
        Assert.Equal(5, rig.Indentures.GetByLord("baron").Count);
    }

    [Fact]
    public void Execute_DoesNotRemoveHousesSeededAboveTheLimit()
    {
        var rig = new Rig();
        ArrangeRealm(rig, "lord", Dignity.Knight);
        ArrangeRealm(rig, "better-lord", Dignity.Earl);
        FillLivery(rig, "lord", 3);
        rig.GoodLordshipLedger.Set("better-lord", 10);

        RetainingRound round = rig.LordsRetain.Execute(new[] { "lord", "better-lord" }, null, 0f);

        Assert.Equal(3, rig.Indentures.GetByLord("lord").Count);
        Assert.Empty(round.Left);
    }

    private static void FillLivery(Rig rig, string lordClanId, int houses)
    {
        for (int index = 1; index <= houses; index++)
        {
            new HouseBuilder(rig).Retain($"{lordClanId}-man-{index}", lordClanId);
        }
    }

    [Fact]
    public void Execute_GivesBackTheOfficesTheOldLordGave_WhenAHouseChangesLords()
    {
        var rig = new Rig();
        ArrangeRealm(rig, "gentleman", Dignity.Gentleman);
        ArrangeRealm(rig, "old-lord", Dignity.Knight);
        ArrangeRealm(rig, "better-lord", Dignity.Knight);
        new HouseBuilder(rig).Retain("gentleman", "old-lord");
        rig.GoodLordshipLedger.Set("better-lord", 100);
        rig.Offices.Save(new Office("a", OfficeKind.Bailiff, "v1", "essex", "gentleman", "old-lord"));
        rig.Offices.Save(new Office("s", OfficeKind.Bailiff, "v2", "essex", "gentleman", "crown"));

        rig.LordsRetain.Execute(new[] { "gentleman", "old-lord", "better-lord" }, null, 0f);

        Assert.Equal("better-lord", rig.Affinity.LordOf("gentleman"));
        Assert.Equal("s", Assert.Single(rig.Offices.HeldBy("gentleman")).Id);
    }

    [Fact]
    public void Execute_LeavesTheOfficesAlone_WhenTheHouseStaysWithItsLord()
    {
        var rig = new Rig();
        ArrangeRealm(rig, "gentleman", Dignity.Gentleman);
        ArrangeRealm(rig, "old-lord", Dignity.Knight);
        new HouseBuilder(rig).Retain("gentleman", "old-lord");
        rig.Offices.Save(new Office("a", OfficeKind.Bailiff, "v1", "essex", "gentleman", "old-lord"));

        rig.LordsRetain.Execute(new[] { "gentleman", "old-lord" }, null, 0f);

        Assert.Equal("a", Assert.Single(rig.Offices.HeldBy("gentleman")).Id);
    }

    [Fact]
    public void Execute_LeavesTheHouseWithItsLord_WhenHisWordOfABaronyStands()
    {
        var rig = new Rig();
        ArrangeRealm(rig, "knight", Dignity.Knight);
        ArrangeRealm(rig, "old-lord", Dignity.Baron);
        ArrangeRealm(rig, "better-lord", Dignity.Baron);
        new HouseBuilder(rig).Retain("knight", "old-lord");
        rig.GoodLordshipLedger.Set("better-lord", 100);
        rig.Promises.Save(new Promise("war-1:knight-head", "old-lord", "knight-head", "knight", "barony-1", "war-1", 5f));

        RetainingRound round = rig.LordsRetain.Execute(new[] { "knight", "old-lord", "better-lord" }, null, 0f);

        Assert.Equal("old-lord", rig.Affinity.LordOf("knight"));
        Assert.Empty(round.Sealed);
        Assert.Empty(round.Left);
    }

    [Fact]
    public void Execute_LeavesTheOldLordForABetterOne_WhenHisWordOfABaronyIsBroken()
    {
        var rig = new Rig();
        ArrangeRealm(rig, "knight", Dignity.Knight);
        ArrangeRealm(rig, "old-lord", Dignity.Baron);
        ArrangeRealm(rig, "better-lord", Dignity.Baron);
        new HouseBuilder(rig).Retain("knight", "old-lord");
        rig.GoodLordshipLedger.Set("better-lord", 100);
        rig.Promises.Save(new Promise(
            "war-1:knight-head", "old-lord", "knight-head", "knight", "barony-1", "war-1", 5f, PromiseStatus.Broken));

        rig.LordsRetain.Execute(new[] { "knight", "old-lord", "better-lord" }, null, 0f);

        Assert.Equal("better-lord", rig.Affinity.LordOf("knight"));
    }

    [Fact]
    public void Execute_LeavesAFreeHouseUnretained_WhenEveryLordsNameIsBelowTwentyFive()
    {
        var rig = new Rig();
        ArrangeRealm(rig, "gentleman", Dignity.Gentleman);
        ArrangeRealm(rig, "lord", Dignity.Knight);
        rig.GoodLordshipLedger.Set("lord", 10);

        RetainingRound round = rig.LordsRetain.Execute(new[] { "gentleman", "lord" }, null, 0f);

        Assert.Null(rig.Affinity.LordOf("gentleman"));
        Assert.Empty(round.Sealed);
    }

    [Fact]
    public void Execute_LeavesTheHouseWithItsLord_WhenTheClearlyBetterLordsNameIsBelowTwentyFive()
    {
        var rig = new Rig();
        ArrangeRealm(rig, "gentleman", Dignity.Gentleman);
        ArrangeRealm(rig, "old-lord", Dignity.Knight);
        ArrangeRealm(rig, "better-lord", Dignity.Knight);
        new HouseBuilder(rig).Retain("gentleman", "old-lord");
        rig.GoodLordshipLedger.Set("old-lord", 10);
        rig.GoodLordshipLedger.Set("better-lord", 24);

        RetainingRound round = rig.LordsRetain.Execute(new[] { "gentleman", "old-lord", "better-lord" }, null, 0f);

        Assert.Equal("old-lord", rig.Affinity.LordOf("gentleman"));
        Assert.Empty(round.Left);
    }

    [Fact]
    public void Execute_RetainsAHouse_ThoughTheLordHoldsNoGold()
    {
        var rig = new Rig();
        ArrangeRealm(rig, "gentleman", Dignity.Gentleman);
        ArrangeRealm(rig, "lord", Dignity.Knight);
        rig.World.Gold["lord-head"] = 0;

        rig.LordsRetain.Execute(new[] { "gentleman", "lord" }, null, 0f);

        Assert.Equal("lord", rig.Affinity.LordOf("gentleman"));
    }

    private static void ArrangeRealm(Rig rig, string clanId, Dignity dignity, string realmId = "realm")
    {
        new HouseBuilder(rig).House(clanId, dignity);
        rig.World.RealmByClan[clanId] = realmId;
    }
}

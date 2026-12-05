using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.RetainingTests;

public class SuitorsWinningNameTests
{
    private readonly Rig _rig = new();

    public SuitorsWinningNameTests()
    {
        ArrangeRealm("lord", Dignity.Earl);
    }

    [Fact]
    public void LowestNameThatWinsAHouse_IsThePresentLordsNamePlusTen_WhenOnlyHisNameKeepsAHouseAway()
    {
        ArrangeRetained("gentleman", "old-lord", oldLordsName: 52);

        int? name = _rig.Suitors.LowestNameThatWinsAHouse("lord");

        Assert.Equal(62, name);
    }

    [Fact]
    public void LowestNameThatWinsAHouse_IsTheLeastAsked_WhenSeveralHousesServeLordsOfBetterName()
    {
        ArrangeRetained("gentleman", "old-lord", oldLordsName: 70);
        ArrangeRetained("esquire", "older-lord", oldLordsName: 52);
        ArrangeRetained("yeoman", "oldest-lord", oldLordsName: 85);

        int? name = _rig.Suitors.LowestNameThatWinsAHouse("lord");

        Assert.Equal(62, name);
    }

    [Fact]
    public void LowestNameThatWinsAHouse_IsNull_WhenNoHouseServesAnotherLord()
    {
        ArrangeRealm("gentleman", Dignity.Gentleman);

        Assert.Null(_rig.Suitors.LowestNameThatWinsAHouse("lord"));
    }

    [Fact]
    public void LowestNameThatWinsAHouse_LeavesOutAHouseThatAlsoThinksIllOfTheLord()
    {
        ArrangeRetained("gentleman", "old-lord", oldLordsName: 52);
        _rig.World.Relations[("gentleman", "lord")] = -1;

        Assert.Null(_rig.Suitors.LowestNameThatWinsAHouse("lord"));
    }

    [Fact]
    public void LowestNameThatWinsAHouse_LeavesOutHousesTheLordCouldNotRetainAnyway()
    {
        ArrangeRetained("stranger", "old-lord", oldLordsName: 52, realmId: "other-realm");
        ArrangeRetained("equal", "older-lord", oldLordsName: 52, dignity: Dignity.Earl);

        Assert.Null(_rig.Suitors.LowestNameThatWinsAHouse("lord"));
    }

    [Fact]
    public void LowestNameThatWinsAHouse_LeavesOutTheLordsOwnRetainers()
    {
        ArrangeRealm("gentleman", Dignity.Gentleman);
        new HouseBuilder(_rig).Retain("gentleman", "lord");

        Assert.Null(_rig.Suitors.LowestNameThatWinsAHouse("lord"));
    }

    [Fact]
    public void LowestNameThatWinsAHouse_IsNull_WhenTheLordsLiveryIsFull()
    {
        ArrangeRealm("knight", Dignity.Knight);
        FillLivery("knight", 2);
        ArrangeRetained("gentleman", "old-lord", oldLordsName: 52);

        Assert.Null(_rig.Suitors.LowestNameThatWinsAHouse("knight"));
    }

    [Fact]
    public void LowestNameThatWinsAHouse_IsNull_OnceTheLordsNameHasReachedIt()
    {
        ArrangeRetained("gentleman", "old-lord", oldLordsName: 52);
        _rig.GoodLordshipLedger.Set("lord", 62);

        Assert.Null(_rig.Suitors.LowestNameThatWinsAHouse("lord"));
        Assert.Equal(new[] { "gentleman" }, _rig.Suitors.Of("lord"));
    }

    private void ArrangeRetained(
        string clanId, string oldLordClanId, int oldLordsName, Dignity dignity = Dignity.Gentleman, string realmId = "realm")
    {
        ArrangeRealm(clanId, dignity, realmId);
        ArrangeRealm(oldLordClanId, Dignity.Duke, realmId);
        new HouseBuilder(_rig).Retain(clanId, oldLordClanId);
        _rig.GoodLordshipLedger.Set(oldLordClanId, oldLordsName);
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

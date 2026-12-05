using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Service;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.ServiceTests;

public class EnlistmentReleaseTests
{
    private readonly Rig _rig = new();
    private readonly EnlistmentRelease _enlistmentRelease;
    private readonly Enlistment _enlistment = new("hero", "lord", "lord-house", 1f, 1f, 0);

    public EnlistmentReleaseTests()
    {
        _rig.World.AddHouse("hero-house", "hero");
        _rig.World.AddHouse("lord-house", "lord");
        _enlistmentRelease = new EnlistmentRelease(
            _rig.World, _rig.World, _rig.World, _rig.World, _rig.StandingLadder, _rig.ServiceRules);
    }

    [Fact]
    public void Of_IsNull_WhileTheLordLivesAndTheHousesAreAtPeaceInOneRealm()
    {
        _rig.World.RealmByClan["hero-house"] = "york";
        _rig.World.RealmByClan["lord-house"] = "york";

        Assert.Null(_enlistmentRelease.Of(_enlistment));
    }

    [Fact]
    public void Of_IsNull_WhenNeitherHouseIsOfARealm()
    {
        Assert.Null(_enlistmentRelease.Of(_enlistment));
    }

    [Fact]
    public void Of_IsLordDied_WhenTheLordIsDead()
    {
        _rig.World.DeadHeroes.Add("lord");

        Assert.Equal(EnlistmentDay.LordDied, _enlistmentRelease.Of(_enlistment));
    }

    [Fact]
    public void Of_IsAtWarWithLord_WhenTheTwoHousesAreHostile()
    {
        _rig.World.SetAtWar("lord-house", "hero-house");

        Assert.Equal(EnlistmentDay.AtWarWithLord, _enlistmentRelease.Of(_enlistment));
    }

    [Fact]
    public void Of_IsLordOfAnotherRealm_WhenTheLordsHouseHasGoneOverToAnotherRealm()
    {
        _rig.World.RealmByClan["hero-house"] = "york";
        _rig.World.RealmByClan["lord-house"] = "lancaster";

        Assert.Equal(EnlistmentDay.LordOfAnotherRealm, _enlistmentRelease.Of(_enlistment));
    }

    [Fact]
    public void Of_IsLordOfAnotherRealm_WhenTheSoldiersHouseHasLeftTheLordsRealm()
    {
        _rig.World.RealmByClan["lord-house"] = "york";

        Assert.Equal(EnlistmentDay.LordOfAnotherRealm, _enlistmentRelease.Of(_enlistment));
    }

    [Fact]
    public void Of_IsNull_WhenTheSoldierServesHisLordsRealmForPay()
    {
        _rig.World.RealmByClan["hero-house"] = "york";
        _rig.World.RealmByClan["lord-house"] = "york";
        _rig.World.Mercenaries.Add("hero-house");

        Assert.Null(_enlistmentRelease.Of(_enlistment));
    }

    [Fact]
    public void Of_IsLordOfAnotherRealm_WhenTheSoldierNowServesAnotherRealmForPay()
    {
        _rig.World.RealmByClan["hero-house"] = "lancaster";
        _rig.World.RealmByClan["lord-house"] = "york";
        _rig.World.Mercenaries.Add("hero-house");

        Assert.Equal(EnlistmentDay.LordOfAnotherRealm, _enlistmentRelease.Of(_enlistment));
    }

    [Fact]
    public void Of_IsAtWarWithLord_BeforeLordOfAnotherRealm()
    {
        _rig.World.RealmByClan["hero-house"] = "york";
        _rig.World.RealmByClan["lord-house"] = "lancaster";
        _rig.World.SetAtWar("lord-house", "hero-house");

        Assert.Equal(EnlistmentDay.AtWarWithLord, _enlistmentRelease.Of(_enlistment));
    }

    [Fact]
    public void Of_IsLordDied_BeforeAnyOtherReason()
    {
        _rig.World.DeadHeroes.Add("lord");
        _rig.World.SetAtWar("lord-house", "hero-house");

        Assert.Equal(EnlistmentDay.LordDied, _enlistmentRelease.Of(_enlistment));
    }

    [Theory]
    [InlineData(Dignity.Baron)]
    [InlineData(Dignity.Earl)]
    [InlineData(Dignity.Duke)]
    [InlineData(Dignity.King)]
    public void Of_IsLeadsOwnCompany_WhenTheSoldierHasRisenToADegreeThatCouldNotEnlist(Dignity rank)
    {
        _rig.StandingLadder.Place("hero", rank, 5f);

        Assert.Equal(EnlistmentDay.LeadsOwnCompany, _enlistmentRelease.Of(_enlistment));
    }

    [Theory]
    [InlineData(Dignity.Gentleman)]
    [InlineData(Dignity.Esquire)]
    [InlineData(Dignity.Knight)]
    public void Of_IsNull_WhenTheSoldierHasRisenButCouldStillEnlist(Dignity rank)
    {
        _rig.StandingLadder.Place("hero", rank, 5f);

        Assert.Null(_enlistmentRelease.Of(_enlistment));
    }

    [Fact]
    public void Of_IsLeadsOwnCompany_BeforeWarOrRealm()
    {
        _rig.StandingLadder.Place("hero", Dignity.Baron, 5f);
        _rig.World.RealmByClan["hero-house"] = "york";
        _rig.World.RealmByClan["lord-house"] = "lancaster";
        _rig.World.SetAtWar("lord-house", "hero-house");

        Assert.Equal(EnlistmentDay.LeadsOwnCompany, _enlistmentRelease.Of(_enlistment));
    }

    [Fact]
    public void Of_IsLordDied_BeforeLeadsOwnCompany()
    {
        _rig.StandingLadder.Place("hero", Dignity.Baron, 5f);
        _rig.World.DeadHeroes.Add("lord");

        Assert.Equal(EnlistmentDay.LordDied, _enlistmentRelease.Of(_enlistment));
    }

    [Fact]
    public void Of_IsLeadsOwnCompany_ForExactlyTheDegreesEnlistingRefusesAsTooGreat()
    {
        foreach (Dignity rank in System.Enum.GetValues(typeof(Dignity)))
        {
            var rig = new Rig();
            rig.World.AddHouse("hero-house", "hero");
            rig.World.AddHouse("lord-house", "lord");
            rig.StandingLadder.Place("hero", rank, 1f);
            var enlistmentRelease = new EnlistmentRelease(
                rig.World, rig.World, rig.World, rig.World, rig.StandingLadder, rig.ServiceRules);

            bool released = enlistmentRelease.Of(_enlistment) == EnlistmentDay.LeadsOwnCompany;
            bool refused = rig.Enlist.Execute("hero", "lord", "lord-house", 2f) == EnlistResult.TooGreat;

            Assert.Equal(refused, released);
        }
    }

    [Fact]
    public void Of_IsNull_WhenTheSoldierIsOfNoHouse()
    {
        var houseless = new Enlistment("nobody", "lord", "lord-house", 1f, 1f, 0);
        _rig.World.RealmByClan["lord-house"] = "york";

        Assert.Null(_enlistmentRelease.Of(houseless));
    }
}

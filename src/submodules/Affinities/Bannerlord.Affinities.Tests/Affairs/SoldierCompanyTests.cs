using Bannerlord.Affinities.Affairs;
using Xunit;

namespace Bannerlord.Affinities.Tests.AffairsTests;

public class SoldierCompanyTests
{
    private sealed class FakePlayerRealm : IPlayerRealm
    {
        public string? RealmId { get; set; }
        public bool Mercenary { get; set; }
        public List<string> Calls { get; } = new();

        public string? CurrentRealmId() => RealmId;

        public bool ServesForWages() => Mercenary;

        public void HireAsMercenaryOf(string realmId)
        {
            Calls.Add("hire " + realmId);
            RealmId = realmId;
            Mercenary = true;
        }

        public void SwearTo(string realmId)
        {
            Calls.Add("swear " + realmId);
            Mercenary = false;
        }

        public void LeaveHire()
        {
            Calls.Add("leave");
            RealmId = null;
            Mercenary = false;
        }
    }

    private readonly FakePlayerRealm _realm = new();
    private readonly SoldierCompany _company;

    public SoldierCompanyTests()
    {
        _company = new SoldierCompany(_realm);
    }

    [Fact]
    public void Leave_EndsTheHire_WhenHeIsStillHiredIntoTheRealmItJoinedHimTo()
    {
        _company.HireInto("kingdom_a");

        _company.Leave();

        Assert.Equal(new[] { "hire kingdom_a", "leave" }, _realm.Calls);
    }

    [Fact]
    public void Leave_LeavesAnotherRealmsContractAlone_WhenHeSignedWithAnotherSince()
    {
        _company.HireInto("kingdom_a");
        _realm.RealmId = "kingdom_b";

        _company.Leave();

        Assert.Equal(new[] { "hire kingdom_a" }, _realm.Calls);
    }

    [Fact]
    public void Leave_DoesNothing_WhenTheRealmItJoinedHimToIsGone()
    {
        _company.HireInto("kingdom_a");
        _realm.RealmId = null;
        _realm.Mercenary = false;

        _company.Leave();

        Assert.Equal(new[] { "hire kingdom_a" }, _realm.Calls);
    }

    [Fact]
    public void Leave_ForgetsTheRealm_WhenItDidNotActOnIt()
    {
        _company.HireInto("kingdom_a");
        _realm.RealmId = "kingdom_b";
        _company.Leave();
        _realm.RealmId = "kingdom_a";

        _company.Leave();

        Assert.Equal(new[] { "hire kingdom_a" }, _realm.Calls);
    }

    [Fact]
    public void StayInRealm_SwearsHimToTheRealmItJoinedHimTo()
    {
        _company.HireInto("kingdom_a");

        _company.StayInRealm();

        Assert.Equal(new[] { "hire kingdom_a", "swear kingdom_a" }, _realm.Calls);
    }

    [Fact]
    public void StayInRealm_DoesNotSwearHimToAnotherRealm_WhenHeSignedWithAnotherSince()
    {
        _company.HireInto("kingdom_a");
        _realm.RealmId = "kingdom_b";

        _company.StayInRealm();

        Assert.Equal(new[] { "hire kingdom_a" }, _realm.Calls);
    }

    [Fact]
    public void HireInto_HiresNobody_WhenHeAlreadyHasARealm()
    {
        _realm.RealmId = "kingdom_b";

        _company.HireInto("kingdom_a");
        _company.Leave();

        Assert.Empty(_realm.Calls);
    }

    [Fact]
    public void Read_ActsOnTheSavedRealm_WhenTheSaveNamesOne()
    {
        _company.HireInto("kingdom_a");
        List<string> saved = _company.Write();
        var loaded = new SoldierCompany(_realm);

        loaded.Read(saved);
        loaded.Leave();

        Assert.Equal(new[] { "hire kingdom_a", "leave" }, _realm.Calls);
    }

    [Theory]
    [InlineData("1")]
    [InlineData("0")]
    public void Read_ActsOnNothing_WhenTheSaveIsFromBeforeRealmsWereKept(string oldLine)
    {
        _realm.RealmId = "kingdom_a";
        _realm.Mercenary = true;

        _company.Read(new List<string> { oldLine });
        _company.Leave();
        _company.StayInRealm();

        Assert.Empty(_realm.Calls);
    }

    [Fact]
    public void Write_SavesNoRealm_WhenNoneWasJoined()
    {
        Assert.Equal(new[] { "0" }, _company.Write());
    }
}

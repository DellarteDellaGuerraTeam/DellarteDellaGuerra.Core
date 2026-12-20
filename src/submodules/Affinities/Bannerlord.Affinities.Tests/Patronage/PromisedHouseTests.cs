using Bannerlord.Affinities.Domain.Patronage;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.PatronageTests;

public class PromisedHouseTests
{
    private static readonly Promise Word = new("war-1:hero", "patron", "hero", "clan", "barony-1", "war-1", 5f);

    private readonly Rig _rig = new();

    public PromisedHouseTests()
    {
        _rig.World.RealmByClan["patron"] = "scotland";
    }

    [Fact]
    public void CanTake_IsTrue_WhenTheHeroLivesAndHisHouseIsSwornToThePatronsRealm()
    {
        _rig.World.RealmByClan["clan"] = "scotland";

        Assert.True(_rig.PromisedHouse.CanTake(Word));
    }

    [Fact]
    public void CanTake_IsTrue_WhenTheHouseIsSwornToNoRealm()
    {
        Assert.True(_rig.PromisedHouse.CanTake(Word));
    }

    [Fact]
    public void CanTake_IsTrue_WhenTheHouseOnlyServesAnotherRealmForPay()
    {
        _rig.World.RealmByClan["clan"] = "england";
        _rig.World.Mercenaries.Add("clan");

        Assert.True(_rig.PromisedHouse.CanTake(Word));
    }

    [Fact]
    public void CanTake_IsFalse_WhenTheHouseIsSwornToAnotherRealm()
    {
        _rig.World.RealmByClan["clan"] = "england";

        Assert.False(_rig.PromisedHouse.CanTake(Word));
    }

    [Fact]
    public void CanTake_IsFalse_WhenTheHeroIsDead()
    {
        _rig.World.DeadHeroes.Add("hero");

        Assert.False(_rig.PromisedHouse.CanTake(Word));
    }

    [Fact]
    public void CanTake_IsFalse_WhenTheHouseNoLongerStands()
    {
        _rig.World.FallenHouses.Add("clan");

        Assert.False(_rig.PromisedHouse.CanTake(Word));
    }
}

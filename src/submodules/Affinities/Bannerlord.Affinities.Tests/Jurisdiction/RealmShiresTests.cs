using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.JurisdictionTests;

public class RealmShiresTests
{
    private readonly Rig _rig = new();

    public RealmShiresTests()
    {
        _rig.World.RealmByClan["house"] = "england";
        _rig.World.RealmByClan["york"] = "england";
        _rig.World.RealmByClan["stewart"] = "scotland";
    }

    [Fact]
    public void Of_ListsTheShiresWhoseCrownIsOfTheHousesRealm()
    {
        ShireFixtures.Govern(_rig, ShireFixtures.Royal("kent", "york"), ShireFixtures.Royal("fife", "stewart"));

        IReadOnlyList<Shire> shires = _rig.RealmShires.Of("house");

        Assert.Equal("kent", Assert.Single(shires).Id);
    }

    [Fact]
    public void Of_ListsTheShiresInTheOrderOfTheirNames()
    {
        ShireFixtures.Govern(
            _rig,
            ShireFixtures.Royal("surrey", "york"),
            ShireFixtures.Royal("essex", "york"),
            ShireFixtures.Royal("kent", "york"));

        IReadOnlyList<Shire> shires = _rig.RealmShires.Of("house");

        Assert.Equal(new[] { "essex", "kent", "surrey" }, shires.Select(shire => shire.Id));
    }

    [Fact]
    public void Of_ListsALibertyOfTheChurchAndACountyPalatine_WhenTheyLieInTheRealm()
    {
        ShireFixtures.Govern(
            _rig,
            ShireFixtures.Ecclesiastical("durham", "york", "see_durham", "the Bishop of Durham"),
            ShireFixtures.Palatine("chester", "york", "stanley"));

        IReadOnlyList<Shire> shires = _rig.RealmShires.Of("house");

        Assert.Equal(new[] { "chester", "durham" }, shires.Select(shire => shire.Id));
    }

    [Fact]
    public void Of_IsEmpty_WhenTheHouseIsOfNoRealm()
    {
        ShireFixtures.Govern(_rig, ShireFixtures.Royal("kent", "york"));

        IReadOnlyList<Shire> shires = _rig.RealmShires.Of("wanderer");

        Assert.Empty(shires);
    }

    [Fact]
    public void Of_LeavesOutAShireThatHasNoCrown()
    {
        ShireFixtures.Govern(_rig, ShireFixtures.Royal("kent", "york"), ShireFixtures.Royal("waste", null));

        IReadOnlyList<Shire> shires = _rig.RealmShires.Of("house");

        Assert.Equal("kent", Assert.Single(shires).Id);
    }
}

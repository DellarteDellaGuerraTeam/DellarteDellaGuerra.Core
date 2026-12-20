using Bannerlord.Affinities.Domain.Talk;
using Bannerlord.Affinities.Tests.Fakes;
using Bannerlord.Affinities.Tests.JurisdictionTests;
using Xunit;

namespace Bannerlord.Affinities.Tests.TalkTests;

public class NewsOfTheRealmTests
{
    private const string Player = "player";

    private readonly Rig _rig = new();

    private void Told(int serial, string shireId, string realmId = "england", string houseId = "beaumont", string? otherHouseId = "lancaster") =>
        _rig.Rumours.Add(new Rumour(serial, serial, RumourKind.LiveryTaken, houseId, otherHouseId, ShireId: shireId, RealmId: realmId));

    [Fact]
    public void OfTheRealm_TellsTheNewestRumourOfTheShireFirst_ThenTheNewestOfTheRealm()
    {
        Told(1, "warwick");
        Told(2, "kent");
        Told(3, "kent");

        Assert.Equal(1, _rig.NewsOfTheRealm.OfTheRealm("england", "warwick", Player)!.Serial);
        Assert.Equal(3, _rig.NewsOfTheRealm.OfTheRealm("england", "essex", Player)!.Serial);
    }

    [Fact]
    public void OfTheRealm_TellsTheNextRumour_OnceTheFirstIsHeard()
    {
        Told(1, "warwick");
        Told(2, "warwick");

        _rig.NewsOfTheRealm.Hear(_rig.NewsOfTheRealm.OfTheRealm("england", "warwick", Player)!);

        Assert.Equal(1, _rig.NewsOfTheRealm.OfTheRealm("england", "warwick", Player)!.Serial);
    }

    [Fact]
    public void OfTheRealm_IsNull_WhenEveryRumourOfTheRealmIsHeard()
    {
        Told(1, "warwick");
        _rig.HeardRumours.Hear(1);

        Assert.Null(_rig.NewsOfTheRealm.OfTheRealm("england", "warwick", Player));
    }

    [Fact]
    public void OfTheRealm_LeavesOutTheRumoursOfAnotherRealm()
    {
        Told(1, "fife", realmId: "scotland");

        Assert.Null(_rig.NewsOfTheRealm.OfTheRealm("england", "fife", Player));
    }

    [Fact]
    public void OfTheRealm_LeavesOutTheDoingsOfThePlayersOwnHouse()
    {
        Told(1, "warwick", houseId: Player);
        Told(2, "warwick", otherHouseId: Player);

        Assert.Null(_rig.NewsOfTheRealm.OfTheRealm("england", "warwick", Player));
    }

    [Fact]
    public void OfTheRealm_LeavesOutAChangeOfLivery_AwayFromThePlayersHouse()
    {
        _rig.Rumours.Add(new Rumour(1, 1f, RumourKind.LiveryChanged, "beaumont", "warwick", ThingId: Player, ShireId: "warwick", RealmId: "england"));

        Assert.Null(_rig.NewsOfTheRealm.OfTheRealm("england", "warwick", Player));
    }

    [Fact]
    public void OfTheRealm_LeavesOutTheRumoursOfAHouseThatIsNoMore_AndCountsThemHeard()
    {
        Told(1, "warwick");
        Told(2, "warwick", otherHouseId: "fallen");
        _rig.World.FallenHouses.Add("fallen");

        Assert.Equal(1, _rig.NewsOfTheRealm.OfTheRealm("england", "warwick", Player)!.Serial);
        Assert.True(_rig.HeardRumours.HasHeard(2));
        Assert.False(_rig.HeardRumours.HasHeard(1));
    }

    [Fact]
    public void OfTheRealm_TellsTheRumoursOfASee_ThoughASeeIsNoHouseOfTheMap()
    {
        ShireFixtures.Govern(_rig, ShireFixtures.Ecclesiastical("warwick", "lancaster", "see_coventry", "Coventry", ShireFixtures.Village("stoneleigh")));
        _rig.World.FallenHouses.Add("see_coventry");
        Told(1, "warwick", houseId: "see_coventry", otherHouseId: null);

        Assert.Equal(1, _rig.NewsOfTheRealm.OfTheRealm("england", "warwick", Player)!.Serial);
    }

    [Fact]
    public void OfTheShire_TellsOnlyTheRumoursOfThatShire()
    {
        Told(1, "warwick");
        Told(2, "kent");

        Assert.Equal(1, _rig.NewsOfTheRealm.OfTheShire("warwick", Player)!.Serial);
        Assert.Null(_rig.NewsOfTheRealm.OfTheShire("essex", Player));
    }

    [Fact]
    public void OfTheShire_DoesNotMarkTheRumourHeard_UntilItIsTold()
    {
        Told(1, "warwick");

        _rig.NewsOfTheRealm.OfTheShire("warwick", Player);

        Assert.False(_rig.HeardRumours.HasHeard(1));
    }
}

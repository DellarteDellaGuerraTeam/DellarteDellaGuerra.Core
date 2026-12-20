using Bannerlord.Affinities.Domain.Talk;
using Bannerlord.Affinities.Tests.Fakes;
using Bannerlord.Affinities.Tests.JurisdictionTests;
using Xunit;

namespace Bannerlord.Affinities.Tests.TalkTests;

public class TalkOfTheShireTests
{
    private readonly Rig _rig = new();

    public TalkOfTheShireTests()
    {
        ShireFixtures.Govern(_rig, ShireFixtures.Royal("warwick", "lancaster", ShireFixtures.Town("warwick_town"), ShireFixtures.Village("stoneleigh")));
        _rig.World.RealmByClan["lancaster"] = "england";
        _rig.World.RealmByClan["beaumont"] = "england";
        _rig.World.RealmByClan["douglas"] = "scotland";
    }

    [Fact]
    public void Spread_WritesTheRumour_WithTheShireOfItsPlaceAndTheRealmOfItsHouse()
    {
        _rig.TalkOfTheShire.Spread(RumourKind.ManorBought, 3f, "beaumont", placeId: "stoneleigh", thingId: "hall");

        Rumour rumour = Assert.Single(_rig.Rumours.Rumours);
        Assert.Equal(new Rumour(1, 3f, RumourKind.ManorBought, "beaumont", null, "stoneleigh", "hall", "warwick", "england"), rumour);
    }

    [Fact]
    public void Spread_FindsTheShire_WhenThePlaceIsTheShireItself()
    {
        _rig.TalkOfTheShire.Spread(RumourKind.OfficeVacant, 3f, "lancaster", placeId: "warwick", thingId: "warwick:Sheriff");

        Assert.Equal("warwick", _rig.Rumours.Rumours[0].ShireId);
    }

    [Fact]
    public void Spread_TakesTheRealmOfTheOtherHouse_WhenTheHouseHasNone()
    {
        _rig.TalkOfTheShire.Spread(RumourKind.LiveryTaken, 3f, "nobody_of_a_realm", "douglas");

        Assert.Equal("scotland", _rig.Rumours.Rumours[0].RealmId);
    }

    [Fact]
    public void Spread_TakesTheRealmOfTheShiresCrown_WhenNeitherHouseHasOne()
    {
        _rig.TalkOfTheShire.Spread(RumourKind.OfficeVacant, 3f, "see_coventry", placeId: "stoneleigh", thingId: "o");

        Assert.Equal("england", _rig.Rumours.Rumours[0].RealmId);
    }

    [Fact]
    public void Spread_ForgetsTheOldest_WhenMoreThanSixtyAreTold()
    {
        for (int day = 0; day < 65; day++)
        {
            _rig.TalkOfTheShire.Spread(RumourKind.LiveryTaken, day, "beaumont", "lancaster");
        }

        Assert.Equal(60, _rig.Rumours.Rumours.Count);
        Assert.Equal(6, _rig.Rumours.Rumours[0].Serial);
        Assert.Equal(65, _rig.Rumours.Rumours[59].Serial);
    }

    [Fact]
    public void Spread_LetsAKindDrop_WhenTheDayHasHadFourOfIt()
    {
        for (int index = 0; index < 10; index++)
        {
            _rig.TalkOfTheShire.Spread(RumourKind.OfficeGiven, 4.5f, "beaumont", "lancaster", "stoneleigh", "o" + index);
        }

        _rig.TalkOfTheShire.Spread(RumourKind.ManorBought, 4.7f, "beaumont", placeId: "stoneleigh", thingId: "hall");
        _rig.TalkOfTheShire.Spread(RumourKind.OfficeGiven, 5.1f, "beaumont", "lancaster", "stoneleigh", "next_day");

        Assert.Equal(4, _rig.Rumours.Rumours.Count(rumour => rumour.Kind == RumourKind.OfficeGiven && rumour.Day < 5f));
        Assert.Contains(_rig.Rumours.Rumours, rumour => rumour.Kind == RumourKind.ManorBought);
        Assert.Contains(_rig.Rumours.Rumours, rumour => rumour.ThingId == "next_day");
    }

    [Fact]
    public void Spread_LetsAllKindsDrop_WhenTheDayHasHadTwenty()
    {
        foreach (RumourKind kind in Enum.GetValues<RumourKind>())
        {
            for (int index = 0; index < 4; index++)
            {
                _rig.TalkOfTheShire.Spread(kind, 4.5f, "beaumont", "lancaster", "stoneleigh", "o" + index);
            }
        }

        Assert.Equal(20, _rig.Rumours.Rumours.Count);
    }

    [Fact]
    public void Spread_KeepsTheNewsOfTheDayBefore_ThroughTheBusiestDay()
    {
        _rig.TalkOfTheShire.Spread(RumourKind.ManorBought, 3.2f, "beaumont", placeId: "stoneleigh", thingId: "yesterday");

        foreach (RumourKind kind in Enum.GetValues<RumourKind>())
        {
            for (int index = 0; index < 8; index++)
            {
                _rig.TalkOfTheShire.Spread(kind, 4.5f, "beaumont", "lancaster", "stoneleigh", "o" + index);
            }
        }

        Assert.Contains(_rig.Rumours.Rumours, rumour => rumour.ThingId == "yesterday");
    }
}

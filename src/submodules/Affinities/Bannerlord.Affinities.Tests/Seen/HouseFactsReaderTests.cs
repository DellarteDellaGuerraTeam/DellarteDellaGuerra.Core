using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Seen;
using Bannerlord.Affinities.Tests.Fakes;
using Bannerlord.Affinities.Tests.JurisdictionTests;
using Xunit;

namespace Bannerlord.Affinities.Tests.SeenTests;

public class HouseFactsReaderTests
{
    private const string Player = "player_faction";

    private readonly Rig _rig = new();
    private readonly HouseFactsReader _houseFactsReader;

    public HouseFactsReaderTests()
    {
        _houseFactsReader = new SeenParts(_rig).HouseFactsReader;
        ShireFixtures.Govern(_rig, ShireFixtures.Royal("kent", "york"));
    }

    private void Retain(string retainerClanId, string lordClanId) =>
        _rig.Indentures.Save(new Indenture(retainerClanId, lordClanId, 0, 0f));

    [Fact]
    public void Read_NamesTheLordWhoseLiveryTheHouseWears()
    {
        Retain("beaumont", "warwick");

        HouseFacts house = _houseFactsReader.Read("beaumont", Player);

        Assert.Equal("warwick", house.LordName);
        Assert.Empty(house.RetainerNames);
    }

    [Fact]
    public void Read_NamesEveryHouseTheLordRetains()
    {
        Retain("beaumont", "warwick");
        Retain("clinton", "warwick");

        HouseFacts house = _houseFactsReader.Read("warwick", Player);

        Assert.Null(house.LordName);
        Assert.Equal(new[] { "beaumont", "clinton" }, house.RetainerNames);
    }

    [Fact]
    public void Read_ListsTheOfficesGreatestFirst_ByTheirFee()
    {
        _rig.Offices.Save(new Office("kent:JusticeOfThePeace", OfficeKind.JusticeOfThePeace, "kent", "kent", "beaumont"));
        _rig.Offices.Save(new Office("kent:Sheriff", OfficeKind.Sheriff, "kent", "kent", "beaumont"));

        HouseFacts house = _houseFactsReader.Read("beaumont", Player);

        Assert.Equal(new[] { "Sheriff of kent", "Justice of the Peace of kent" }, house.OfficeNames);
    }

    [Fact]
    public void Read_GivesTheDegreeAndTheNameForGoodLordshipInItsBand()
    {
        ShireFixtures.AddHouseOfRank(_rig, "beaumont", Dignity.Esquire);
        _rig.GoodLordship.Shift("beaumont", 40);

        HouseFacts house = _houseFactsReader.Read("beaumont", Player);

        Assert.Equal(Dignity.Esquire, house.Degree);
        Assert.Equal(Repute.Great, house.Repute);
    }

    [Fact]
    public void Read_KnowsTheHouseThatRulesARealm()
    {
        _rig.World.Sovereigns.Add("york");

        Assert.True(_houseFactsReader.Read("york", Player).RulesARealm);
    }

    [Fact]
    public void Read_CallsThePlayersLordYourLord()
    {
        Retain(Player, "warwick");

        Assert.Equal(Circle.YourLord, _houseFactsReader.Read("warwick", Player).Circle);
    }

    [Fact]
    public void Read_CallsAHouseThePlayerRetainsYourRetainer()
    {
        Retain("beaumont", Player);

        Assert.Equal(Circle.YourRetainer, _houseFactsReader.Read("beaumont", Player).Circle);
    }

    [Fact]
    public void Read_CallsAHouseOfTheSameLordOfYourAffinity()
    {
        Retain(Player, "warwick");
        Retain("beaumont", "warwick");

        Assert.Equal(Circle.OfYourAffinity, _houseFactsReader.Read("beaumont", Player).Circle);
    }

    [Fact]
    public void Read_FindsNoBond_WhenNeitherHouseWearsALivery()
    {
        Assert.Equal(Circle.None, _houseFactsReader.Read("beaumont", Player).Circle);
    }

    [Fact]
    public void Read_KnowsThePlayersOwnHouse()
    {
        Assert.Equal(Circle.Yourself, _houseFactsReader.Read(Player, Player).Circle);
    }
}

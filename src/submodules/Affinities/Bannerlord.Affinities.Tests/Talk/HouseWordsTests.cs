using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Patronage.Port;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Tests.Fakes;
using Bannerlord.Affinities.Tests.JurisdictionTests;
using Xunit;

namespace Bannerlord.Affinities.Tests.TalkTests;

public class HouseWordsTests
{
    private const string Player = "player";

    private readonly Rig _rig = new();
    private readonly TalkWordsParts _parts;
    private readonly HouseWords _houseWords = new();

    public HouseWordsTests()
    {
        _parts = new TalkWordsParts(_rig);
        ShireFixtures.Govern(_rig, ShireFixtures.Royal("Warwickshire", "lancaster", ShireFixtures.Village("kenilworth")));
    }

    private string Answer(string clanId) => _houseWords.Answer(_parts.HouseFactsReader.Read(clanId, Player));

    [Fact]
    public void Answer_NamesHisLord_HisOfficesOfWhoseGift_AndTheHousesThatWearHisBadge()
    {
        _rig.Indentures.Save(new Indenture("beaumont", "warwick", 3500, 0f));
        _rig.Offices.Save(new Office("kenilworth:Bailiff", OfficeKind.Bailiff, "kenilworth", "Warwickshire", "beaumont", "clarence"));
        _rig.Indentures.Save(new Indenture("grey", "beaumont", 2000, 0f));

        Assert.Equal(
            "I wear warwick's livery. My house is Bailiff of kenilworth, of clarence's gift. One house wears my badge: grey.",
            Answer("beaumont"));
    }

    [Fact]
    public void Answer_SaysHeIsNoMansMan_HoldsNoOffice_AndCountsTheHousesPastThree()
    {
        foreach (string retainer in new[] { "a", "b", "c", "d", "e" })
        {
            _rig.Indentures.Save(new Indenture(retainer, "warwick", 2000, 0f));
        }

        Assert.Equal(
            "I am no man's man. My house holds no office. 5 houses wear my badge: a, b, c and 2 more.",
            Answer("warwick"));
    }

    [Fact]
    public void Answer_SaysHeRules_WhenHisHouseRulesARealm()
    {
        _rig.World.Sovereigns.Add("lancaster");

        Assert.StartsWith("I rule, and wear no man's livery. My house holds no office. No house wears my badge.", Answer("lancaster"));
    }

    [Fact]
    public void Answer_EndsOnTheBond_WhenTheyWearTheSameBadge()
    {
        _rig.Indentures.Save(new Indenture("beaumont", "warwick", 3500, 0f));
        _rig.Indentures.Save(new Indenture(Player, "warwick", 2000, 0f));

        Assert.EndsWith("We wear the same badge, you and I.", Answer("beaumont"));
    }

    [Fact]
    public void Answer_EndsOnTheBond_WhenThePlayerIsHisLordOrHisMan()
    {
        _rig.Indentures.Save(new Indenture("beaumont", Player, 3500, 0f));
        _rig.Indentures.Save(new Indenture(Player, "warwick", 2000, 0f));

        Assert.EndsWith("I am your man.", Answer("beaumont"));
        Assert.EndsWith("And you are my man.", Answer("warwick"));
    }

    [Fact]
    public void Answer_WarnsThePlayer_WhenTheirLordsAreAtFeud()
    {
        _rig.Indentures.Save(new Indenture("beaumont", "warwick", 3500, 0f));
        _rig.Indentures.Save(new Indenture(Player, "willoughby", 2000, 0f));
        _rig.World.AddFeud("willoughby", new Feud("war1", "warwick"));

        Assert.EndsWith("Your lord and mine are at feud. Mind how you ride.", Answer("beaumont"));
    }

    [Fact]
    public void Answer_NeverNamesThePlayersHouseToHisFace_AmongTheHousesOfHisBadge()
    {
        foreach (string retainer in new[] { "fitzhugh", Player, "sutton" })
        {
            _rig.Indentures.Save(new Indenture(retainer, "warwick", 2000, 0f));
        }

        Assert.Equal(
            "I am no man's man. My house holds no office. 2 houses wear my badge beside your own: fitzhugh and sutton. "
            + "And you are my man.",
            Answer("warwick"));
    }

    [Fact]
    public void Answer_SpeaksOfThePlayerAsHisLord_AndOfAnOfficeOfThePlayersGift_ToHisFace()
    {
        _rig.Indentures.Save(new Indenture("beaumont", Player, 3500, 0f));
        _rig.Offices.Save(new Office("kenilworth:Bailiff", OfficeKind.Bailiff, "kenilworth", "Warwickshire", "beaumont", Player));

        Assert.Equal(
            "I wear your livery. My house is Bailiff of kenilworth, of your gift. No house wears my badge. I am your man.",
            Answer("beaumont"));
    }

    [Fact]
    public void Answer_SaysWhoseFeudItIs_WhenOneSideHasNoLord()
    {
        _rig.Indentures.Save(new Indenture("beaumont", "warwick", 3500, 0f));
        _rig.World.AddFeud("warwick", new Feud("war1", Player));

        Assert.EndsWith("My lord is at feud with you. Mind how you ride.", Answer("beaumont"));
    }
}

using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Estates;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Tests.Fakes;
using Bannerlord.Affinities.Tests.JurisdictionTests;
using Xunit;

namespace Bannerlord.Affinities.Tests.TalkTests;

public class ShireWordsTests
{
    private readonly Rig _rig = new();
    private readonly TalkWordsParts _parts;
    private readonly ShireWords _shireWords = new();

    public ShireWordsTests()
    {
        _parts = new TalkWordsParts(_rig);
        ShireFixtures.Govern(
            _rig,
            ShireFixtures.Royal("Warwickshire", "lancaster", ShireFixtures.Town("warwick_town"), ShireFixtures.Village("kenilworth")));
        _rig.Offices.Save(new Office("Warwickshire:Sheriff", OfficeKind.Sheriff, "Warwickshire", "Warwickshire", "beaumont", "lancaster"));
        _rig.Offices.Save(new Office("Warwickshire:JusticeOfThePeace", OfficeKind.JusticeOfThePeace, "Warwickshire", "Warwickshire"));
    }

    [Fact]
    public void Answer_NamesTheGovernmentTheOfficersAndTheDominantHouseWithTheNextTwo()
    {
        _rig.World.LordBySettlement["warwick_town"] = "warwick";
        _rig.Manors.Save(new Manor("hall", "Hall", "kenilworth", "grey", 1200, false));
        _rig.Indentures.Save(new Bannerlord.Affinities.Domain.Retaining.Indenture("beaumont", "warwick", 3500, 0f));
        _rig.Indentures.Save(new Bannerlord.Affinities.Domain.Retaining.Indenture("grey", "warwick", 2000, 0f));

        string said = _shireWords.Answer(_parts.ShireFactsReader.Read("Warwickshire"));

        Assert.Equal(
            "Warwickshire is a royal shire, governed by lancaster. Its sheriff is beaumont, and its justice's place stands empty. "
            + "warwick is the greatest power there; next come beaumont and grey.",
            said);
    }

    [Fact]
    public void Answer_SpeaksOfThePlayersOwnHouse_ToHisFace()
    {
        _rig.World.LordBySettlement["warwick_town"] = "warwick";
        _rig.Offices.Save(new Office("Warwickshire:Sheriff", OfficeKind.Sheriff, "Warwickshire", "Warwickshire", "player", "lancaster"));
        _rig.Manors.Save(new Manor("hall", "Hall", "kenilworth", "player", 1200, false));

        string said = _shireWords.Answer(_parts.ShireFactsReader.Read("Warwickshire", "player"));

        Assert.Contains("You are its sheriff, and its justice's place stands empty.", said);
        Assert.DoesNotContain("player", said);
    }

    [Fact]
    public void Answer_SpeaksOfThePlayersHouseAmongThePowers_AsYourHouse()
    {
        var greatest = new ShireFacts("Kent", "a royal shire", "lancaster", null, null, ShireWords.YourHouse, new[] { "neville" });
        var next = new ShireFacts("Kent", "a royal shire", "lancaster", null, null, "percy", new[] { ShireWords.YourHouse, "neville" });

        Assert.EndsWith("Your house is the greatest power there; next comes neville.", _shireWords.Answer(greatest));
        Assert.EndsWith("percy is the greatest power there; next come your house and neville.", _shireWords.Answer(next));
    }

    [Fact]
    public void Answer_SaysNextComes_WhenOneHouseFollowsTheGreatest()
    {
        var facts = new ShireFacts("Kent", "a royal shire", "lancaster", "neville", "grey", "percy", new[] { "neville" });

        Assert.EndsWith("percy is the greatest power there; next comes neville.", _shireWords.Answer(facts));
    }

    [Fact]
    public void Answer_SpeaksOfTheDominantHouse_WithoutHeOrShe()
    {
        var facts = new ShireFacts("Kent", "a royal shire", "lancaster", null, null, "percy", Array.Empty<string>());

        Assert.Equal(
            "Kent is a royal shire, governed by lancaster. Its sheriff's and its justice's places stand empty. "
            + "percy is the greatest power there, and none can stand against that house.",
            _shireWords.Answer(facts));
    }

    [Fact]
    public void Answer_NamesTheGreatestThree_WhenNoHouseRules()
    {
        var facts = new ShireFacts("Kent", "a royal shire", "lancaster", null, "neville", null, new[] { "percy", "neville", "grey" });

        Assert.Equal(
            "Kent is a royal shire, governed by lancaster. Its sheriff's place stands empty, and its justice of the peace neville. "
            + "No house rules it; the greatest there are percy, neville and grey.",
            _shireWords.Answer(facts));
    }

    [Fact]
    public void Answer_SaysHeCannotTell_WhenTheyStandInNoShire()
    {
        Assert.Equal("I could not tell you whose country this is.", _shireWords.Answer(_parts.ShireFactsReader.Read(null)));
    }
}

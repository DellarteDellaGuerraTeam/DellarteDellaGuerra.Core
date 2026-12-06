using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Cheats;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Tests.Fakes;
using Bannerlord.Affinities.Tests.JurisdictionTests;
using Xunit;

namespace Bannerlord.Affinities.Tests.CheatsTests;

public class SurveyConsoleTests
{
    private readonly Rig _rig = new();
    private readonly SurveyConsole _surveyConsole;

    public SurveyConsoleTests()
    {
        var campaignLookup = new CampaignLookup();
        _rig.World.AddHouse("clan_percy", "percy");
        ShireFixtures.Govern(_rig, ShireFixtures.Ecclesiastical("durham", "york", "see_durham", "the Bishop of Durham"));
        _surveyConsole = new SurveyConsole(
            _rig.ShireMap, _rig.RegionalPower, _rig.Manors, _rig.Offices, _rig.Indentures, _rig.Affinity,
            _rig.GoodLordship, _rig.DignityRoll, _rig.AccountBook,
            new Names(campaignLookup, _rig.ShireMap, new PlaceNames()),
            new KnownIds(campaignLookup, _rig.World, _rig.ShireMap));
    }

    [Fact]
    public void Affinities_RefusesAnIdThatNamesNoHouse_RatherThanReadingItAsAHouseAtFifty()
    {
        string answer = _surveyConsole.Affinities(new List<string> { "player" });

        Assert.Equal("No house called 'player'.", answer);
    }

    [Fact]
    public void Affinities_ReadsTheHouse_WhenTheIdNamesOne()
    {
        string answer = _surveyConsole.Affinities(new List<string> { "clan_percy" });

        Assert.Equal("clan_percy | degree Knight | lord - | good lordship 50 | retainers ", answer);
    }

    [Fact]
    public void Accounts_RefusesAnIdThatNamesNeitherAHouseNorASee()
    {
        string answer = _surveyConsole.Accounts(new List<string> { "player" });

        Assert.Equal("No house or see called 'player'.", answer);
    }

    [Theory]
    [InlineData("clan_percy")]
    [InlineData("see_durham")]
    public void Accounts_SaysTheBookHasNoLinesAndIsNotYetDrawnUp_ForAHouseOrASeeWithNone(string id)
    {
        string answer = _surveyConsole.Accounts(new List<string> { id });

        Assert.Equal(id + " has no lines in the book, which is not yet drawn up.", answer);
    }
}

using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Seen;
using Xunit;

namespace Bannerlord.Affinities.Tests.SeenTests;

public class HouseRecordWordsTests
{
    private readonly HouseRecordWords _houseRecordWords = new();

    private static HouseSeen House(
        Dignity degree = Dignity.Knight, bool rules = false, string? lordName = null, string[]? retainers = null,
        string[]? offices = null, Repute repute = Repute.Middling) =>
        new("Beaumont", degree, rules, lordName, retainers ?? new string[0], offices ?? new string[0], repute, Circle.None);

    private static string TextOf(IReadOnlyList<MapLine> lines, string label) => lines.Single(line => line.Label == label).Text;

    [Fact]
    public void ForHouse_GivesDegreeLordRetainersOfficesAndGoodLordship_InThatOrder()
    {
        IReadOnlyList<MapLine> lines = _houseRecordWords.ForHouse(House());

        Assert.Equal(new[] { "Degree:", "Lord:", "Retains:", "Offices:", "Good lordship:" }, lines.Select(line => line.Label));
        Assert.Equal("Knight", TextOf(lines, "Degree:"));
    }

    [Fact]
    public void ForHouse_SaysWhoseBadgeTheHouseWears()
    {
        Assert.Equal("wears the badge of Warwick", TextOf(_houseRecordWords.ForHouse(House(lordName: "Warwick")), "Lord:"));
    }

    [Fact]
    public void ForHouse_SaysARulerWearsNoLordsLivery()
    {
        Assert.Equal("rules the realm, wears no lord's livery", TextOf(_houseRecordWords.ForHouse(House(Dignity.King, rules: true)), "Lord:"));
    }

    [Fact]
    public void ForHouse_NamesThreeRetainersAndCountsTheRest()
    {
        IReadOnlyList<MapLine> lines = _houseRecordWords.ForHouse(House(retainers: new[] { "Percy", "Neville", "Grey", "Clifford", "Dacre" }));

        Assert.Equal("Percy, Neville, Grey and 2 more", TextOf(lines, "Retains:"));
    }

    [Fact]
    public void ForHouse_NamesTwoOfficesAndCountsTheRest()
    {
        IReadOnlyList<MapLine> lines = _houseRecordWords.ForHouse(House(offices: new[] { "Sheriff of Kent", "Steward of Dover", "Bailiff of Ash" }));

        Assert.Equal("Sheriff of Kent, Steward of Dover and 1 more", TextOf(lines, "Offices:"));
    }

    [Fact]
    public void ForHouse_SaysWhenTheHouseRetainsNobodyAndHoldsNoOffice()
    {
        IReadOnlyList<MapLine> lines = _houseRecordWords.ForHouse(House());

        Assert.Equal("no house", TextOf(lines, "Retains:"));
        Assert.Equal("none", TextOf(lines, "Offices:"));
    }

    [Theory]
    [InlineData(Repute.Great, "famed as a good lord")]
    [InlineData(Repute.Good, "well thought of")]
    [InlineData(Repute.Middling, "neither praised nor blamed")]
    [InlineData(Repute.Poor, "little trusted")]
    [InlineData(Repute.Ill, "thought a bad lord; men leave such a lord")]
    public void ForHouse_SpeaksOfGoodLordshipInWords_NeverAsANumber(Repute repute, string expected)
    {
        Assert.Equal(expected, TextOf(_houseRecordWords.ForHouse(House(repute: repute)), "Good lordship:"));
    }

    [Fact]
    public void ForPerson_GivesTheHeadTheDegreeOfTheHouse()
    {
        IReadOnlyList<MapLine> lines = _houseRecordWords.ForPerson(House(Dignity.Baron), isHead: true);

        Assert.Equal(new MapLine("Degree:", "Baron"), lines[0]);
    }

    [Theory]
    [InlineData(Dignity.Knight, "Beaumont, a knight's house")]
    [InlineData(Dignity.Esquire, "Beaumont, an esquire's house")]
    [InlineData(Dignity.Earl, "Beaumont, an earl's house")]
    public void ForPerson_ReadsAnyoneElseAsOfTheHouse(Dignity degree, string expected)
    {
        IReadOnlyList<MapLine> lines = _houseRecordWords.ForPerson(House(degree), isHead: false);

        Assert.Equal(new MapLine("House:", expected), lines[0]);
        Assert.Equal(5, lines.Count);
    }
}

using Bannerlord.Affinities.Domain.Jurisdiction;
using Xunit;

namespace Bannerlord.Affinities.Tests.JurisdictionTests;

public class PlaceNamesTests
{
    private readonly PlaceNames _placeNames = new();

    [Theory]
    [InlineData("Kent", "Kent")]
    [InlineData("Surrey and Sussex", "Surrey and Sussex")]
    [InlineData("York and the East Riding", "York and the East Riding")]
    public void Of_KeepsTheNameAsItIs_ForAProperNameOrAPairOfPlaces(string name, string expected)
    {
        Assert.Equal(expected, _placeNames.Of(name));
    }

    [Theory]
    [InlineData("Lordship of Gower", "Gower")]
    [InlineData("County Palatine of Durham", "Durham")]
    [InlineData("Royal castle and manor of Corfe", "Corfe")]
    public void Of_ReturnsWhatFollowsTheLastOf_WhenTheNameHasOne(string name, string expected)
    {
        Assert.Equal(expected, _placeNames.Of(name));
    }

    [Theory]
    [InlineData("Cinque Ports", "the Cinque Ports")]
    [InlineData("East March", "the East March")]
    [InlineData("Scottish Marches", "the Scottish Marches")]
    [InlineData("North Riding", "the North Riding")]
    [InlineData("Home Circuit", "the Home Circuit")]
    [InlineData("Stafford castle estate", "the Stafford castle estate")]
    public void Of_AddsTheArticle_WhenTheNameEndsInACommonNoun(string name, string expected)
    {
        Assert.Equal(expected, _placeNames.Of(name));
    }

    [Theory]
    [InlineData("The Long Island", "the Long Island")]
    [InlineData("Lordship of The Isles", "the Isles")]
    public void Of_WritesTheArticleSmall_WhenTheNameCarriesItsOwn(string name, string expected)
    {
        Assert.Equal(expected, _placeNames.Of(name));
    }

    [Theory]
    [InlineData("Liberty of St Edmund", "the Liberty of St Edmund")]
    [InlineData("Liberty of St Albans", "the Liberty of St Albans")]
    public void Of_KeepsTheWholeName_WhenTheJurisdictionIsCalledALiberty(string name, string expected)
    {
        Assert.Equal(expected, _placeNames.Of(name));
    }

    [Theory]
    [InlineData("East March", "the East March")]
    [InlineData("Scottish Marches", "the Scottish Marches")]
    public void MarchOf_IsThePlaceItself_WhenThePlaceIsCalledAMarch(string name, string expected)
    {
        Assert.Equal(expected, _placeNames.MarchOf(name));
    }

    [Theory]
    [InlineData("Cumberland", "the Marches of Cumberland")]
    [InlineData("March of Wales", "the Marches of Wales")]
    public void MarchOf_IsTheMarchesOfThePlace_WhenThePlaceIsNotCalledAMarch(string name, string expected)
    {
        Assert.Equal(expected, _placeNames.MarchOf(name));
    }
}

using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Tests.Fakes;
using Bannerlord.Affinities.Tests.JurisdictionTests;
using Xunit;

namespace Bannerlord.Affinities.Tests.AffairsTests;

public class NamesTests
{
    private readonly Names _names = new(new CampaignLookup(), new Rig().ShireMap, new PlaceNames());

    [Theory]
    [InlineData("percy", "percy")]
    [InlineData("percy,neville", "percy and neville")]
    [InlineData("percy,neville,grey", "percy, neville and grey")]
    [InlineData("percy,neville,grey,stanley", "percy, neville, grey and 1 more")]
    [InlineData("percy,neville,grey,stanley,talbot", "percy, neville, grey and 2 more")]
    public void Patrons_NamesTheFirstThreeHousesAndCountsTheRest(string patronIds, string expected)
    {
        string named = _names.Patrons(patronIds.Split(','), 3);

        Assert.Equal(expected, named);
    }

    [Fact]
    public void Government_IsAPalatinateOfTheChurch_WhenTheSeeHoldsTheShireAsACountyPalatine()
    {
        Shire durham = ShireFixtures.Ecclesiastical("durham", "york", "see_durham", "the Bishop of Durham")
            with { IsPalatinate = true };

        Assert.Equal("Palatinate of the Church", _names.Government(durham));
    }

    [Fact]
    public void Government_IsALibertyOfTheChurch_WhenTheSeeHoldsNoPalatineRight()
    {
        Shire bury = ShireFixtures.Ecclesiastical("bury", "york", "see_bury", "the Abbot of Bury St Edmunds");

        Assert.Equal("Liberty of the Church", _names.Government(bury));
    }

    [Fact]
    public void Government_IsACountyPalatine_WhenALayLordHoldsThePalatineRight()
    {
        Assert.Equal("County palatine", _names.Government(ShireFixtures.Palatine("chester", "york", "stanley")));
    }

    [Fact]
    public void Government_IsARoyalShire_WhenTheCrownGovernsIt()
    {
        Assert.Equal("Royal shire", _names.Government(ShireFixtures.Royal("kent", "york")));
    }

    [Fact]
    public void Government_IsARoyalShire_WhenALayShireIsWronglyMarkedAPalatinate()
    {
        Shire kent = ShireFixtures.Royal("kent", "york") with { IsPalatinate = true };

        Assert.Equal("Royal shire", _names.Government(kent));
    }

    [Theory]
    [InlineData("Liberty of St Edmund", "Sheriff of the Liberty of St Edmund")]
    [InlineData("Liberty of St Albans", "Sheriff of the Liberty of St Albans")]
    [InlineData("Isle of Ely", "Sheriff of Ely")]
    [InlineData("Hexhamshire", "Sheriff of Hexhamshire")]
    [InlineData("Soke of Peterborough", "Sheriff of Peterborough")]
    [InlineData("Islandshire", "Sheriff of Islandshire")]
    [InlineData("Regality of Arbroath", "Sheriff of Arbroath")]
    public void Office_NamesTheSheriffOfAChurchLiberty_AfterTheLibertyOrItsPlace(string shireName, string expected)
    {
        var rig = new Rig();
        var names = new Names(new CampaignLookup(), rig.ShireMap, new PlaceNames());
        ShireFixtures.Govern(rig, ShireFixtures.Ecclesiastical("liberty", "york", "see", "the Abbot") with { Name = shireName });

        string sheriff = names.Office(new Office("liberty:Sheriff", OfficeKind.Sheriff, "liberty", "liberty"));

        Assert.Equal(expected, sheriff);
    }

    [Fact]
    public void Office_NamesTheJusticeOfAChurchLiberty_AfterTheLiberty()
    {
        var rig = new Rig();
        var names = new Names(new CampaignLookup(), rig.ShireMap, new PlaceNames());
        ShireFixtures.Govern(
            rig, ShireFixtures.Ecclesiastical("liberty", "york", "see", "the Abbot") with { Name = "Liberty of St Edmund" });

        string justice = names.Office(
            new Office("liberty:JusticeOfThePeace", OfficeKind.JusticeOfThePeace, "liberty", "liberty"));

        Assert.Equal("Justice of the Peace of the Liberty of St Edmund", justice);
    }
}

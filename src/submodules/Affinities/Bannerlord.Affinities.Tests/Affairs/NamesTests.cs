using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Tests.Fakes;
using Bannerlord.Affinities.Tests.JurisdictionTests;
using Xunit;

namespace Bannerlord.Affinities.Tests.AffairsTests;

public class NamesTests
{
    private readonly Names _names = new(new CampaignLookup(), new Rig().ShireMap, new PlaceNames());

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
}

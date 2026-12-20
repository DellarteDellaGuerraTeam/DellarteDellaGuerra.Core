using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Quarrels;
using Bannerlord.Affinities.Tests.JurisdictionTests;
using Xunit;

namespace Bannerlord.Affinities.Tests.QuarrelsTests;

public class QuarrelBarTests
{
    private readonly QuarrelParts _parts = new();

    [Fact]
    public void MayQuarrel_TwoHousesOfOneRealmAtPeace_WearingDifferentLiveries()
    {
        Assert.True(_parts.Bar.MayQuarrel("beaumont", "clinton"));
    }

    [Fact]
    public void MayQuarrel_OneHouseOfNoLivery_WithAHouseOfALordsLivery()
    {
        _parts.Rig.Indentures.Remove("clinton");

        Assert.True(_parts.Bar.MayQuarrel("beaumont", "clinton"));
    }

    [Fact]
    public void MayQuarrel_NotTwoHousesOfOneLivery_NorTwoOfNone()
    {
        _parts.Retain("clinton", "warwick");
        Assert.False(_parts.Bar.MayQuarrel("beaumont", "clinton"));

        _parts.Rig.Indentures.Remove("beaumont");
        _parts.Rig.Indentures.Remove("clinton");
        Assert.False(_parts.Bar.MayQuarrel("beaumont", "clinton"));
    }

    [Fact]
    public void MayQuarrel_NotAHouseWithItself_NorWithItsOwnLord()
    {
        Assert.False(_parts.Bar.MayQuarrel("beaumont", "beaumont"));
        Assert.False(_parts.Bar.MayQuarrel("beaumont", "warwick"));
    }

    [Fact]
    public void MayQuarrel_NotAtWar_NorOfTwoRealms_NorAHouseThatIsGone()
    {
        _parts.Rig.World.SetAtWar("beaumont", "clinton");
        Assert.False(_parts.Bar.MayQuarrel("beaumont", "clinton"));

        _parts.Rig.World.SetAtPeace("beaumont", "clinton");
        _parts.Rig.World.RealmByClan["clinton"] = "scotland";
        Assert.False(_parts.Bar.MayQuarrel("beaumont", "clinton"));

        _parts.Rig.World.RealmByClan["clinton"] = "england";
        _parts.Rig.World.FallenHouses.Add("clinton");
        Assert.False(_parts.Bar.MayQuarrel("beaumont", "clinton"));
    }

    [Fact]
    public void MayQuarrel_NeverASee()
    {
        ShireFixtures.Govern(_parts.Rig, _parts.Shire, ShireFixtures.Ecclesiastical("ely", "york", "see_ely", "Bishop of Ely"));

        Assert.False(_parts.Bar.MayQuarrel("beaumont", "see_ely"));
    }

    [Fact]
    public void PairsIn_FindsNeighboursWithManorsInOneVillage_AboutThatVillage()
    {
        NeighbourPair pair = Assert.Single(_parts.Neighbours.PairsIn(_parts.Shire));

        Assert.Equal("beaumont", pair.FirstHouseId);
        Assert.Equal("clinton", pair.SecondHouseId);
        Assert.Equal("stoneleigh", pair.PlaceId);
    }

    [Fact]
    public void HoldingsIn_PlacesAShireOffice_AtTheTownOfTheShire()
    {
        _parts.Appoint(OfficeKind.Sheriff, "willoughby");

        Holding holding = Assert.Single(_parts.Neighbours.HoldingsIn(_parts.Shire), each => each.HouseId == "willoughby");

        Assert.Equal("warwick", holding.PlaceId);
        Assert.False(holding.IsManor);
    }
}

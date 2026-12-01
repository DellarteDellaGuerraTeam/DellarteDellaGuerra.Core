using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.RetainingTests;

public class SeedAffinitiesUseCaseTests
{
    [Fact]
    public void Execute_RetainsEveryHouseByItsOverlord_AndCountsThem()
    {
        var rig = new Rig();
        var houses = new HouseBuilder(rig);
        houses.House("king", Dignity.King);
        houses.House("earl", Dignity.Earl);
        houses.House("knight", Dignity.Knight);
        rig.World.OverlordByClan["earl"] = "king";
        rig.World.OverlordByClan["knight"] = "earl";

        int sealedCount = rig.SeedAffinities.Execute(0f);

        Assert.Equal(2, sealedCount);
        Assert.Equal("king", rig.Affinity.LordOf("earl"));
        Assert.Equal("earl", rig.Affinity.LordOf("knight"));
    }

    [Fact]
    public void Execute_SealsWithTheFeeOfTheRetainersDegreeAndTheGivenDay()
    {
        var rig = new Rig();
        var houses = new HouseBuilder(rig);
        houses.House("earl", Dignity.Earl);
        houses.House("knight", Dignity.Knight);
        rig.World.OverlordByClan["knight"] = "earl";

        rig.SeedAffinities.Execute(9f);

        Assert.Equal(3500, rig.Indentures.FindByRetainer("knight")!.AnnualFee);
        Assert.Equal(9f, rig.Indentures.FindByRetainer("knight")!.SealedDay);
    }

    [Fact]
    public void Execute_RetainsNobody_WhenNoHouseHasAnOverlord()
    {
        var rig = new Rig();
        var houses = new HouseBuilder(rig);
        houses.House("a", Dignity.Earl);
        houses.House("b", Dignity.Knight);

        int sealedCount = rig.SeedAffinities.Execute(0f);

        Assert.Equal(0, sealedCount);
        Assert.Empty(rig.Indentures.GetAll());
    }

    [Fact]
    public void Execute_SkipsAnIndentureTheRulesRefuse_AndDoesNotCountIt()
    {
        var rig = new Rig();
        var houses = new HouseBuilder(rig);
        houses.House("earl", Dignity.Earl);
        houses.House("knight", Dignity.Knight);
        houses.House("peer", Dignity.Knight);
        rig.World.OverlordByClan["knight"] = "earl";
        rig.World.OverlordByClan["peer"] = "knight";

        int sealedCount = rig.SeedAffinities.Execute(0f);

        Assert.Equal(1, sealedCount);
        Assert.Null(rig.Affinity.LordOf("peer"));
    }

    [Fact]
    public void Execute_SkipsAnHostilePair_WhenTheHostBindsHouseToAnEnemy()
    {
        var rig = new Rig();
        var houses = new HouseBuilder(rig);
        houses.House("earl", Dignity.Earl);
        houses.House("knight", Dignity.Knight);
        rig.World.OverlordByClan["knight"] = "earl";
        rig.World.SetAtWar("knight", "earl");

        int sealedCount = rig.SeedAffinities.Execute(0f);

        Assert.Equal(0, sealedCount);
    }

    [Fact]
    public void Execute_RetainsALesserHouseAtAnEsquiresFee_WhenTheLesserGentryWerePlacedFirst()
    {
        var rig = new Rig();
        new HouseBuilder(rig).House("baron", Dignity.Baron);
        rig.World.AddHouse("lesser", "lesser-head");
        rig.World.OverlordByClan["lesser"] = "baron";
        rig.LesserGentry.EsquireHouses.Add("lesser");
        rig.SeedStandings.Execute(null, 0f);

        rig.SeedAffinities.Execute(0f);

        Assert.Equal(2000, rig.Indentures.FindByRetainer("lesser")!.AnnualFee);
    }

    [Fact]
    public void Execute_BindsALesserHouseToAKnight_WhoCouldNotRetainAnotherKnightsHouse()
    {
        var rig = new Rig();
        rig.World.AddHouse("knight", "knight-head");
        rig.World.AddHouse("lesser", "lesser-head");
        rig.World.AddHouse("peer", "peer-head");
        rig.World.OverlordByClan["lesser"] = "knight";
        rig.World.OverlordByClan["peer"] = "knight";
        rig.LesserGentry.EsquireHouses.Add("lesser");
        rig.SeedStandings.Execute(null, 0f);

        int sealedCount = rig.SeedAffinities.Execute(0f);

        Assert.Equal(1, sealedCount);
        Assert.Equal("knight", rig.Affinity.LordOf("lesser"));
        Assert.Null(rig.Affinity.LordOf("peer"));
    }

    [Fact]
    public void Execute_SealsNothingNew_WhenRunASecondTime()
    {
        var rig = new Rig();
        var houses = new HouseBuilder(rig);
        houses.House("earl", Dignity.Earl);
        houses.House("knight", Dignity.Knight);
        rig.World.OverlordByClan["knight"] = "earl";
        rig.SeedAffinities.Execute(0f);

        int sealedCount = rig.SeedAffinities.Execute(5f);

        Assert.Equal(0, sealedCount);
        Assert.Equal(0f, rig.Indentures.FindByRetainer("knight")!.SealedDay);
    }
}

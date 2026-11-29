using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Patronage;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Tests.Fakes;
using Bannerlord.Affinities.Tests.RetainingTests;
using Xunit;

namespace Bannerlord.Affinities.Tests.PatronageTests;

public class SeekIndentureUseCaseTests
{
    [Fact]
    public void Execute_RetainsTheHouseAndRaisesTheHeroToEsquire_WhenFavourIsEnough()
    {
        var rig = new Rig();
        ArrangeGentlemanAndLord(rig, favour: 20);

        var result = rig.SeekIndenture.Execute("hero", "clan", "lord", 7f);

        Assert.Equal(SeekIndentureResult.Retained, result);
        Assert.Equal(new Indenture("clan", "lord", 1000, 7f), rig.Indentures.FindByRetainer("clan"));
        Assert.Equal(Dignity.Esquire, rig.StandingLadder.RankOf("hero"));
        Assert.Contains(rig.World.Proclamations, proclamation => proclamation == ("hero", Dignity.Gentleman, Dignity.Esquire));
    }

    [Fact]
    public void Execute_ReturnsFavourTooLow_WhenFavourIsNineteen()
    {
        var rig = new Rig();
        ArrangeGentlemanAndLord(rig, favour: 19);

        var result = rig.SeekIndenture.Execute("hero", "clan", "lord", 7f);

        Assert.Equal(SeekIndentureResult.FavourTooLow, result);
        Assert.Null(rig.Affinity.LordOf("clan"));
        Assert.Equal(Dignity.Gentleman, rig.StandingLadder.RankOf("hero"));
    }

    [Fact]
    public void Execute_Retains_WhenFavourIsExactlyTwenty()
    {
        var rig = new Rig();
        ArrangeGentlemanAndLord(rig, favour: 20);

        var result = rig.SeekIndenture.Execute("hero", "clan", "lord", 7f);

        Assert.Equal(SeekIndentureResult.Retained, result);
    }

    [Fact]
    public void Execute_SpendsNoFavour_WhenTheLordRetainsTheHero()
    {
        var rig = new Rig();
        ArrangeGentlemanAndLord(rig, favour: 45);

        rig.SeekIndenture.Execute("hero", "clan", "lord", 7f);

        Assert.Equal(45, rig.Favour.FavourWith("hero", "lord"));
    }

    [Fact]
    public void Execute_ReturnsRefused_WhenTheLordWouldBeRefusedWhateverTheFavour()
    {
        var rig = new Rig();
        ArrangeGentlemanAndLord(rig, favour: 100);
        rig.World.SetAtWar("clan", "lord");

        var result = rig.SeekIndenture.Execute("hero", "clan", "lord", 7f);

        Assert.Equal(SeekIndentureResult.Refused, result);
        Assert.Null(rig.Affinity.LordOf("clan"));
        Assert.Equal(Dignity.Gentleman, rig.StandingLadder.RankOf("hero"));
    }

    [Fact]
    public void Execute_ReturnsRefused_BeforeCheckingFavour()
    {
        var rig = new Rig();
        ArrangeGentlemanAndLord(rig, favour: 0);
        rig.World.SetAtWar("clan", "lord");

        var result = rig.SeekIndenture.Execute("hero", "clan", "lord", 7f);

        Assert.Equal(SeekIndentureResult.Refused, result);
    }

    [Fact]
    public void Execute_ReturnsRefused_WhenTheHouseAlreadyServesALord()
    {
        var rig = new Rig();
        ArrangeGentlemanAndLord(rig, favour: 100);
        new HouseBuilder(rig).Retain("clan", "old-lord");

        var result = rig.SeekIndenture.Execute("hero", "clan", "lord", 7f);

        Assert.Equal(SeekIndentureResult.Refused, result);
        Assert.Equal("old-lord", rig.Affinity.LordOf("clan"));
    }

    [Fact]
    public void Execute_LeavesAKnightAKnight_WhenHeIsRetained()
    {
        var rig = new Rig();
        var houses = new HouseBuilder(rig);
        houses.House("clan", Dignity.Knight);
        houses.House("lord", Dignity.Earl);
        rig.Favour.Set("clan-head", "lord", 30);

        var result = rig.SeekIndenture.Execute("clan-head", "clan", "lord", 7f);

        Assert.Equal(SeekIndentureResult.Retained, result);
        Assert.Equal(Dignity.Knight, rig.StandingLadder.RankOf("clan-head"));
        Assert.Equal(3500, rig.Indentures.FindByRetainer("clan")!.AnnualFee);
    }

    [Fact]
    public void Refusal_ReturnsNull_WhenTheLordCouldTakeTheHouse()
    {
        var rig = new Rig();
        ArrangeGentlemanAndLord(rig, favour: 0);

        var refusal = rig.SeekIndenture.Refusal("clan", "lord");

        Assert.Null(refusal);
    }

    [Theory]
    [InlineData(IndentureResult.Hostile)]
    [InlineData(IndentureResult.LordNotGreater)]
    [InlineData(IndentureResult.AlreadyRetained)]
    public void Refusal_ReturnsTheSealingReason_WhenTheLordCannotTakeTheHouse(IndentureResult reason)
    {
        var rig = new Rig();
        ArrangeGentlemanAndLord(rig, favour: 0);

        if (reason == IndentureResult.Hostile)
        {
            rig.World.SetAtWar("clan", "lord");
        }
        else if (reason == IndentureResult.LordNotGreater)
        {
            rig.World.PeerageByClan.Remove("lord");
            rig.StandingLadder.Place("lord-head", Dignity.Gentleman, 0f);
        }
        else
        {
            new HouseBuilder(rig).Retain("clan", "old-lord");
        }

        var refusal = rig.SeekIndenture.Refusal("clan", "lord");

        Assert.Equal(reason, refusal);
    }

    private static void ArrangeGentlemanAndLord(Rig rig, int favour)
    {
        var houses = new HouseBuilder(rig);
        houses.House("clan", Dignity.Gentleman);
        rig.World.ClanByHero["hero"] = "clan";
        rig.StandingLadder.Place("hero", Dignity.Gentleman, 0f);
        houses.House("lord", Dignity.Earl);
        rig.Favour.Set("hero", "lord", favour);
    }
}

using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Estates;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Patronage.Port;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Domain.Talk;
using Bannerlord.Affinities.Tests.Fakes;
using Bannerlord.Affinities.Tests.JurisdictionTests;
using Xunit;

namespace Bannerlord.Affinities.Tests.TalkTests;

public class PlacesGoingTests
{
    private const string Player = "player";
    private const string PlayerHero = "hero_player";
    private const string Lord = "clarence";

    private readonly Rig _rig = new();

    public PlacesGoingTests()
    {
        ShireFixtures.Govern(
            _rig, ShireFixtures.Royal("warwick", "lancaster", ShireFixtures.Town("warwick_town"), ShireFixtures.Village("stoneleigh")));
        _rig.World.AddHouse(Lord, "hero_clarence");
        _rig.World.AddHouse("lancaster", "hero_lancaster");
        _rig.World.PeerageByClan[Lord] = Dignity.Earl;
        _rig.World.LordBySettlement["warwick_town"] = Lord;
        _rig.World.LordBySettlement["stoneleigh"] = Lord;
    }

    private void PlayerIs(Dignity rank)
    {
        ShireFixtures.AddHouseOfRank(_rig, Player, rank);
        _rig.World.Gold[PlayerHero] = 100000;
    }

    private IReadOnlyList<Opening> Told(bool wouldEnlist = false) =>
        _rig.PlacesGoing.Told(Lord, PlayerHero, Player, "warwick", wouldEnlist);

    [Fact]
    public void Told_PutsAVacantOfficeInHisOwnGiftFirst_WithTheFavourItAsks()
    {
        PlayerIs(Dignity.Esquire);
        _rig.Offices.Save(new Office("warwick_town:Steward", OfficeKind.Steward, "warwick_town", "warwick"));

        Opening first = Told()[0];

        Assert.Equal(new Opening(OpeningKind.OfficeInHisGift, Lord, "warwick_town:Steward", 30), first);
    }

    [Fact]
    public void Told_SaysNothingOfAnOffice_WhosePatronTurnedThePlayerOutOfItForNeglect()
    {
        PlayerIs(Dignity.Esquire);
        _rig.Offices.Save(new Office("warwick_town:Steward", OfficeKind.Steward, "warwick_town", "warwick"));
        _rig.PetitionBars.Bar(Player, "warwick_town:Steward", Lord, 400f);

        Assert.DoesNotContain(Told(), opening => opening.ThingId == "warwick_town:Steward");
    }

    [Fact]
    public void Told_OffersHisLivery_ToAGentlemanHeCouldRetain()
    {
        PlayerIs(Dignity.Gentleman);

        Assert.Equal(new[] { new Opening(OpeningKind.Livery, Lord, Amount: 20) }, Told());
    }

    [Fact]
    public void Told_OffersNoLivery_ToACommoner_ButHisCompany_WhenHeWouldEnlistHim()
    {
        PlayerIs(Dignity.Commoner);

        Assert.Empty(Told());
        Assert.Equal(new[] { new Opening(OpeningKind.Company, Lord) }, Told(wouldEnlist: true));
    }

    [Fact]
    public void Told_TellsOfHisFeudAndItsBaronies_ToAKnight()
    {
        PlayerIs(Dignity.Knight);
        _rig.World.AddFeud(Lord, new Feud("war1", "mowbray"));
        _rig.World.PromisableBaronies[(Lord, "mowbray")] = "okehampton";

        Assert.Contains(new Opening(OpeningKind.BaroniesToPromise, Lord, "mowbray"), Told());
    }

    [Fact]
    public void Told_TellsOfHisOwnLordsFeud_WhenHeWearsALordsLivery()
    {
        PlayerIs(Dignity.Esquire);
        _rig.Indentures.Save(new Indenture(Lord, "york", 5000, 0f));
        _rig.World.AddFeud("york", new Feud("war1", "mowbray"));
        _rig.World.PromisableBaronies[("york", "mowbray")] = "okehampton";

        Assert.Contains(new Opening(OpeningKind.BaroniesToPromise, "york", "mowbray"), Told());
    }

    [Fact]
    public void Told_SaysNothingOfBaronies_ToAGentleman()
    {
        PlayerIs(Dignity.Gentleman);
        _rig.World.AddFeud(Lord, new Feud("war1", "mowbray"));
        _rig.World.PromisableBaronies[(Lord, "mowbray")] = "okehampton";

        Assert.DoesNotContain(Told(), opening => opening.Kind == OpeningKind.BaroniesToPromise);
    }

    [Fact]
    public void Told_TellsOfAVacantOfficeOfTheShireInAnothersGift_AndWhoseItIs()
    {
        PlayerIs(Dignity.Knight);
        _rig.Indentures.Save(new Indenture(Player, "york", 3500, 0f));
        _rig.Offices.Save(new Office("warwick:Sheriff", OfficeKind.Sheriff, "warwick", "warwick"));

        Assert.Equal(new[] { new Opening(OpeningKind.OfficeOfTheShire, "lancaster", "warwick:Sheriff", 50) }, Told());
    }

    [Fact]
    public void Told_TellsOfTheCheapestManorOfTheShireThePlayerCouldBuy()
    {
        PlayerIs(Dignity.Esquire);
        _rig.Indentures.Save(new Indenture(Player, "york", 2000, 0f));
        _rig.Manors.Save(new Manor("hall", "Hall", "stoneleigh", "beaumont", 600, false));
        _rig.Manors.Save(new Manor("mill", "Mill", "stoneleigh", "beaumont", 300, false));
        _rig.Manors.Save(new Manor("demesne", "Demesne", "stoneleigh", Lord, 100, true));

        Opening manor = Assert.Single(Told());

        Assert.Equal(OpeningKind.ManorForSale, manor.Kind);
        Assert.Equal(("mill", "beaumont"), (manor.ThingId, manor.PatronId));
        Assert.Equal(_rig.PurchaseManor.PriceOf(_rig.Manors.Find("mill")!), manor.Amount);
    }

    [Fact]
    public void Told_TellsThreeAtMost_OneOfEachKind_TheBestFirst()
    {
        PlayerIs(Dignity.Knight);
        _rig.Offices.Save(new Office("warwick_town:Steward", OfficeKind.Steward, "warwick_town", "warwick"));
        _rig.Offices.Save(new Office("stoneleigh:Bailiff", OfficeKind.Bailiff, "stoneleigh", "warwick"));
        _rig.Offices.Save(new Office("warwick:Sheriff", OfficeKind.Sheriff, "warwick", "warwick"));
        _rig.Manors.Save(new Manor("hall", "Hall", "stoneleigh", "beaumont", 600, false));

        IReadOnlyList<Opening> told = Told(wouldEnlist: true);

        Assert.Equal(
            new[] { OpeningKind.OfficeInHisGift, OpeningKind.Livery, OpeningKind.Company },
            told.Select(opening => opening.Kind));
        Assert.Equal("warwick_town:Steward", told[0].ThingId);
    }
}

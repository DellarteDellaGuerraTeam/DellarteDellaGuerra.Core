using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Service;
using Bannerlord.Affinities.Tests.Fakes;
using Bannerlord.Affinities.Tests.JurisdictionTests;
using Xunit;

namespace Bannerlord.Affinities.Tests.OfficesTests;

public class PetitionOfficeUseCaseTests
{
    private const string HeroId = "hero_a";
    private const string ClanId = "clan_a";
    private const string Crown = "york";

    private readonly Rig _rig = new();

    public PetitionOfficeUseCaseTests()
    {
        _rig.World.AddHouse(ClanId, HeroId);
        ShireFixtures.Govern(_rig, ShireFixtures.Royal("essex", Crown, ShireFixtures.Town("t1"), ShireFixtures.Village("v1")));
        _rig.World.LordBySettlement["v1"] = Crown;
    }

    private Office Vacant(string id, OfficeKind kind)
    {
        var office = new Office(id, kind, kind == OfficeKind.Steward ? "t1" : kind == OfficeKind.Bailiff ? "v1" : "essex", "essex");
        _rig.Offices.Save(office);

        return office;
    }

    private void Hold(string id, string holderClanId)
    {
        _rig.Offices.Save(new Office(id, OfficeKind.Bailiff, "v1", "essex", holderClanId, Crown));
    }

    [Theory]
    [InlineData(OfficeKind.Bailiff, 15)]
    [InlineData(OfficeKind.Steward, 30)]
    [InlineData(OfficeKind.Constable, 40)]
    [InlineData(OfficeKind.JusticeOfThePeace, 30)]
    [InlineData(OfficeKind.Sheriff, 50)]
    [InlineData(OfficeKind.WardenOfTheMarches, 70)]
    public void FavourNeededFor_IsTheBaseFavour_ForAVacantOffice(OfficeKind kind, int favour)
    {
        var office = new Office("o", kind, "essex", "essex");

        int needed = _rig.PetitionOffice.FavourNeededFor(office);

        Assert.Equal(favour, needed);
    }

    [Theory]
    [InlineData(OfficeKind.Bailiff, 35)]
    [InlineData(OfficeKind.Steward, 50)]
    [InlineData(OfficeKind.Constable, 60)]
    [InlineData(OfficeKind.JusticeOfThePeace, 50)]
    [InlineData(OfficeKind.Sheriff, 70)]
    [InlineData(OfficeKind.WardenOfTheMarches, 90)]
    public void FavourNeededFor_IsTwentyMore_ForAFilledOffice(OfficeKind kind, int favour)
    {
        var office = new Office("o", kind, "essex", "essex", "clan_holder", Crown);

        int needed = _rig.PetitionOffice.FavourNeededFor(office);

        Assert.Equal(favour, needed);
    }

    [Theory]
    [InlineData(OfficeKind.Bailiff, 7)]
    [InlineData(OfficeKind.Steward, 15)]
    [InlineData(OfficeKind.Constable, 20)]
    [InlineData(OfficeKind.JusticeOfThePeace, 15)]
    [InlineData(OfficeKind.Sheriff, 25)]
    [InlineData(OfficeKind.WardenOfTheMarches, 35)]
    public void FavourSpentOn_IsHalfTheBaseFavour_ForAVacantOffice(OfficeKind kind, int favour)
    {
        var office = new Office("o", kind, "essex", "essex");

        int spent = _rig.PetitionOffice.FavourSpentOn(office);

        Assert.Equal(favour, spent);
    }

    [Theory]
    [InlineData(OfficeKind.Bailiff, 7)]
    [InlineData(OfficeKind.Sheriff, 25)]
    [InlineData(OfficeKind.WardenOfTheMarches, 35)]
    public void FavourSpentOn_IgnoresTheSupplantingMargin_ForAHeldOffice(OfficeKind kind, int favour)
    {
        var office = new Office("o", kind, "essex", "essex", "clan_holder", Crown);

        int spent = _rig.PetitionOffice.FavourSpentOn(office);

        Assert.Equal(favour, spent);
    }

    [Theory]
    [InlineData(OfficeKind.JusticeOfThePeace)]
    [InlineData(OfficeKind.Bailiff)]
    public void Execute_LeavesTheFavourMinusWhatTheOfficeCosts_WhenAppointedToAVacantOffice(OfficeKind kind)
    {
        Office office = Vacant("o", kind);
        _rig.Favour.Set(HeroId, Crown, 100);
        int spent = _rig.PetitionOffice.FavourSpentOn(office);

        _rig.PetitionOffice.Execute(HeroId, ClanId, "o", 5f);

        Assert.Equal(100 - spent, _rig.Favour.FavourWith(HeroId, Crown));
    }

    [Fact]
    public void Execute_LeavesTheFavourMinusWhatTheOfficeCosts_WhenSupplantingASittingOfficer()
    {
        var office = new Office("o", OfficeKind.Sheriff, "essex", "essex", "clan_holder", Crown);
        _rig.Offices.Save(office);
        _rig.Favour.Set(HeroId, Crown, 100);
        int spent = _rig.PetitionOffice.FavourSpentOn(office);

        _rig.PetitionOffice.Execute(HeroId, ClanId, "o", 5f);

        Assert.Equal(100 - spent, _rig.Favour.FavourWith(HeroId, Crown));
    }

    [Fact]
    public void Execute_RefusesWithNoSuchOffice_WhenTheOfficeIsUnknown()
    {
        PetitionResult result = _rig.PetitionOffice.Execute(HeroId, ClanId, "nowhere", 5f);

        Assert.Equal(PetitionResult.NoSuchOffice, result);
    }

    [Fact]
    public void Execute_RefusesWithNoPatron_WhenNobodyGovernsTheShire()
    {
        ShireFixtures.Govern(_rig, ShireFixtures.Royal("essex", null));
        Vacant("o", OfficeKind.JusticeOfThePeace);
        _rig.Favour.Set(HeroId, Crown, 100);

        PetitionResult result = _rig.PetitionOffice.Execute(HeroId, ClanId, "o", 5f);

        Assert.Equal(PetitionResult.NoPatron, result);
    }

    [Fact]
    public void Execute_RefusesWithOwnGift_WhenThePetitionersHouseIsThePatron()
    {
        ShireFixtures.Govern(_rig, ShireFixtures.Royal("essex", ClanId));
        Vacant("o", OfficeKind.JusticeOfThePeace);

        PetitionResult result = _rig.PetitionOffice.Execute(HeroId, ClanId, "o", 5f);

        Assert.Equal(PetitionResult.OwnGift, result);
    }

    [Fact]
    public void Execute_RefusesWithAlreadyYours_WhenThePetitionersHouseHoldsTheOffice()
    {
        Hold("o", ClanId);
        _rig.Favour.Set(HeroId, Crown, 100);

        PetitionResult result = _rig.PetitionOffice.Execute(HeroId, ClanId, "o", 5f);

        Assert.Equal(PetitionResult.AlreadyYours, result);
    }

    [Fact]
    public void Execute_RefusesWithRankTooLow_WhenTheHouseIsBelowTheOfficesDegree()
    {
        ShireFixtures.AddHouseOfRank(_rig, ClanId, Dignity.Commoner);
        Vacant("o", OfficeKind.Bailiff);
        _rig.Favour.Set(HeroId, Crown, 100);

        PetitionResult result = _rig.PetitionOffice.Execute(HeroId, ClanId, "o", 5f);

        Assert.Equal(PetitionResult.RankTooLow, result);
    }

    [Fact]
    public void Execute_RefusesWithTooManyOffices_WhenTheHouseAlreadyHoldsTwo()
    {
        Hold("held1", ClanId);
        Hold("held2", ClanId);
        Vacant("o", OfficeKind.JusticeOfThePeace);
        _rig.Favour.Set(HeroId, Crown, 100);

        PetitionResult result = _rig.PetitionOffice.Execute(HeroId, ClanId, "o", 5f);

        Assert.Equal(PetitionResult.TooManyOffices, result);
    }

    [Fact]
    public void Execute_AppointsTheHouse_WhenItHoldsOnlyOneOffice()
    {
        Hold("held1", ClanId);
        Vacant("o", OfficeKind.JusticeOfThePeace);
        _rig.Favour.Set(HeroId, Crown, 100);

        PetitionResult result = _rig.PetitionOffice.Execute(HeroId, ClanId, "o", 5f);

        Assert.Equal(PetitionResult.Appointed, result);
    }

    [Fact]
    public void Execute_RefusesWithPatronHostile_WhenTheHouseIsAtWarWithThePatron()
    {
        Vacant("o", OfficeKind.JusticeOfThePeace);
        _rig.World.SetAtWar(ClanId, Crown);
        _rig.Favour.Set(HeroId, Crown, 100);

        PetitionResult result = _rig.PetitionOffice.Execute(HeroId, ClanId, "o", 5f);

        Assert.Equal(PetitionResult.PatronHostile, result);
    }

    [Fact]
    public void Execute_RefusesWithBarredForNeglect_WhileThePatronWillNotHearTheHouseForThatOffice()
    {
        Vacant("o", OfficeKind.JusticeOfThePeace);
        Vacant("other", OfficeKind.JusticeOfThePeace);
        _rig.Favour.Set(HeroId, Crown, 100);
        _rig.PetitionBars.Bar(ClanId, "o", Crown, 120f);

        Assert.Equal(PetitionResult.BarredForNeglect, _rig.PetitionOffice.Execute(HeroId, ClanId, "o", 5f));
        Assert.Equal(PetitionResult.Appointed, _rig.PetitionOffice.Execute(HeroId, ClanId, "other", 5f));
    }

    [Fact]
    public void Execute_HearsTheHouseAgain_OnceTheBarIsLifted()
    {
        Vacant("o", OfficeKind.JusticeOfThePeace);
        _rig.Favour.Set(HeroId, Crown, 100);
        _rig.PetitionBars.Bar(ClanId, "o", Crown, 120f);

        _rig.PetitionBars.LiftBy(120f);

        Assert.Equal(PetitionResult.Appointed, _rig.PetitionOffice.Execute(HeroId, ClanId, "o", 121f));
    }

    [Fact]
    public void Execute_RefusesWithFavourTooLow_WhenAVacantOfficeIsOneFavourShort()
    {
        Vacant("o", OfficeKind.JusticeOfThePeace);
        _rig.Favour.Set(HeroId, Crown, 29);

        PetitionResult result = _rig.PetitionOffice.Execute(HeroId, ClanId, "o", 5f);

        Assert.Equal(PetitionResult.FavourTooLow, result);
    }

    [Fact]
    public void Execute_Appoints_WhenFavourIsExactlyWhatAVacantOfficeNeeds()
    {
        Vacant("o", OfficeKind.JusticeOfThePeace);
        _rig.Favour.Set(HeroId, Crown, 30);

        PetitionResult result = _rig.PetitionOffice.Execute(HeroId, ClanId, "o", 5f);

        Assert.Equal(PetitionResult.Appointed, result);
    }

    [Fact]
    public void Execute_RefusesWithFavourTooLow_WhenFavourWouldDoForAVacantOfficeButNotAFilledOne()
    {
        _rig.Offices.Save(new Office("o", OfficeKind.JusticeOfThePeace, "essex", "essex", "clan_holder", Crown));
        _rig.Favour.Set(HeroId, Crown, 49);

        PetitionResult result = _rig.PetitionOffice.Execute(HeroId, ClanId, "o", 5f);

        Assert.Equal(PetitionResult.FavourTooLow, result);
    }

    [Fact]
    public void Execute_TurnsOutTheSittingOfficer_WhenFavourIsExactlyTwentyAboveTheBase()
    {
        _rig.Offices.Save(new Office("o", OfficeKind.JusticeOfThePeace, "essex", "essex", "clan_holder", Crown));
        _rig.Favour.Set(HeroId, Crown, 50);

        PetitionResult result = _rig.PetitionOffice.Execute(HeroId, ClanId, "o", 5f);

        Assert.Equal(PetitionResult.Appointed, result);
        Assert.Equal(ClanId, _rig.Offices.Find("o")!.HolderClanId);
    }

    [Fact]
    public void Execute_SpendsHalfTheBaseFavour_WhenAppointed()
    {
        Vacant("o", OfficeKind.JusticeOfThePeace);
        _rig.Favour.Set(HeroId, Crown, 100);

        _rig.PetitionOffice.Execute(HeroId, ClanId, "o", 5f);

        Assert.Equal(85, _rig.Favour.FavourWith(HeroId, Crown));
    }

    [Fact]
    public void Execute_SpendsOnlyHalfTheBaseFavour_WhenSupplantingASittingOfficer()
    {
        _rig.Offices.Save(new Office("o", OfficeKind.Sheriff, "essex", "essex", "clan_holder", Crown));
        _rig.Favour.Set(HeroId, Crown, 100);

        _rig.PetitionOffice.Execute(HeroId, ClanId, "o", 5f);

        Assert.Equal(75, _rig.Favour.FavourWith(HeroId, Crown));
    }

    [Fact]
    public void Execute_RoundsTheFavourSpentDown_WhenTheBaseFavourIsOdd()
    {
        Vacant("o", OfficeKind.Bailiff);
        _rig.Favour.Set(HeroId, Crown, 20);

        _rig.PetitionOffice.Execute(HeroId, ClanId, "o", 5f);

        Assert.Equal(13, _rig.Favour.FavourWith(HeroId, Crown));
    }

    [Fact]
    public void Execute_AppointsTheHouseUnderThePatron_AndStartsTheTerm()
    {
        Vacant("o", OfficeKind.Sheriff);
        _rig.Favour.Set(HeroId, Crown, 100);

        _rig.PetitionOffice.Execute(HeroId, ClanId, "o", 10f);

        Office saved = _rig.Offices.Find("o")!;
        Assert.Equal(ClanId, saved.HolderClanId);
        Assert.Equal(Crown, saved.GrantedByPatronId);
        Assert.Equal(10f, saved.HeldSinceDay);
        Assert.Equal(94f, saved.TermEndsDay);
    }

    [Fact]
    public void Execute_AsksTheLordOfTheSettlement_ForASeatOffice()
    {
        Vacant("o", OfficeKind.Steward);
        _rig.World.LordBySettlement["t1"] = "clan_lord";
        _rig.Favour.Set(HeroId, "clan_lord", 30);

        PetitionResult result = _rig.PetitionOffice.Execute(HeroId, ClanId, "o", 5f);

        Assert.Equal(PetitionResult.Appointed, result);
        Assert.Equal("clan_lord", _rig.Offices.Find("o")!.GrantedByPatronId);
    }

    [Fact]
    public void Execute_ChangesNothing_WhenThePetitionIsRefused()
    {
        Vacant("o", OfficeKind.JusticeOfThePeace);
        _rig.Favour.Set(HeroId, Crown, 10);

        _rig.PetitionOffice.Execute(HeroId, ClanId, "o", 5f);

        Assert.Equal(10, _rig.Favour.FavourWith(HeroId, Crown));
        Assert.Null(_rig.Offices.Find("o")!.HolderClanId);
    }

    [Fact]
    public void Execute_RefusesWithOwnGift_BeforeAlreadyYours()
    {
        ShireFixtures.Govern(_rig, ShireFixtures.Royal("essex", ClanId));
        _rig.Offices.Save(new Office("o", OfficeKind.JusticeOfThePeace, "essex", "essex", ClanId, ClanId));

        PetitionResult result = _rig.PetitionOffice.Execute(HeroId, ClanId, "o", 5f);

        Assert.Equal(PetitionResult.OwnGift, result);
    }

    [Fact]
    public void Execute_RefusesWithAlreadyYours_BeforeRankTooLow()
    {
        ShireFixtures.AddHouseOfRank(_rig, ClanId, Dignity.Commoner);
        Hold("o", ClanId);

        PetitionResult result = _rig.PetitionOffice.Execute(HeroId, ClanId, "o", 5f);

        Assert.Equal(PetitionResult.AlreadyYours, result);
    }

    [Fact]
    public void Execute_RefusesWithRankTooLow_BeforeTooManyOffices()
    {
        ShireFixtures.AddHouseOfRank(_rig, ClanId, Dignity.Commoner);
        Hold("held1", ClanId);
        Hold("held2", ClanId);
        Vacant("o", OfficeKind.Bailiff);

        PetitionResult result = _rig.PetitionOffice.Execute(HeroId, ClanId, "o", 5f);

        Assert.Equal(PetitionResult.RankTooLow, result);
    }

    [Fact]
    public void Execute_RefusesWithTooManyOffices_BeforePatronHostile()
    {
        Hold("held1", ClanId);
        Hold("held2", ClanId);
        Vacant("o", OfficeKind.JusticeOfThePeace);
        _rig.World.SetAtWar(ClanId, Crown);

        PetitionResult result = _rig.PetitionOffice.Execute(HeroId, ClanId, "o", 5f);

        Assert.Equal(PetitionResult.TooManyOffices, result);
    }

    [Fact]
    public void Execute_RefusesWithPatronHostile_BeforeFavourTooLow()
    {
        Vacant("o", OfficeKind.JusticeOfThePeace);
        _rig.World.SetAtWar(ClanId, Crown);

        PetitionResult result = _rig.PetitionOffice.Execute(HeroId, ClanId, "o", 5f);

        Assert.Equal(PetitionResult.PatronHostile, result);
    }

    [Fact]
    public void Refusal_IsNull_WhenThePetitionWouldSucceed()
    {
        Office office = Vacant("o", OfficeKind.JusticeOfThePeace);
        _rig.Favour.Set(HeroId, Crown, 30);

        PetitionResult? refusal = _rig.PetitionOffice.Refusal(HeroId, ClanId, office, Crown);

        Assert.Null(refusal);
    }

    [Fact]
    public void Refusal_IsNoPatron_WhenThereIsNoPatron()
    {
        Office office = Vacant("o", OfficeKind.JusticeOfThePeace);

        PetitionResult? refusal = _rig.PetitionOffice.Refusal(HeroId, ClanId, office, null);

        Assert.Equal(PetitionResult.NoPatron, refusal);
    }

    [Fact]
    public void Refusal_ChangesNothing_WhenItWouldHaveSucceeded()
    {
        Office office = Vacant("o", OfficeKind.JusticeOfThePeace);
        _rig.Favour.Set(HeroId, Crown, 30);

        _rig.PetitionOffice.Refusal(HeroId, ClanId, office, Crown);

        Assert.Equal(30, _rig.Favour.FavourWith(HeroId, Crown));
        Assert.Null(_rig.Offices.Find("o")!.HolderClanId);
    }

    [Fact]
    public void Execute_RemembersTheFavourSpentOnTheOffice()
    {
        Vacant("o", OfficeKind.JusticeOfThePeace);
        _rig.Favour.Set(HeroId, Crown, 100);

        _rig.PetitionOffice.Execute(HeroId, ClanId, "o", 5f);

        Assert.Equal(
            new FavourChange(HeroId, Crown, 100, 85, FavourCause.Office, null, 5f),
            Assert.Single(_rig.FavourHistory.Changes));
    }
}

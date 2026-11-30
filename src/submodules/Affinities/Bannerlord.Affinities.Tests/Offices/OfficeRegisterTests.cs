using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Tests.Fakes;
using Bannerlord.Affinities.Tests.JurisdictionTests;
using Xunit;

namespace Bannerlord.Affinities.Tests.OfficesTests;

public class OfficeRegisterTests
{
    private readonly Rig _rig = new();

    [Fact]
    public void IsOfRank_IsTrue_ForAnyOfficeUpToKnight_WhenTheHouseHasNoLadderRecordAndNoPeerage()
    {
        _rig.World.AddHouse("clan_a", "hero_a");

        bool ofRank = _rig.OfficeRegister.IsOfRank("clan_a", OfficeKind.Sheriff);

        Assert.True(ofRank);
    }

    [Fact]
    public void IsOfRank_IsTrue_WhenTheHouseStandsExactlyAtTheMinimumRank()
    {
        ShireFixtures.AddHouseOfRank(_rig, "clan_a", Dignity.Esquire);

        bool ofRank = _rig.OfficeRegister.IsOfRank("clan_a", OfficeKind.Steward);

        Assert.True(ofRank);
    }

    [Fact]
    public void IsOfRank_IsFalse_WhenTheHouseStandsJustBelowTheMinimumRank()
    {
        ShireFixtures.AddHouseOfRank(_rig, "clan_a", Dignity.Gentleman);

        bool ofRank = _rig.OfficeRegister.IsOfRank("clan_a", OfficeKind.Steward);

        Assert.False(ofRank);
    }

    [Fact]
    public void IsOfRank_IsFalse_ForACommonerHouse_EvenForABailiff()
    {
        ShireFixtures.AddHouseOfRank(_rig, "clan_a", Dignity.Commoner);

        bool ofRank = _rig.OfficeRegister.IsOfRank("clan_a", OfficeKind.Bailiff);

        Assert.False(ofRank);
    }

    [Fact]
    public void IsOfRank_IsTrue_WhenAPeerageLiftsTheHouseAboveTheMinimumRank()
    {
        ShireFixtures.AddHouseOfRank(_rig, "clan_a", Dignity.Gentleman);
        _rig.World.PeerageByClan["clan_a"] = Dignity.Baron;

        bool ofRank = _rig.OfficeRegister.IsOfRank("clan_a", OfficeKind.WardenOfTheMarches);

        Assert.True(ofRank);
    }

    [Theory]
    [InlineData(Dignity.Knight, Dignity.Knight, true)]
    [InlineData(Dignity.Knight, Dignity.Earl, true)]
    [InlineData(Dignity.Gentleman, Dignity.King, true)]
    [InlineData(Dignity.Earl, Dignity.Knight, false)]
    [InlineData(Dignity.King, Dignity.Baron, false)]
    public void WouldServeUnder_IsTrueUnlessTheHouseIsOfGreaterDegreeThanThePatron(
        Dignity house, Dignity patron, bool expected)
    {
        PlaceHouse("clan_a", house);
        PlaceHouse("clan_patron", patron);

        bool wouldServe = _rig.OfficeRegister.WouldServeUnder("clan_a", "clan_patron");

        Assert.Equal(expected, wouldServe);
    }

    [Fact]
    public void WouldServeUnder_IsTrue_WhenNeitherHouseHasARecord()
    {
        bool wouldServe = _rig.OfficeRegister.WouldServeUnder("clan_a", "clan_patron");

        Assert.True(wouldServe);
    }

    private void PlaceHouse(string clanId, Dignity rank)
    {
        ShireFixtures.AddHouseOfRank(_rig, clanId, rank);

        if (rank >= Dignity.Baron)
        {
            _rig.World.PeerageByClan[clanId] = rank;
        }
    }

    [Theory]
    [InlineData(0, true)]
    [InlineData(1, true)]
    [InlineData(2, false)]
    public void HasRoomFor_IsTrueBelowTwoOffices_AndFalseAtTwo(int held, bool expected)
    {
        for (int index = 0; index < held; index++)
        {
            _rig.Offices.Save(new Office("held" + index, OfficeKind.Bailiff, "s", "essex", "clan_a", "york"));
        }

        bool hasRoom = _rig.OfficeRegister.HasRoomFor("clan_a");

        Assert.Equal(expected, hasRoom);
    }

    [Fact]
    public void HasRoomFor_IgnoresOfficesOfOtherHouses_Always()
    {
        _rig.Offices.Save(new Office("a", OfficeKind.Bailiff, "s", "essex", "clan_b", "york"));
        _rig.Offices.Save(new Office("b", OfficeKind.Steward, "s", "essex", "clan_b", "york"));

        bool hasRoom = _rig.OfficeRegister.HasRoomFor("clan_a");

        Assert.True(hasRoom);
    }

    [Fact]
    public void IsAtWarWith_IsTrue_WhenTheHousesAreAtWar_InEitherDirection()
    {
        _rig.World.SetAtWar("clan_a", "york");

        Assert.True(_rig.OfficeRegister.IsAtWarWith("clan_a", "york"));
        Assert.True(_rig.OfficeRegister.IsAtWarWith("york", "clan_a"));
    }

    [Fact]
    public void IsAtWarWith_IsFalse_WhenTheHousesAreAtPeace()
    {
        bool atWar = _rig.OfficeRegister.IsAtWarWith("clan_a", "york");

        Assert.False(atWar);
    }

    [Fact]
    public void Appoint_SetsTheHolderThePatronAndTheDayHeldSince_ForAnOfficeWithNoTerm()
    {
        var office = new Office("o", OfficeKind.Bailiff, "v1", "essex");

        _rig.OfficeRegister.Appoint(office, "clan_a", "york", 12f);

        Office saved = _rig.Offices.Find("o")!;
        Assert.Equal("clan_a", saved.HolderClanId);
        Assert.Equal("york", saved.GrantedByPatronId);
        Assert.Equal(12f, saved.HeldSinceDay);
        Assert.Null(saved.TermEndsDay);
    }

    [Fact]
    public void Appoint_EndsTheTermAYearLater_ForASheriff()
    {
        var office = new Office("o", OfficeKind.Sheriff, "essex", "essex");

        _rig.OfficeRegister.Appoint(office, "clan_a", "york", 10f);

        Assert.Equal(94f, _rig.Offices.Find("o")!.TermEndsDay);
    }

    [Fact]
    public void Appoint_ReplacesTheSittingHolder_WhenTheOfficeWasFilled()
    {
        var office = new Office("o", OfficeKind.Bailiff, "v1", "essex", "clan_old", "york", 1f);

        _rig.OfficeRegister.Appoint(office, "clan_a", "york", 12f);

        Assert.Equal("clan_a", _rig.Offices.Find("o")!.HolderClanId);
    }

    [Fact]
    public void Vacate_EmptiesTheOffice_AndKeepsItsIdentity()
    {
        var office = new Office("o", OfficeKind.Sheriff, "essex", "essex", "clan_a", "york", 10f, 94f);

        _rig.OfficeRegister.Vacate(office);

        Office saved = _rig.Offices.Find("o")!;
        Assert.Equal(OfficeKind.Sheriff, saved.Kind);
        Assert.Equal("essex", saved.ShireId);
        Assert.Null(saved.HolderClanId);
        Assert.Null(saved.GrantedByPatronId);
        Assert.Null(saved.HeldSinceDay);
        Assert.Null(saved.TermEndsDay);
    }

    [Fact]
    public void VacateAllOf_EmptiesEveryOfficeOfTheHouse_AndReturnsHowManyThereWere()
    {
        _rig.Offices.Save(new Office("a", OfficeKind.Bailiff, "v1", "essex", "clan_a", "york"));
        _rig.Offices.Save(new Office("b", OfficeKind.Steward, "t1", "essex", "clan_a", "york"));

        int vacated = _rig.OfficeRegister.VacateAllOf("clan_a");

        Assert.Equal(2, vacated);
        Assert.Empty(_rig.Offices.HeldBy("clan_a"));
    }

    [Fact]
    public void VacateAllOf_LeavesTheOfficesOfOtherHousesAlone_Always()
    {
        _rig.Offices.Save(new Office("a", OfficeKind.Bailiff, "v1", "essex", "clan_a", "york"));
        _rig.Offices.Save(new Office("b", OfficeKind.Steward, "t1", "essex", "clan_b", "york"));

        _rig.OfficeRegister.VacateAllOf("clan_a");

        Assert.Equal("clan_b", _rig.Offices.Find("b")!.HolderClanId);
    }

    [Fact]
    public void VacateAllOf_ReturnsZero_WhenTheHouseHoldsNothing()
    {
        int vacated = _rig.OfficeRegister.VacateAllOf("clan_a");

        Assert.Equal(0, vacated);
    }

    [Fact]
    public void VacateGiftsOf_EmptiesTheOfficesThatPatronGave_AndReturnsHowManyThereWere()
    {
        _rig.Offices.Save(new Office("a", OfficeKind.Bailiff, "v1", "essex", "clan_a", "old-lord"));
        _rig.Offices.Save(new Office("b", OfficeKind.Steward, "t1", "essex", "clan_a", "old-lord"));

        int vacated = _rig.OfficeRegister.VacateGiftsOf("clan_a", "old-lord");

        Assert.Equal(2, vacated);
        Assert.Empty(_rig.Offices.HeldBy("clan_a"));
    }

    [Fact]
    public void VacateGiftsOf_LeavesWhatTheHouseHoldsOfAnotherPatron_Always()
    {
        _rig.Offices.Save(new Office("a", OfficeKind.Bailiff, "v1", "essex", "clan_a", "old-lord"));
        _rig.Offices.Save(new Office("s", OfficeKind.Sheriff, "essex", "essex", "clan_a", "crown"));

        int vacated = _rig.OfficeRegister.VacateGiftsOf("clan_a", "old-lord");

        Assert.Equal(1, vacated);
        Assert.Equal("s", Assert.Single(_rig.Offices.HeldBy("clan_a")).Id);
    }

    [Fact]
    public void VacateGiftsOf_LeavesTheOfficesThatPatronGaveToOtherHouses_Always()
    {
        _rig.Offices.Save(new Office("a", OfficeKind.Bailiff, "v1", "essex", "clan_a", "old-lord"));
        _rig.Offices.Save(new Office("b", OfficeKind.Steward, "t1", "essex", "clan_b", "old-lord"));

        _rig.OfficeRegister.VacateGiftsOf("clan_a", "old-lord");

        Assert.Equal("b", Assert.Single(_rig.Offices.HeldBy("clan_b")).Id);
    }
}

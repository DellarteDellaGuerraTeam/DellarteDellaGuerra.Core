using Bannerlord.Affinities.Domain.Accounts;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Tests.Fakes;
using Bannerlord.Affinities.Tests.JurisdictionTests;
using Xunit;

namespace Bannerlord.Affinities.Tests.OfficesTests;

/// <summary>
/// The bailiff of a village on church land is in the gift of the see of its shire, and what
/// follows from that for the petition, the fee, the lay lord of the village and the day's review.
/// </summary>
public class ChurchBailiffTests
{
    private const string HeroId = "hero_a";
    private const string ClanId = "clan_a";
    private const string Lord = "clan_lord";
    private const string See = "see_ely";
    private const string ChurchBailiff = "v_church:Bailiff";

    private readonly Rig _rig = new();

    public ChurchBailiffTests()
    {
        _rig.World.AddHouse(ClanId, HeroId);
        ShireFixtures.Govern(
            _rig,
            ShireFixtures.Ecclesiastical(
                "ely", "york", See, "Ely",
                ShireFixtures.Town("t1"), ShireFixtures.Castle("c1"),
                ShireFixtures.Village("v_church"), ShireFixtures.Village("v_lay")),
            ShireFixtures.Royal("essex", "york", ShireFixtures.Village("v_royal")));

        foreach (string seatId in new[] { "t1", "c1", "v_church", "v_lay", "v_royal" })
        {
            _rig.World.LordBySettlement[seatId] = Lord;
        }

        _rig.World.ChurchVillages.Add("v_church");
        _rig.Offices.Save(new Office(ChurchBailiff, OfficeKind.Bailiff, "v_church", "ely"));
    }

    private void Hold(string patronId)
    {
        _rig.Offices.Save(new Office(ChurchBailiff, OfficeKind.Bailiff, "v_church", "ely", ClanId, patronId, 3f));
    }

    [Fact]
    public void PatronOf_IsTheSee_ForTheBailiffOfAVillageOnChurchLand()
    {
        string? patron = _rig.OfficePatrons.PatronOf(_rig.Offices.Find(ChurchBailiff)!);

        Assert.Equal(See, patron);
    }

    [Fact]
    public void PatronOf_IsTheLordOfTheVillage_ForTheBailiffOfALayVillageInAChurchShire()
    {
        string? patron = _rig.OfficePatrons.PatronOf(new Office("o", OfficeKind.Bailiff, "v_lay", "ely"));

        Assert.Equal(Lord, patron);
    }

    [Theory]
    [InlineData(OfficeKind.Steward, "t1")]
    [InlineData(OfficeKind.Constable, "c1")]
    public void PatronOf_IsTheLordOfTheSeat_ForAStewardOrAConstable_EvenWhereTheSeatIsCalledChurchLand(
        OfficeKind kind, string seatId)
    {
        _rig.World.ChurchVillages.Add(seatId);

        string? patron = _rig.OfficePatrons.PatronOf(new Office("o", kind, seatId, "ely"));

        Assert.Equal(Lord, patron);
    }

    [Fact]
    public void PatronOf_IsTheLordOfTheVillage_WhenChurchLandLiesInAShireThatIsNotTheChurchs()
    {
        _rig.World.ChurchVillages.Add("v_royal");

        string? patron = _rig.OfficePatrons.PatronOf(new Office("o", OfficeKind.Bailiff, "v_royal", "essex"));

        Assert.Equal(Lord, patron);
    }

    [Fact]
    public void PatronOf_IsTheLordOfTheVillage_WhenTheChurchShireNamesNoSee()
    {
        ShireFixtures.Govern(
            _rig, ShireFixtures.Ecclesiastical("ely", "york", null, null, ShireFixtures.Village("v_church")));

        string? patron = _rig.OfficePatrons.PatronOf(_rig.Offices.Find(ChurchBailiff)!);

        Assert.Equal(Lord, patron);
    }

    [Fact]
    public void Petition_AppointsUnderTheSee_WhenTheFavourIsWithTheSee()
    {
        _rig.Favour.Set(HeroId, See, 15);

        PetitionResult result = _rig.PetitionOffice.Execute(HeroId, ClanId, ChurchBailiff, 5f);

        Assert.Equal(PetitionResult.Appointed, result);
        Assert.Equal(See, _rig.Offices.Find(ChurchBailiff)!.GrantedByPatronId);
    }

    [Fact]
    public void Petition_RefusesWithFavourTooLow_WhenTheFavourIsOnlyWithTheLordOfTheVillage()
    {
        _rig.Favour.Set(HeroId, Lord, 100);

        PetitionResult result = _rig.PetitionOffice.Execute(HeroId, ClanId, ChurchBailiff, 5f);

        Assert.Equal(PetitionResult.FavourTooLow, result);
    }

    [Fact]
    public void Petition_SpendsFavourWithTheSee_AndNoneWithTheLordOfTheVillage()
    {
        _rig.Favour.Set(HeroId, See, 20);
        _rig.Favour.Set(HeroId, Lord, 20);

        _rig.PetitionOffice.Execute(HeroId, ClanId, ChurchBailiff, 5f);

        Assert.Equal((13, 20), (_rig.Favour.FavourWith(HeroId, See), _rig.Favour.FavourWith(HeroId, Lord)));
    }

    [Fact]
    public void Petition_IsNotRefusedAsHostile_WhenTheHouseIsAtWarWithTheLordOfTheVillage()
    {
        _rig.World.SetAtWar(ClanId, Lord);
        _rig.Favour.Set(HeroId, See, 15);

        PetitionResult result = _rig.PetitionOffice.Execute(HeroId, ClanId, ChurchBailiff, 5f);

        Assert.Equal(PetitionResult.Appointed, result);
    }

    [Fact]
    public void Accounts_ChargeTheSeeAndNotTheLordOfTheVillage_ForABailiffTheSeeAppointed()
    {
        _rig.Favour.Set(HeroId, See, 15);
        _rig.PetitionOffice.Execute(HeroId, ClanId, ChurchBailiff, 5f);

        IReadOnlyList<AccountLine> lines = _rig.OfficeAccounts.Draw();

        Assert.Equal(19, ShireFixtures.Amount(lines, ClanId, AccountKind.OfficeFees));
        Assert.Equal(-19, ShireFixtures.Amount(lines, See, AccountKind.OfficeFeesPaid));
        Assert.Equal(0, ShireFixtures.Amount(lines, Lord, AccountKind.OfficeFeesPaid));
    }

    [Fact]
    public void Grant_RefusesWithNotYourGift_WhenTheLordOfTheVillageGivesItsChurchBailiff()
    {
        _rig.Indentures.Save(new Indenture(ClanId, Lord, 0, 0f));

        GrantOfficeResult result = _rig.GrantOffice.Execute(Lord, ChurchBailiff, ClanId, 5f);

        Assert.Equal(GrantOfficeResult.NotYourGift, result);
        Assert.Null(_rig.Offices.Find(ChurchBailiff)!.HolderClanId);
    }

    [Fact]
    public void TakeBack_RefusesTheLordOfTheVillage_WhenTheSeeGaveTheBailiffsPlace()
    {
        Hold(See);

        TakeBackOfficeResult result = _rig.TakeBackOffice.Execute(Lord, ChurchBailiff);

        Assert.Equal(TakeBackOfficeResult.NotYourGrant, result);
        Assert.Equal(ClanId, _rig.Offices.Find(ChurchBailiff)!.HolderClanId);
    }

    [Fact]
    public void FillVacancies_LeavesAChurchBailiffVacant_EvenWhenTheLordOfTheVillageHasRetainers()
    {
        _rig.Indentures.Save(new Indenture(ClanId, Lord, 0, 0f));

        IReadOnlyList<Office> filled = _rig.FillVacancies.Execute(5f, null);

        Assert.Empty(filled);
        Assert.Null(_rig.Offices.Find(ChurchBailiff)!.HolderClanId);
    }

    [Fact]
    public void Review_KeepsAChurchBailiff_WhenTheVillageChangesItsLord()
    {
        Hold(See);
        _rig.World.LordBySettlement["v_church"] = "clan_new_lord";

        IReadOnlyList<Vacancy> vacancies = _rig.ReviewOffices.Execute(10f);

        Assert.Empty(vacancies);
        Assert.Equal(ClanId, _rig.Offices.Find(ChurchBailiff)!.HolderClanId);
    }

    [Fact]
    public void Review_KeepsAChurchBailiff_WhenHisHouseIsAtWarWithTheLordOfTheVillage()
    {
        Hold(See);
        _rig.World.SetAtWar(ClanId, Lord);

        IReadOnlyList<Vacancy> vacancies = _rig.ReviewOffices.Execute(10f);

        Assert.Empty(vacancies);
    }

    [Fact]
    public void Review_VacatesAChurchBailiffALayLordGave_WhenNoSeeHasKeptHim()
    {
        Hold(Lord);

        IReadOnlyList<Vacancy> vacancies = _rig.ReviewOffices.Execute(10f);

        Assert.Equal(VacancyReason.NewPatron, Assert.Single(vacancies).Reason);
    }
}

using Bannerlord.Affinities.Domain.Accounts;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Tests.Fakes;
using Bannerlord.Affinities.Tests.JurisdictionTests;
using Xunit;

namespace Bannerlord.Affinities.Tests.OfficesTests;

public class SeesKeepOfficersUseCaseTests
{
    private const string Lord = "clan_lord";
    private const string See = "see_ely";

    private readonly Rig _rig = new();
    private readonly SeesKeepOfficersUseCase _seesKeepOfficers;

    public SeesKeepOfficersUseCaseTests()
    {
        ShireFixtures.Govern(
            _rig,
            ShireFixtures.Ecclesiastical(
                "ely", "york", See, "Ely", ShireFixtures.Village("v_church"), ShireFixtures.Village("v_lay")));
        _rig.World.LordBySettlement["v_church"] = Lord;
        _rig.World.LordBySettlement["v_lay"] = Lord;
        _rig.World.ChurchVillages.Add("v_church");
        _seesKeepOfficers = new SeesKeepOfficersUseCase(_rig.Offices, _rig.OfficePatrons, _rig.ShireMap);
    }

    private void Hold(string seatId, string? patronId)
    {
        _rig.Offices.Save(new Office("o", OfficeKind.Bailiff, seatId, "ely", "clan_a", patronId, 3f));
    }

    [Fact]
    public void Execute_HandsTheOfficerToTheSee_WhenALayLordGaveThePlaceOfAChurchBailiff()
    {
        Hold("v_church", Lord);

        _seesKeepOfficers.Execute();

        Assert.Equal(See, _rig.Offices.Find("o")!.GrantedByPatronId);
    }

    [Fact]
    public void Execute_LeavesTheHolderAndTheDayHeTookThePlace_WhenItHandsHimToTheSee()
    {
        Hold("v_church", Lord);

        _seesKeepOfficers.Execute();

        Office saved = _rig.Offices.Find("o")!;
        Assert.Equal(("clan_a", 3f), (saved.HolderClanId, saved.HeldSinceDay));
    }

    [Fact]
    public void Execute_ReturnsHowManyOfficersTheSeesKept()
    {
        Hold("v_church", Lord);
        _rig.Offices.Save(new Office("lay", OfficeKind.Bailiff, "v_lay", "ely", "clan_b", Lord));

        int kept = _seesKeepOfficers.Execute();

        Assert.Equal(1, kept);
    }

    [Fact]
    public void Execute_HandsOverAnOfficerWhoseGrantWasNeverRecorded()
    {
        Hold("v_church", null);

        _seesKeepOfficers.Execute();

        Assert.Equal(See, _rig.Offices.Find("o")!.GrantedByPatronId);
    }

    [Fact]
    public void Execute_HandsOverAShireOfficer_WhenHisShireHasComeUnderASee()
    {
        _rig.Offices.Save(new Office("sheriff", OfficeKind.Sheriff, "ely", "ely", "clan_a", "york", 3f, 87f));

        _seesKeepOfficers.Execute();

        Assert.Equal(See, _rig.Offices.Find("sheriff")!.GrantedByPatronId);
    }

    [Fact]
    public void Execute_LeavesALayBailiffWithHisLord()
    {
        Hold("v_lay", Lord);

        int kept = _seesKeepOfficers.Execute();

        Assert.Equal(0, kept);
        Assert.Equal(Lord, _rig.Offices.Find("o")!.GrantedByPatronId);
    }

    [Fact]
    public void Execute_LeavesTheOfficeForTheReview_WhenItsGiftPassedToAnotherHouse()
    {
        Hold("v_lay", "clan_old_lord");

        int kept = _seesKeepOfficers.Execute();

        Assert.Equal(0, kept);
        Assert.Equal("clan_old_lord", _rig.Offices.Find("o")!.GrantedByPatronId);
    }

    [Fact]
    public void Execute_LeavesAVacantChurchOfficeVacant()
    {
        _rig.Offices.Save(new Office("o", OfficeKind.Bailiff, "v_church", "ely"));

        int kept = _seesKeepOfficers.Execute();

        Assert.Equal(0, kept);
        Assert.Null(_rig.Offices.Find("o")!.GrantedByPatronId);
    }

    [Fact]
    public void Execute_KeepsNobodyAgain_WhenRunASecondTime()
    {
        Hold("v_church", Lord);
        _seesKeepOfficers.Execute();

        int kept = _seesKeepOfficers.Execute();

        Assert.Equal(0, kept);
    }

    [Fact]
    public void Review_KeepsTheOfficer_OnceTheSeeHasKeptHim()
    {
        Hold("v_church", Lord);
        _seesKeepOfficers.Execute();

        IReadOnlyList<Vacancy> vacancies = _rig.ReviewOffices.Execute(10f);

        Assert.Empty(vacancies);
        Assert.Equal("clan_a", _rig.Offices.Find("o")!.HolderClanId);
    }

    [Fact]
    public void Accounts_ChargeTheSeeAndNoLongerTheLayLord_OnceTheSeeHasKeptTheOfficer()
    {
        Hold("v_church", Lord);
        _seesKeepOfficers.Execute();

        IReadOnlyList<AccountLine> lines = _rig.OfficeAccounts.Draw();

        Assert.Equal(-19, ShireFixtures.Amount(lines, See, AccountKind.OfficeFeesPaid));
        Assert.Equal(0, ShireFixtures.Amount(lines, Lord, AccountKind.OfficeFeesPaid));
    }
}

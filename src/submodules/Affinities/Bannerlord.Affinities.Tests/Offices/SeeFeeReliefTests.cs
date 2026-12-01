using Bannerlord.Affinities.Domain.Accounts;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Tests.Fakes;
using Bannerlord.Affinities.Tests.JurisdictionTests;
using Xunit;

namespace Bannerlord.Affinities.Tests.OfficesTests;

/// <summary>A justice's fee is 30 a day and a warden's 143; the farm is fifteen parts in a hundred of the tax.</summary>
public class SeeFeeReliefTests
{
    private const string See = "see_ely";

    private readonly Rig _rig = new();

    public SeeFeeReliefTests()
    {
        ShireFixtures.Govern(_rig, ShireFixtures.Ecclesiastical("ely", "york", See, "Ely", ShireFixtures.Town("t1")));
        _rig.World.LordBySettlement["t1"] = "clan_a";
        Officer("ely:JusticeOfThePeace", OfficeKind.JusticeOfThePeace, "clan_b", See);
    }

    [Fact]
    public void Execute_PaysTheFeeInFull_WhenTheDaysFarmCoversIt()
    {
        _rig.World.TaxBySettlement["t1"] = 1000;

        _rig.CloseDay.Execute();

        Assert.Equal(30, FeesOf("clan_b"));
        Assert.Equal(120, _rig.SeeTreasury.BalanceOf(See));
    }

    [Fact]
    public void Execute_PaysNoFee_WhenTheSeeHasNeitherFarmNorTreasure()
    {
        _rig.CloseDay.Execute();

        Assert.Equal(0, FeesOf("clan_b"));
        Assert.Equal(0, _rig.SeeTreasury.BalanceOf(See));
    }

    [Fact]
    public void Execute_CutsEveryFeeOfTheSeeInTheSameProportion_WhenItCannotPayThemAll()
    {
        Officer("ely:Warden", OfficeKind.WardenOfTheMarches, "clan_c", See);
        _rig.World.TaxBySettlement["t1"] = 400;

        _rig.CloseDay.Execute();

        Assert.Equal(10, FeesOf("clan_b"));
        Assert.Equal(49, FeesOf("clan_c"));
    }

    [Fact]
    public void Execute_ChargesTheSeeOnlyWhatItPaid_WhenTheFeesAreCut()
    {
        Officer("ely:Warden", OfficeKind.WardenOfTheMarches, "clan_c", See);
        _rig.World.TaxBySettlement["t1"] = 400;

        _rig.CloseDay.Execute();

        Assert.Equal(-59, ShireFixtures.Amount(_rig.AccountBook.LinesOf(See), See, AccountKind.OfficeFeesPaid));
        Assert.Equal(1, _rig.SeeTreasury.BalanceOf(See));
    }

    [Fact]
    public void Execute_SpendsTheTreasuryDownToNothingAndNoFurther_WhenThereIsNoFarm()
    {
        _rig.SeeTreasury.Deposit(See, 50);

        _rig.CloseDay.Execute();
        int firstDay = FeesOf("clan_b");
        _rig.CloseDay.Execute();
        int secondDay = FeesOf("clan_b");
        _rig.CloseDay.Execute();
        int thirdDay = FeesOf("clan_b");

        Assert.Equal((30, 20, 0), (firstDay, secondDay, thirdDay));
        Assert.Equal(0, _rig.SeeTreasury.BalanceOf(See));
    }

    [Fact]
    public void Execute_PaysNoFee_WhileTheTreasuryIsStillInDebtAfterTheDaysFarm()
    {
        _rig.SeeTreasury.Deposit(See, -100);
        _rig.World.TaxBySettlement["t1"] = 400;

        _rig.CloseDay.Execute();

        Assert.Equal(0, FeesOf("clan_b"));
        Assert.Equal(-40, _rig.SeeTreasury.BalanceOf(See));
    }

    [Fact]
    public void Execute_PaysTheFeesInFullAgain_OnceTheFarmHasClearedTheDebt()
    {
        _rig.SeeTreasury.Deposit(See, -100);
        _rig.World.TaxBySettlement["t1"] = 400;

        _rig.CloseDay.Execute();
        _rig.CloseDay.Execute();
        int secondDay = FeesOf("clan_b");
        int afterSecondDay = _rig.SeeTreasury.BalanceOf(See);
        _rig.CloseDay.Execute();

        Assert.Equal((20, 0), (secondDay, afterSecondDay));
        Assert.Equal(30, FeesOf("clan_b"));
        Assert.Equal(30, _rig.SeeTreasury.BalanceOf(See));
    }

    [Fact]
    public void Execute_LeavesTheFeeALayPatronPaysAsItIs_ThoughHeHasNoGold()
    {
        Officer("t1:Steward", OfficeKind.Steward, "clan_d", "clan_a");

        _rig.CloseDay.Execute();

        Assert.Equal(48, FeesOf("clan_d"));
        Assert.Equal(-48, ShireFixtures.Amount(_rig.AccountBook.LinesOf("clan_a"), "clan_a", AccountKind.OfficeFeesPaid));
    }

    [Fact]
    public void Draw_TakesBackNothing_ForAnOfficeOfTheSeeThatStandsVacant()
    {
        _rig.Offices.Save(new Office("ely:Warden", OfficeKind.WardenOfTheMarches, "ely", "ely"));

        IReadOnlyList<AccountLine> lines = Relief().Draw(new[] { new AccountLine(See, AccountKind.ShireFarm, 30) });

        Assert.Empty(lines);
    }

    [Fact]
    public void IsShort_IsTrue_ForASeeThatCouldNotPayInFullAtTheLastAccounts()
    {
        SeeFeeRelief relief = Relief();

        relief.Draw(new[] { new AccountLine(See, AccountKind.ShireFarm, 10) });

        Assert.True(relief.IsShort(See));
    }

    [Fact]
    public void IsShort_IsFalse_OnceTheSeePaysInFullAgain()
    {
        SeeFeeRelief relief = Relief();
        relief.Draw(new[] { new AccountLine(See, AccountKind.ShireFarm, 10) });

        relief.Draw(new[] { new AccountLine(See, AccountKind.ShireFarm, 30) });

        Assert.False(relief.IsShort(See));
    }

    private SeeFeeRelief Relief() =>
        new(_rig.Offices, _rig.OfficeCatalogue, _rig.DailyRate, _rig.ShireMap, _rig.SeeTreasury);

    private void Officer(string officeId, OfficeKind kind, string holderClanId, string patronId)
    {
        _rig.Offices.Save(new Office(officeId, kind, "ely", "ely", holderClanId, patronId));
    }

    private int FeesOf(string clanId) =>
        ShireFixtures.Amount(_rig.AccountBook.LinesOf(clanId), clanId, AccountKind.OfficeFees);
}

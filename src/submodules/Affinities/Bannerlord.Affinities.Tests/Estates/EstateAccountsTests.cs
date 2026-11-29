using Bannerlord.Affinities.Domain.Accounts;
using Bannerlord.Affinities.Domain.Estates;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.EstatesTests;

public sealed class EstateAccountsTests
{
    private static Rig SceneWithManor(int rent = 4200)
    {
        var rig = ManorScene.Create();
        rig.Manors.Save(ManorScene.Lesser("m1", ManorScene.Holder, rent));

        return rig;
    }

    [Fact]
    public void Draw_CreditsTheHolderTheDailyRent_ForAManorHeldByAnotherHouse()
    {
        var rig = SceneWithManor(4200);

        IReadOnlyList<AccountLine> lines = rig.EstateAccounts.Draw();

        AccountLine credit = Assert.Single(lines, line => line.PartyId == ManorScene.Holder);
        Assert.Equal(AccountKind.ManorRents, credit.Kind);
        Assert.Equal(50, credit.Amount);
    }

    [Fact]
    public void Draw_DebitsTheLordOfTheVillageTheSameAmount_ForAManorHeldByAnotherHouse()
    {
        var rig = SceneWithManor(4200);

        IReadOnlyList<AccountLine> lines = rig.EstateAccounts.Draw();

        AccountLine debit = Assert.Single(lines, line => line.PartyId == ManorScene.Lord);
        Assert.Equal(AccountKind.ManorRentsPaid, debit.Kind);
        Assert.Equal(-50, debit.Amount);
    }

    [Fact]
    public void Draw_CreatesNoGold_ForAManorHeldByAnotherHouse()
    {
        var rig = SceneWithManor(3600);

        IReadOnlyList<AccountLine> lines = rig.EstateAccounts.Draw();

        Assert.Equal(2, lines.Count);
        Assert.Equal(0, lines.Sum(line => line.Amount));
    }

    [Theory]
    [InlineData(3600, 43)]
    [InlineData(4200, 50)]
    [InlineData(6000, 71)]
    [InlineData(1200, 14)]
    [InlineData(41, 0)]
    [InlineData(63, 1)]
    public void Draw_RoundsTheDailyRentFromTheAnnualRentOverEightyFourDays(int annualRent, int expectedDaily)
    {
        var rig = SceneWithManor(annualRent);

        IReadOnlyList<AccountLine> lines = rig.EstateAccounts.Draw();

        Assert.Equal(expectedDaily, lines.Single(line => line.PartyId == ManorScene.Holder).Amount);
    }

    [Fact]
    public void Draw_AddsTwoLinesPerManor_WhenTheHouseHoldsSeveral()
    {
        var rig = SceneWithManor(4200);
        rig.Manors.Save(ManorScene.Lesser("m2", ManorScene.Holder, 8400));

        IReadOnlyList<AccountLine> lines = rig.EstateAccounts.Draw();

        Assert.Equal(4, lines.Count);
        Assert.Equal(150, lines.Where(line => line.PartyId == ManorScene.Holder).Sum(line => line.Amount));
        Assert.Equal(-150, lines.Where(line => line.PartyId == ManorScene.Lord).Sum(line => line.Amount));
    }

    [Fact]
    public void Draw_IsEmpty_ForTheDemesne()
    {
        var rig = ManorScene.Create();
        rig.Manors.Save(ManorScene.Demesne("d1", ManorScene.Lord));

        IReadOnlyList<AccountLine> lines = rig.EstateAccounts.Draw();

        Assert.Empty(lines);
    }

    [Fact]
    public void Draw_IsEmpty_ForALesserManorHeldByTheLordOfItsVillage()
    {
        var rig = ManorScene.Create();
        rig.Manors.Save(ManorScene.Lesser("m1", ManorScene.Lord));

        IReadOnlyList<AccountLine> lines = rig.EstateAccounts.Draw();

        Assert.Empty(lines);
    }

    [Fact]
    public void Draw_IsEmpty_ForChurchLand()
    {
        var rig = ManorScene.Create();
        rig.Manors.Save(ManorScene.Lesser("c1", ManorScene.Holder) with { IsChurchLand = true });

        IReadOnlyList<AccountLine> lines = rig.EstateAccounts.Draw();

        Assert.Empty(lines);
    }

    [Fact]
    public void Draw_IsEmpty_ForAManorWithNoHolder()
    {
        var rig = ManorScene.Create();
        rig.Manors.Save(ManorScene.Lesser("m1", null));

        IReadOnlyList<AccountLine> lines = rig.EstateAccounts.Draw();

        Assert.Empty(lines);
    }

    [Theory]
    [InlineData(ManorStatus.InLivery)]
    [InlineData(ManorStatus.InWardship)]
    public void Draw_IsEmpty_ForAManorInLiveryOrWardship(ManorStatus status)
    {
        var rig = ManorScene.Create();
        rig.Manors.Save(ManorScene.Lesser("m1", ManorScene.Holder) with { Status = status, GuardianClanId = ManorScene.Lord });

        IReadOnlyList<AccountLine> lines = rig.EstateAccounts.Draw();

        Assert.Empty(lines);
    }

    [Fact]
    public void Draw_IsEmpty_WhenTheVillageIsRavaged()
    {
        var rig = SceneWithManor();
        rig.World.RavagedVillages.Add(ManorScene.Village);

        IReadOnlyList<AccountLine> lines = rig.EstateAccounts.Draw();

        Assert.Empty(lines);
    }

    [Fact]
    public void Draw_IsEmpty_WhenTheHolderIsAtWarWithTheLord()
    {
        var rig = SceneWithManor();
        rig.World.SetAtWar(ManorScene.Holder, ManorScene.Lord);

        IReadOnlyList<AccountLine> lines = rig.EstateAccounts.Draw();

        Assert.Empty(lines);
    }

    [Fact]
    public void Draw_ResumesTheRent_WhenPeaceIsMade()
    {
        var rig = SceneWithManor();
        rig.World.SetAtWar(ManorScene.Holder, ManorScene.Lord);
        rig.World.SetAtPeace(ManorScene.Holder, ManorScene.Lord);

        IReadOnlyList<AccountLine> lines = rig.EstateAccounts.Draw();

        Assert.Equal(2, lines.Count);
    }

    [Fact]
    public void Draw_CreditsOnlyTheHolder_WhenTheVillageHasNoLord()
    {
        var rig = SceneWithManor(4200);
        rig.World.LordBySettlement.Remove(ManorScene.Village);

        IReadOnlyList<AccountLine> lines = rig.EstateAccounts.Draw();

        AccountLine credit = Assert.Single(lines);
        Assert.Equal(ManorScene.Holder, credit.PartyId);
        Assert.Equal(50, credit.Amount);
    }

    [Fact]
    public void Draw_IsEmpty_WhenThereAreNoManors()
    {
        var rig = ManorScene.Create();

        IReadOnlyList<AccountLine> lines = rig.EstateAccounts.Draw();

        Assert.Empty(lines);
    }
}

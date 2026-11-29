using Bannerlord.Affinities.Domain.Estates;
using Xunit;

namespace Bannerlord.Affinities.Tests.EstatesTests;

public sealed class EstateIncomeTests
{
    [Fact]
    public void AnnualIncomeOf_SumsTheRentOfEveryHeldManor_ForAHouseWithSeveral()
    {
        var rig = ManorScene.Create();
        rig.Manors.Save(ManorScene.Lesser("m1", ManorScene.Holder, 3600));
        rig.Manors.Save(ManorScene.Lesser("m2", ManorScene.Holder, 1200));

        int income = rig.EstateIncome.AnnualIncomeOf(ManorScene.Holder);

        Assert.Equal(4800, income);
    }

    [Fact]
    public void AnnualIncomeOf_IgnoresOtherHousesManors_ForAHouseWithNone()
    {
        var rig = ManorScene.Create();
        rig.Manors.Save(ManorScene.Lesser("m1", ManorScene.Lord, 3600));

        int income = rig.EstateIncome.AnnualIncomeOf(ManorScene.Holder);

        Assert.Equal(0, income);
    }

    [Theory]
    [InlineData(ManorStatus.InLivery)]
    [InlineData(ManorStatus.InWardship)]
    public void AnnualIncomeOf_ExcludesManors_InLiveryOrWardship(ManorStatus status)
    {
        var rig = ManorScene.Create();
        rig.Manors.Save(ManorScene.Lesser("m1", ManorScene.Holder) with { Status = status, GuardianClanId = ManorScene.Lord });

        int income = rig.EstateIncome.AnnualIncomeOf(ManorScene.Holder);

        Assert.Equal(0, income);
    }

    [Fact]
    public void AnnualIncomeOf_CountsTheRentAnyway_WhenTheVillageIsRavaged()
    {
        var rig = ManorScene.Create();
        rig.Manors.Save(ManorScene.Lesser("m1", ManorScene.Holder, 3600));
        rig.World.RavagedVillages.Add(ManorScene.Village);

        int income = rig.EstateIncome.AnnualIncomeOf(ManorScene.Holder);

        Assert.Equal(3600, income);
    }

    [Fact]
    public void CollectorOf_ReturnsTheHolder_ForAnOrdinaryManor()
    {
        var rig = ManorScene.Create();
        Manor manor = ManorScene.Lesser("m1", ManorScene.Holder);

        string? collector = rig.EstateIncome.CollectorOf(manor);

        Assert.Equal(ManorScene.Holder, collector);
    }

    [Fact]
    public void CollectorOf_ReturnsTheLord_ForTheDemesneHeldByTheLord()
    {
        var rig = ManorScene.Create();
        Manor manor = ManorScene.Demesne("d1", ManorScene.Lord);

        string? collector = rig.EstateIncome.CollectorOf(manor);

        Assert.Equal(ManorScene.Lord, collector);
    }

    [Fact]
    public void CollectorOf_ReturnsNobody_ForChurchLand()
    {
        var rig = ManorScene.Create();
        Manor manor = ManorScene.Lesser("m1", ManorScene.Holder) with { IsChurchLand = true };

        string? collector = rig.EstateIncome.CollectorOf(manor);

        Assert.Null(collector);
    }

    [Fact]
    public void CollectorOf_ReturnsNobody_WhenTheVillageIsRavaged()
    {
        var rig = ManorScene.Create();
        rig.World.RavagedVillages.Add(ManorScene.Village);
        Manor manor = ManorScene.Lesser("m1", ManorScene.Holder);

        string? collector = rig.EstateIncome.CollectorOf(manor);

        Assert.Null(collector);
    }

    [Fact]
    public void CollectorOf_ReturnsTheHolderAgain_WhenTheVillageIsNoLongerRavaged()
    {
        var rig = ManorScene.Create();
        rig.World.RavagedVillages.Add(ManorScene.Village);
        rig.World.RavagedVillages.Remove(ManorScene.Village);
        Manor manor = ManorScene.Lesser("m1", ManorScene.Holder);

        string? collector = rig.EstateIncome.CollectorOf(manor);

        Assert.Equal(ManorScene.Holder, collector);
    }

    [Fact]
    public void CollectorOf_ReturnsNobody_WhenTheHolderIsAtWarWithTheLord()
    {
        var rig = ManorScene.Create();
        rig.World.SetAtWar(ManorScene.Holder, ManorScene.Lord);
        Manor manor = ManorScene.Lesser("m1", ManorScene.Holder);

        string? collector = rig.EstateIncome.CollectorOf(manor);

        Assert.Null(collector);
    }

    [Fact]
    public void CollectorOf_ReturnsTheGuardian_ForAManorInLivery()
    {
        var rig = ManorScene.Create();
        Manor manor = ManorScene.Lesser("m1", ManorScene.Holder) with
        {
            Status = ManorStatus.InLivery,
            GuardianClanId = ManorScene.Lord
        };

        string? collector = rig.EstateIncome.CollectorOf(manor);

        Assert.Equal(ManorScene.Lord, collector);
    }

    [Fact]
    public void CollectorOf_ReturnsTheGuardian_ForAManorInWardship()
    {
        var rig = ManorScene.Create();
        Manor manor = ManorScene.Lesser("m1", ManorScene.Holder) with
        {
            Status = ManorStatus.InWardship,
            GuardianClanId = ManorScene.Lord
        };

        string? collector = rig.EstateIncome.CollectorOf(manor);

        Assert.Equal(ManorScene.Lord, collector);
    }

    [Fact]
    public void CollectorOf_ReturnsTheGuardian_ForAManorInLiveryWhoseHolderIsAtWarWithTheLord()
    {
        var rig = ManorScene.Create();
        rig.World.SetAtWar(ManorScene.Holder, ManorScene.Lord);
        Manor manor = ManorScene.Lesser("m1", ManorScene.Holder) with
        {
            Status = ManorStatus.InLivery,
            GuardianClanId = ManorScene.Lord
        };

        string? collector = rig.EstateIncome.CollectorOf(manor);

        Assert.Equal(ManorScene.Lord, collector);
    }

    [Fact]
    public void CollectorOf_ReturnsNobody_ForAManorInLiveryInARavagedVillage()
    {
        var rig = ManorScene.Create();
        rig.World.RavagedVillages.Add(ManorScene.Village);
        Manor manor = ManorScene.Lesser("m1", ManorScene.Holder) with
        {
            Status = ManorStatus.InLivery,
            GuardianClanId = ManorScene.Lord
        };

        string? collector = rig.EstateIncome.CollectorOf(manor);

        Assert.Null(collector);
    }

    [Fact]
    public void CollectorOf_ReturnsNobody_ForAManorInLiveryWithNoGuardian()
    {
        var rig = ManorScene.Create();
        Manor manor = ManorScene.Lesser("m1", ManorScene.Holder) with { Status = ManorStatus.InLivery };

        string? collector = rig.EstateIncome.CollectorOf(manor);

        Assert.Null(collector);
    }

    [Fact]
    public void IsAtOddsWithLord_IsTrue_WhenTheHolderIsAtWarWithTheLord()
    {
        var rig = ManorScene.Create();
        rig.World.SetAtWar(ManorScene.Holder, ManorScene.Lord);
        Manor manor = ManorScene.Lesser("m1", ManorScene.Holder);

        bool atOdds = rig.EstateIncome.IsAtOddsWithLord(manor);

        Assert.True(atOdds);
    }

    [Fact]
    public void IsAtOddsWithLord_IsTrue_WhenTheWarWasDeclaredByTheLord()
    {
        var rig = ManorScene.Create();
        rig.World.SetAtWar(ManorScene.Lord, ManorScene.Holder);
        Manor manor = ManorScene.Lesser("m1", ManorScene.Holder);

        bool atOdds = rig.EstateIncome.IsAtOddsWithLord(manor);

        Assert.True(atOdds);
    }

    [Fact]
    public void IsAtOddsWithLord_IsFalse_WhenTheHolderIsAtPeaceWithTheLord()
    {
        var rig = ManorScene.Create();
        Manor manor = ManorScene.Lesser("m1", ManorScene.Holder);

        bool atOdds = rig.EstateIncome.IsAtOddsWithLord(manor);

        Assert.False(atOdds);
    }

    [Fact]
    public void IsAtOddsWithLord_IsFalse_WhenTheHolderIsAtWarWithSomeoneElse()
    {
        var rig = ManorScene.Create();
        rig.World.AddHouse("other", "otherH");
        rig.World.SetAtWar(ManorScene.Holder, "other");
        Manor manor = ManorScene.Lesser("m1", ManorScene.Holder);

        bool atOdds = rig.EstateIncome.IsAtOddsWithLord(manor);

        Assert.False(atOdds);
    }

    [Fact]
    public void IsAtOddsWithLord_IsFalse_WhenTheHolderIsTheLord()
    {
        var rig = ManorScene.Create();
        rig.World.SetAtWar(ManorScene.Lord, ManorScene.Lord);
        Manor manor = ManorScene.Lesser("m1", ManorScene.Lord);

        bool atOdds = rig.EstateIncome.IsAtOddsWithLord(manor);

        Assert.False(atOdds);
    }

    [Fact]
    public void IsAtOddsWithLord_IsFalse_WhenNobodyHoldsTheManor()
    {
        var rig = ManorScene.Create();
        Manor manor = ManorScene.Lesser("m1", null);

        bool atOdds = rig.EstateIncome.IsAtOddsWithLord(manor);

        Assert.False(atOdds);
    }

    [Fact]
    public void IsAtOddsWithLord_IsFalse_WhenTheVillageHasNoLord()
    {
        var rig = ManorScene.Create();
        rig.World.LordBySettlement.Remove(ManorScene.Village);
        rig.World.SetAtWar(ManorScene.Holder, ManorScene.Lord);
        Manor manor = ManorScene.Lesser("m1", ManorScene.Holder);

        bool atOdds = rig.EstateIncome.IsAtOddsWithLord(manor);

        Assert.False(atOdds);
    }
}

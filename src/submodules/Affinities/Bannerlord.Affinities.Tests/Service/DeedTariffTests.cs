using Xunit;
using Bannerlord.Affinities.Domain.Service;

namespace Bannerlord.Affinities.Tests.ServiceTests;

public class DeedTariffTests
{
    [Theory]
    [InlineData(DeedKind.BattleWon, 8)]
    [InlineData(DeedKind.BattleLost, 3)]
    [InlineData(DeedKind.TournamentWon, 6)]
    [InlineData(DeedKind.WeekOfService, 4)]
    [InlineData(DeedKind.OfficeServed, 6)]
    [InlineData(DeedKind.Desertion, -25)]
    [InlineData(DeedKind.EarlyDischarge, -10)]
    [InlineData(DeedKind.PeaceKept, 3)]
    [InlineData(DeedKind.Offering, 5)]
    [InlineData(DeedKind.SkirmishWon, 8)]
    [InlineData(DeedKind.MusterAnswered, 6)]
    [InlineData(DeedKind.MusterShirked, -8)]
    public void FavourFor_ReturnsTheTariffedAmount_ForEachKindOfDeed(DeedKind kind, int expected)
    {
        var tariff = new DeedTariff(new Bannerlord.Affinities.Domain.Duties.DutyRules(), new Bannerlord.Affinities.Domain.Mustering.MusterRules());

        int favour = tariff.FavourFor(kind);

        Assert.Equal(expected, favour);
    }

    [Fact]
    public void FavourFor_ReturnsZero_ForAKindOfDeedTheTariffDoesNotKnow()
    {
        var tariff = new DeedTariff(new Bannerlord.Affinities.Domain.Duties.DutyRules(), new Bannerlord.Affinities.Domain.Mustering.MusterRules());

        int favour = tariff.FavourFor((DeedKind)99);

        Assert.Equal(0, favour);
    }

    [Fact]
    public void FavourFor_CoversEveryKindOfDeed_WithANonZeroAmount()
    {
        var tariff = new DeedTariff(new Bannerlord.Affinities.Domain.Duties.DutyRules(), new Bannerlord.Affinities.Domain.Mustering.MusterRules());

        foreach (DeedKind kind in Enum.GetValues<DeedKind>())
        {
            Assert.NotEqual(0, tariff.FavourFor(kind));
        }
    }
}

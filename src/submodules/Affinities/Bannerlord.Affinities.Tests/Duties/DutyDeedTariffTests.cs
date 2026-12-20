using Bannerlord.Affinities.Domain.Duties;
using Bannerlord.Affinities.Domain.Mustering;
using Bannerlord.Affinities.Domain.Service;
using Xunit;

namespace Bannerlord.Affinities.Tests.DutiesTests;

public class DutyDeedTariffTests
{
    [Theory]
    [InlineData(DeedKind.DutyDone, 4)]
    [InlineData(DeedKind.DutyNeglected, -6)]
    [InlineData(DeedKind.LordsManMaintained, 5)]
    [InlineData(DeedKind.LordsManFailed, -5)]
    [InlineData(DeedKind.JusticeSold, -8)]
    public void FavourFor_PricesTheDeedsOfDuty_AsTheDutyRulesSay(DeedKind kind, int expected)
    {
        Assert.Equal(expected, new DeedTariff(new DutyRules(), new MusterRules()).FavourFor(kind));
    }

    [Fact]
    public void FavourFor_ReadsTheDutyRulesItIsGiven()
    {
        var tariff = new DeedTariff(new DutyRules(FavourForDutyDone: 7), new MusterRules());

        Assert.Equal(7, tariff.FavourFor(DeedKind.DutyDone));
    }

    [Fact]
    public void FavourFor_ReadsTheMusterRulesItIsGiven()
    {
        var tariff = new DeedTariff(new DutyRules(), new MusterRules(FavourForAnswering: 9, FavourForShirking: -3));

        Assert.Equal(9, tariff.FavourFor(DeedKind.MusterAnswered));
        Assert.Equal(-3, tariff.FavourFor(DeedKind.MusterShirked));
    }

    [Theory]
    [InlineData(Domain.Offices.OfficeKind.Bailiff, 150)]
    [InlineData(Domain.Offices.OfficeKind.Steward, 400)]
    [InlineData(Domain.Offices.OfficeKind.Constable, 400)]
    [InlineData(Domain.Offices.OfficeKind.JusticeOfThePeace, 300)]
    [InlineData(Domain.Offices.OfficeKind.Sheriff, 600)]
    [InlineData(Domain.Offices.OfficeKind.WardenOfTheMarches, 600)]
    public void PerquisitesOf_PaysEachOfficeItsSum(Domain.Offices.OfficeKind kind, int expected)
    {
        Assert.Equal(expected, new DutyRules().PerquisitesOf(kind));
    }

    [Fact]
    public void DeedTariff_HasOneConstructor_ThatTakesItsRules()
    {
        var constructor = Assert.Single(typeof(DeedTariff).GetConstructors());

        Assert.Equal(new[] { typeof(DutyRules), typeof(MusterRules) }, constructor.GetParameters().Select(parameter => parameter.ParameterType));
    }
}

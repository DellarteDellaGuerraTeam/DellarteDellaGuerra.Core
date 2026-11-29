using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Offices;
using Xunit;

namespace Bannerlord.Affinities.Tests.OfficesTests;

public class OfficeCatalogueTests
{
    private readonly OfficeCatalogue _catalogue = new();

    [Fact]
    public void MaximumOfficesPerHouse_IsTwo_Always()
    {
        Assert.Equal(2, _catalogue.MaximumOfficesPerHouse);
    }

    [Fact]
    public void SupplantingMargin_IsTwenty_Always()
    {
        Assert.Equal(20, _catalogue.SupplantingMargin);
    }

    [Theory]
    [InlineData(OfficeKind.Bailiff, Dignity.Gentleman, 1600, 15, 2f)]
    [InlineData(OfficeKind.Steward, Dignity.Esquire, 4000, 30, 8f)]
    [InlineData(OfficeKind.Constable, Dignity.Esquire, 5000, 40, 10f)]
    [InlineData(OfficeKind.JusticeOfThePeace, Dignity.Esquire, 2500, 30, 8f)]
    [InlineData(OfficeKind.Sheriff, Dignity.Knight, 6000, 50, 20f)]
    [InlineData(OfficeKind.WardenOfTheMarches, Dignity.Knight, 12000, 70, 30f)]
    public void TermsOf_GivesRankFeeFavourAndPower_ForEachKind(
        OfficeKind kind, Dignity rank, int fee, int favour, float power)
    {
        OfficeTerms terms = _catalogue.TermsOf(kind);

        Assert.Equal(rank, terms.MinimumRank);
        Assert.Equal(fee, terms.AnnualFee);
        Assert.Equal(favour, terms.FavourNeeded);
        Assert.Equal(power, terms.Power);
    }

    [Fact]
    public void TermsOf_GivesAYearsTerm_ForSheriff()
    {
        OfficeTerms terms = _catalogue.TermsOf(OfficeKind.Sheriff);

        Assert.Equal(84, terms.TermDays);
    }

    [Theory]
    [InlineData(OfficeKind.Bailiff)]
    [InlineData(OfficeKind.Steward)]
    [InlineData(OfficeKind.Constable)]
    [InlineData(OfficeKind.JusticeOfThePeace)]
    [InlineData(OfficeKind.WardenOfTheMarches)]
    public void TermsOf_GivesNoTerm_ForOfficesHeldAtPleasure(OfficeKind kind)
    {
        OfficeTerms terms = _catalogue.TermsOf(kind);

        Assert.Null(terms.TermDays);
    }
}

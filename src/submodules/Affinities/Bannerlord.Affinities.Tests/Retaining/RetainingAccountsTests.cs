using Bannerlord.Affinities.Domain.Accounts;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.RetainingTests;

public class RetainingAccountsTests
{
    [Fact]
    public void Draw_ReturnsNoLines_WhenNobodyIsRetained()
    {
        var rig = new Rig();

        var lines = rig.RetainingAccounts.Draw();

        Assert.Empty(lines);
    }

    [Fact]
    public void Draw_PaysTheRetainerAndChargesTheLord_ForEachIndenture()
    {
        var rig = new Rig();
        new HouseBuilder(rig).Retain("retainer", "lord", 3500);

        var lines = rig.RetainingAccounts.Draw();

        Assert.Equal(2, lines.Count);
        Assert.Contains(lines, line => line.PartyId == "retainer" && line.Kind == AccountKind.RetainingFees && line.Amount == 42);
        Assert.Contains(lines, line => line.PartyId == "lord" && line.Kind == AccountKind.RetainingFeesPaid && line.Amount == -42);
    }

    [Theory]
    [InlineData(1000, 12)]
    [InlineData(2000, 24)]
    [InlineData(3500, 42)]
    [InlineData(5000, 60)]
    [InlineData(84, 1)]
    [InlineData(4200, 50)]
    [InlineData(0, 0)]
    public void Draw_UsesTheAnnualFeeDividedByEightyFourRounded_AsTheDailyRate(int annualFee, int dailyFee)
    {
        var rig = new Rig();
        new HouseBuilder(rig).Retain("retainer", "lord", annualFee);

        var lines = rig.RetainingAccounts.Draw();

        Assert.Equal(dailyFee, lines.Single(line => line.Kind == AccountKind.RetainingFees).Amount);
    }

    [Fact]
    public void Draw_SumsToZeroForEachIndenture_AndOverall()
    {
        var rig = new Rig();
        var houses = new HouseBuilder(rig);
        houses.Retain("one", "lord", 1000);
        houses.Retain("two", "lord", 3500);
        houses.Retain("lord", "king", 5000);

        var lines = rig.RetainingAccounts.Draw();

        Assert.Equal(6, lines.Count);
        Assert.Equal(0, lines.Sum(line => line.Amount));
        Assert.All(new[] { 0, 2, 4 }, first => Assert.Equal(0, lines[first].Amount + lines[first + 1].Amount));
    }

    [Fact]
    public void Draw_NetsAMiddleLordsFeesAgainstEachOther_WhenHeRetainsAndIsRetained()
    {
        var rig = new Rig();
        var houses = new HouseBuilder(rig);
        houses.Retain("one", "lord", 5000);
        houses.Retain("lord", "king", 5000);

        var lines = rig.RetainingAccounts.Draw();

        Assert.Equal(0, lines.Where(line => line.PartyId == "lord").Sum(line => line.Amount));
    }

    [Fact]
    public void Draw_ChargesTheFeeOfTheDegreeTheIndentureWasSealedAt()
    {
        var rig = new Rig();
        var houses = new HouseBuilder(rig);
        houses.House("retainer", Dignity.Knight);
        houses.House("lord", Dignity.Earl);
        rig.SealIndenture.Execute("retainer", "lord", 0f);

        var lines = rig.RetainingAccounts.Draw();

        Assert.Equal(42, lines.Single(line => line.PartyId == "retainer").Amount);
    }

    [Fact]
    public void Draw_IsAnAccountSource_ForTheDaysAccounts()
    {
        var rig = new Rig();

        IAccountSource source = rig.RetainingAccounts;

        Assert.Empty(source.Draw());
    }
}

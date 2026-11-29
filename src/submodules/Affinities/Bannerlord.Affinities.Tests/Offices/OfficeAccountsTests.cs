using Bannerlord.Affinities.Domain.Accounts;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Tests.Fakes;
using Bannerlord.Affinities.Tests.JurisdictionTests;
using Xunit;

namespace Bannerlord.Affinities.Tests.OfficesTests;

public class OfficeAccountsTests
{
    private readonly Rig _rig = new();

    [Fact]
    public void Draw_ReturnsNothing_WhenThereAreNoOffices()
    {
        IReadOnlyList<AccountLine> lines = _rig.OfficeAccounts.Draw();

        Assert.Empty(lines);
    }

    [Fact]
    public void Draw_SkipsVacantOffices_Always()
    {
        _rig.Offices.Save(new Office("o", OfficeKind.Sheriff, "essex", "essex"));

        IReadOnlyList<AccountLine> lines = _rig.OfficeAccounts.Draw();

        Assert.Empty(lines);
    }

    [Fact]
    public void Draw_SkipsAnOfficeWithNoPatron_Always()
    {
        _rig.Offices.Save(new Office("o", OfficeKind.Sheriff, "essex", "essex", "clan_a"));

        IReadOnlyList<AccountLine> lines = _rig.OfficeAccounts.Draw();

        Assert.Empty(lines);
    }

    [Theory]
    [InlineData(OfficeKind.Bailiff, 19)]
    [InlineData(OfficeKind.Steward, 48)]
    [InlineData(OfficeKind.Constable, 60)]
    [InlineData(OfficeKind.JusticeOfThePeace, 30)]
    [InlineData(OfficeKind.Sheriff, 71)]
    [InlineData(OfficeKind.WardenOfTheMarches, 143)]
    public void Draw_PaysTheHolderTheFeeAndChargesThePatron_ForEachKind(OfficeKind kind, int dailyFee)
    {
        _rig.Offices.Save(new Office("o", kind, "s", "essex", "clan_a", "york"));

        IReadOnlyList<AccountLine> lines = _rig.OfficeAccounts.Draw();

        Assert.Equal(2, lines.Count);
        Assert.Equal(dailyFee, ShireFixtures.Amount(lines, "clan_a", AccountKind.OfficeFees));
        Assert.Equal(-dailyFee, ShireFixtures.Amount(lines, "york", AccountKind.OfficeFeesPaid));
    }

    [Fact]
    public void Draw_DrawsTwoLinesForEachHeldOffice_WhenSeveralAreHeld()
    {
        _rig.Offices.Save(new Office("a", OfficeKind.Sheriff, "essex", "essex", "clan_a", "york"));
        _rig.Offices.Save(new Office("b", OfficeKind.Bailiff, "v1", "essex", "clan_b", "clan_lord"));
        _rig.Offices.Save(new Office("c", OfficeKind.Steward, "t1", "essex"));

        IReadOnlyList<AccountLine> lines = _rig.OfficeAccounts.Draw();

        Assert.Equal(4, lines.Count);
        Assert.Equal(-19, ShireFixtures.Amount(lines, "clan_lord", AccountKind.OfficeFeesPaid));
    }

    [Fact]
    public void Draw_ChargesASee_WhenTheSeeIsThePatron()
    {
        _rig.Offices.Save(new Office("o", OfficeKind.JusticeOfThePeace, "ely", "ely", "clan_a", "see_ely"));

        IReadOnlyList<AccountLine> lines = _rig.OfficeAccounts.Draw();

        Assert.Equal(-30, ShireFixtures.Amount(lines, "see_ely", AccountKind.OfficeFeesPaid));
    }
}

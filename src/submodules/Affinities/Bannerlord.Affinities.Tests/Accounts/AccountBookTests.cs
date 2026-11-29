using Bannerlord.Affinities.Domain.Accounts;
using Xunit;

namespace Bannerlord.Affinities.Tests.AccountsTests;

public class AccountBookTests
{
    private readonly AccountBook _book = new();

    [Fact]
    public void LinesOf_ReturnsNothing_WhenTheBookIsEmpty()
    {
        IReadOnlyList<AccountLine> lines = _book.LinesOf("clan_a");

        Assert.Empty(lines);
    }

    [Fact]
    public void NetOf_IsZero_ForAPartyWithNoLines()
    {
        int net = _book.NetOf("clan_a");

        Assert.Equal(0, net);
    }

    [Fact]
    public void Parties_IsEmpty_WhenTheBookIsEmpty()
    {
        Assert.Empty(_book.Parties());
    }

    [Fact]
    public void Replace_SumsTheLinesOfAKind_ForAParty()
    {
        _book.Replace(new[]
        {
            new AccountLine("clan_a", AccountKind.ManorRents, 30),
            new AccountLine("clan_a", AccountKind.ManorRents, 12)
        });

        AccountLine line = Assert.Single(_book.LinesOf("clan_a"));
        Assert.Equal(AccountKind.ManorRents, line.Kind);
        Assert.Equal(42, line.Amount);
        Assert.Equal("clan_a", line.PartyId);
    }

    [Fact]
    public void Replace_KeepsTheKindsApart_ForAParty()
    {
        _book.Replace(new[]
        {
            new AccountLine("clan_a", AccountKind.ManorRents, 30),
            new AccountLine("clan_a", AccountKind.ManorRentsPaid, -10)
        });

        IReadOnlyList<AccountLine> lines = _book.LinesOf("clan_a");

        Assert.Equal(2, lines.Count);
        Assert.Contains(lines, line => line.Kind == AccountKind.ManorRents && line.Amount == 30);
        Assert.Contains(lines, line => line.Kind == AccountKind.ManorRentsPaid && line.Amount == -10);
    }

    [Fact]
    public void Replace_KeepsThePartiesApart_WhenTheyShareAKind()
    {
        _book.Replace(new[]
        {
            new AccountLine("clan_a", AccountKind.OfficeFees, 30),
            new AccountLine("clan_b", AccountKind.OfficeFees, 20)
        });

        Assert.Equal(30, _book.NetOf("clan_a"));
        Assert.Equal(20, _book.NetOf("clan_b"));
        Assert.Equal(2, _book.Parties().Count);
    }

    [Fact]
    public void Replace_DropsZeroLines_Always()
    {
        _book.Replace(new[]
        {
            new AccountLine("clan_a", AccountKind.ManorRents, 0),
            new AccountLine("clan_a", AccountKind.OfficeFees, 5)
        });

        AccountLine line = Assert.Single(_book.LinesOf("clan_a"));
        Assert.Equal(AccountKind.OfficeFees, line.Kind);
    }

    [Fact]
    public void Replace_LeavesOutAPartyWhoseLinesAreAllZero_Always()
    {
        _book.Replace(new[] { new AccountLine("clan_a", AccountKind.ManorRents, 0) });

        Assert.Empty(_book.Parties());
        Assert.Empty(_book.LinesOf("clan_a"));
    }

    [Fact]
    public void Replace_LeavesNoLine_WhenTwoLinesOfAKindCancel()
    {
        _book.Replace(new[]
        {
            new AccountLine("clan_a", AccountKind.ManorRents, 5),
            new AccountLine("clan_a", AccountKind.ManorRents, -5)
        });

        Assert.Empty(_book.LinesOf("clan_a"));
        Assert.Equal(0, _book.NetOf("clan_a"));
    }

    [Fact]
    public void Replace_KeepsTheOtherKinds_WhenOneKindCancels()
    {
        _book.Replace(new[]
        {
            new AccountLine("clan_a", AccountKind.ManorRents, 5),
            new AccountLine("clan_a", AccountKind.OfficeFees, 9),
            new AccountLine("clan_a", AccountKind.ManorRents, -5)
        });

        AccountLine line = Assert.Single(_book.LinesOf("clan_a"));
        Assert.Equal(AccountKind.OfficeFees, line.Kind);
        Assert.Equal(9, line.Amount);
    }

    [Fact]
    public void Replace_LeavesOutAPartyWhoseEveryLineCancels_WhenTheLinesMeetAfterSumming()
    {
        _book.Replace(new[]
        {
            new AccountLine("clan_a", AccountKind.ManorRents, 5),
            new AccountLine("clan_a", AccountKind.OfficeFees, 7),
            new AccountLine("clan_a", AccountKind.ManorRents, -5),
            new AccountLine("clan_a", AccountKind.OfficeFees, -7),
            new AccountLine("clan_b", AccountKind.ManorRents, 3)
        });

        Assert.Equal(new[] { "clan_b" }, _book.Parties());
        Assert.Empty(_book.LinesOf("clan_a"));
    }

    [Fact]
    public void Replace_DoesNotCancelAcrossParties_WhenTheyShareAKind()
    {
        _book.Replace(new[]
        {
            new AccountLine("clan_a", AccountKind.ManorRents, 5),
            new AccountLine("clan_b", AccountKind.ManorRents, -5)
        });

        Assert.Equal(5, _book.NetOf("clan_a"));
        Assert.Equal(-5, _book.NetOf("clan_b"));
        Assert.Equal(2, _book.Parties().Count);
    }

    [Fact]
    public void Replace_DoesNotCancelAcrossKinds_WhenAPartyHasBoth()
    {
        _book.Replace(new[]
        {
            new AccountLine("clan_a", AccountKind.ManorRents, 5),
            new AccountLine("clan_a", AccountKind.ManorRentsPaid, -5)
        });

        Assert.Equal(2, _book.LinesOf("clan_a").Count);
        Assert.Equal(0, _book.NetOf("clan_a"));
        Assert.Contains("clan_a", _book.Parties());
    }

    [Fact]
    public void NetOf_SumsIncomeAndOutgoings_ForAParty()
    {
        _book.Replace(new[]
        {
            new AccountLine("clan_a", AccountKind.ManorRents, 100),
            new AccountLine("clan_a", AccountKind.RetainingFeesPaid, -30),
            new AccountLine("clan_a", AccountKind.ShireFarmPaid, -25)
        });

        int net = _book.NetOf("clan_a");

        Assert.Equal(45, net);
    }

    [Fact]
    public void NetOf_IsNegative_WhenAPartyPaysMoreThanItTakes()
    {
        _book.Replace(new[] { new AccountLine("clan_a", AccountKind.OfficeFeesPaid, -30) });

        Assert.Equal(-30, _book.NetOf("clan_a"));
    }

    [Fact]
    public void Replace_ForgetsTheOldBook_WhenCalledAgain()
    {
        _book.Replace(new[] { new AccountLine("clan_a", AccountKind.ManorRents, 100) });

        _book.Replace(new[] { new AccountLine("clan_b", AccountKind.ManorRents, 7) });

        Assert.Equal(0, _book.NetOf("clan_a"));
        Assert.Equal(7, _book.NetOf("clan_b"));
        Assert.Equal(new[] { "clan_b" }, _book.Parties());
    }

    [Fact]
    public void Replace_EmptiesTheBook_WhenGivenNoLines()
    {
        _book.Replace(new[] { new AccountLine("clan_a", AccountKind.ManorRents, 100) });

        _book.Replace(new List<AccountLine>());

        Assert.Empty(_book.Parties());
    }
}

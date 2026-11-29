using Bannerlord.Affinities.Domain.Accounts;
using Xunit;

namespace Bannerlord.Affinities.Tests.AccountsTests;

public class DailyRateTests
{
    private readonly DailyRate _dailyRate = new();

    [Theory]
    [InlineData(0, 0)]
    [InlineData(84, 1)]
    [InlineData(8400, 100)]
    [InlineData(1600, 19)]
    [InlineData(4000, 48)]
    [InlineData(12000, 143)]
    public void Of_DividesTheYearsSumByEightyFourDays_AndRoundsToTheNearestCoin(int annual, int daily)
    {
        int rate = _dailyRate.Of(annual);

        Assert.Equal(daily, rate);
    }

    [Theory]
    [InlineData(41, 0)]
    [InlineData(43, 1)]
    public void Of_RoundsToTheNearestCoin_AroundAHalf(int annual, int daily)
    {
        int rate = _dailyRate.Of(annual);

        Assert.Equal(daily, rate);
    }

    [Theory]
    [InlineData(42, 1)]
    [InlineData(126, 2)]
    [InlineData(210, 3)]
    [InlineData(-42, -1)]
    [InlineData(-126, -2)]
    [InlineData(-210, -3)]
    public void Of_RoundsAnExactHalfAwayFromZero_WhenTheDayHasHalfACoin(int annual, int daily)
    {
        int rate = _dailyRate.Of(annual);

        Assert.Equal(daily, rate);
    }

    [Fact]
    public void Of_IsNegative_ForAYearlySumOwed()
    {
        int rate = _dailyRate.Of(-1600);

        Assert.Equal(-19, rate);
    }
}

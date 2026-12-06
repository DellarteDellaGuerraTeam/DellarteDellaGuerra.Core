using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Accounts;
using Bannerlord.Affinities.Domain.Retaining;
using Xunit;

namespace Bannerlord.Affinities.Tests.AffairsTests;

public class RetainersPaidWordsTests
{
    private readonly RetainersPaidWords _retainersPaidWords = new(new DailyRate());

    private static readonly Indenture Basset = new("basset", "player", 2000, 6f);
    private static readonly Indenture Dynham = new("dynham", "player", 2000, 6f);

    [Fact]
    public void ForTheWeek_TellsTheWeeksFeesAndThatAllKeepHisLivery_WhenNothingChanged()
    {
        int week = new DailyRate().Of(2000) * 7 * 2;

        Assert.Equal(
            "Your retainers are paid: " + week + " denars for the week. All 2 keep your livery.",
            _retainersPaidWords.ForTheWeek(new[] { Basset, Dynham }, feesUnpaid: false, anyLeft: false));
    }

    [Fact]
    public void ForTheWeek_SpeaksOfOneRetainer_WhenHeHasOnlyOne()
    {
        int week = new DailyRate().Of(2000) * 7;

        Assert.Equal(
            "Your retainer is paid: " + week + " denars for the week. They keep your livery.",
            _retainersPaidWords.ForTheWeek(new[] { Basset }, feesUnpaid: false, anyLeft: false));
    }

    [Fact]
    public void ForTheWeek_SaysNothing_WhenHeHasNoRetainers()
    {
        Assert.Null(_retainersPaidWords.ForTheWeek(new Indenture[0], feesUnpaid: false, anyLeft: false));
    }

    [Fact]
    public void ForTheWeek_SaysNothing_WhenHisFeesWentUnpaid()
    {
        Assert.Null(_retainersPaidWords.ForTheWeek(new[] { Basset }, feesUnpaid: true, anyLeft: false));
    }

    [Fact]
    public void ForTheWeek_SaysNothing_WhenARetainerLeftHim()
    {
        Assert.Null(_retainersPaidWords.ForTheWeek(new[] { Basset }, feesUnpaid: false, anyLeft: true));
    }
}

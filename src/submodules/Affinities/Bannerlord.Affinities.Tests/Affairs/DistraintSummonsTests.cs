using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Standing;
using Xunit;

namespace Bannerlord.Affinities.Tests.AffairsTests;

public class DistraintSummonsTests
{
    private readonly DistraintSummons _distraintSummons = new(new StandingRules());

    [Fact]
    public void MayCall_IsTrue_WhenTheOfficersHaveNeverCalled()
    {
        Assert.True(_distraintSummons.MayCall(3.4f));
    }

    [Fact]
    public void MayCall_IsFalse_UntilSevenDaysHaveRunFromTheDayTheyCalled()
    {
        _distraintSummons.Called(10.3f);

        Assert.False(_distraintSummons.MayCall(10.3f));
        Assert.False(_distraintSummons.MayCall(16.9f));
    }

    [Fact]
    public void MayCall_IsTrue_AtTheDailyRoundSevenDaysAfterTheDayTheyCalled()
    {
        _distraintSummons.Called(10.3f);

        Assert.True(_distraintSummons.MayCall(16.995f));
        Assert.True(_distraintSummons.MayCall(17f));
    }

    [Fact]
    public void WhenTheyReturn_SaysInSevenDays_RightAfterTheOfficersCalled()
    {
        _distraintSummons.Called(10.3f);

        Assert.Equal(
            "The king's officers come again in 7 days. A fine keeps them away for a year.",
            _distraintSummons.WhenTheyReturn(10.3f));
    }

    [Fact]
    public void WhenTheyReturn_SaysTomorrow_OnTheLastDayBeforeTheyCome()
    {
        _distraintSummons.Called(10.3f);

        Assert.Equal(
            "The king's officers come again tomorrow. A fine keeps them away for a year.",
            _distraintSummons.WhenTheyReturn(16.5f));
    }

    [Fact]
    public void Read_BringsBackTheDayTheyCalled_WhenTheCampaignIsLoaded()
    {
        _distraintSummons.Called(10.3f);
        var loaded = new DistraintSummons(new StandingRules());

        loaded.Read(_distraintSummons.Write());

        Assert.False(loaded.MayCall(12f));
        Assert.True(loaded.MayCall(17f));
    }

    [Fact]
    public void Read_ForgetsTheOfficers_WhenANewCampaignStarts()
    {
        _distraintSummons.Called(10.3f);

        _distraintSummons.Read(new List<string>());

        Assert.True(_distraintSummons.MayCall(2f));
    }
}

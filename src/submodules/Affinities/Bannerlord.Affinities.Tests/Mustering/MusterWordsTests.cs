using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Mustering;
using Bannerlord.Affinities.Tests.AffairsTests;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.MusteringTests;

public class MusterWordsTests
{
    private readonly MusterWords _musterWords = new(new AffairsParts(new Rig()).Names, new FakeCalendar(), new AddressWords());

    [Fact]
    public void Summoned_TellsThePlayerToJoinHisLordWithinFiveDays()
    {
        Assert.Equal(
            "warwick calls out their affinity. Join warwick's company within 5 days.",
            _musterWords.Summoned("warwick", new MusterRules()));
    }

    [Fact]
    public void AnsweredAndShirked_GiveTheFavourAfter()
    {
        Assert.Equal("You answer warwick's call to arms. Your favour with them is now 36.", _musterWords.Answered("warwick", 36));
        Assert.Equal(
            "You did not answer warwick's call to arms in time. Your favour with them is now 22, and they will not forget it.",
            _musterWords.Shirked("warwick", 22));
    }

    [Fact]
    public void MusterOver_NamesTheIdleHouses_OrSaysTheMenGoHome()
    {
        Assert.Equal("Your muster is over, and your men go home.", _musterWords.MusterOver(new string[0], 50));
        Assert.Equal(
            "Your muster is over. beaumont and grey saw no fighting at your side and think the less of you for it. Your name for good lordship is now 48.",
            _musterWords.MusterOver(new[] { "beaumont", "grey" }, 48));
    }

    [Fact]
    public void Called_NamesOneRetainerWithoutACount()
    {
        Assert.Equal(
            "Riders go out to your retainer beaumont. They will ride with you until day 24.",
            _musterWords.Called(new[] { "beaumont" }, 24f));
    }

    [Fact]
    public void Refusal_SaysOneDay_WhenOneDayIsLeft()
    {
        Assert.EndsWith("in 1 day.", _musterWords.Refusal(MusterCallResult.TooSoon, 1, 0f));
        Assert.Equal("You retain no house to call out.", _musterWords.Refusal(MusterCallResult.NoRetainers, 0, 0f));
    }

    [Theory]
    [InlineData(RideVerdict.Rides, "rides to their lord")]
    [InlineData(RideVerdict.TooFar, "too far from their lord")]
    [InlineData(RideVerdict.InArmy, "in an army")]
    [InlineData(RideVerdict.AtWarWithLord, "at war with their lord")]
    [InlineData(RideVerdict.LordShutIn, "their lord is shut in a besieged place")]
    [InlineData(RideVerdict.NoRoute, "no way to their lord")]
    [InlineData(RideVerdict.PlayersOwnParty, "of the player's own house: never ordered")]
    public void Verdict_SaysWhyAPartyRidesOrNot(RideVerdict verdict, string words)
    {
        Assert.Equal(words, _musterWords.Verdict(verdict));
    }

    [Fact]
    public void Address_HailsALadyAsMyLady_AndALordAsMyLord()
    {
        Assert.Equal("Then I go home, my lady.", _musterWords.RetainerGoesHome(true));
        Assert.Equal("I will ride with you, my lord.", _musterWords.RetainerRides(MusterCallResult.Called, false));
        Assert.Equal("You sent for me, {AFFINITIES_LORDLY}.", _musterWords.AskLordLine);
    }

    [Fact]
    public void Lines_AreThoseThePlayerSpeaks()
    {
        Assert.Equal("Ride with me. I have need of you.", _musterWords.CallOneLine);
        Assert.Equal("You have my leave to go home.", _musterWords.SendHomeLine);
        Assert.Equal("Send riders to call out your affinity", _musterWords.MenuOption);
    }
}

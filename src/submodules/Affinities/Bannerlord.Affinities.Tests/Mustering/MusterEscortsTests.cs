using Bannerlord.Affinities.Domain.Mustering;
using Xunit;

namespace Bannerlord.Affinities.Tests.MusteringTests;

public class MusterEscortsTests
{
    private readonly MusterEscorts _musterEscorts = new();

    [Fact]
    public void Decide_SetsAFreePartyOut_AndHoldsItToItsLord()
    {
        Assert.Equal(EscortMove.SetOut, _musterEscorts.Decide("beaumont_1", RideVerdict.Rides).Move);
        Assert.True(_musterEscorts.Holds("beaumont_1"));
    }

    [Fact]
    public void Decide_KeepsAPartyThatRidesWithItsLord_OnEveryHourAfter()
    {
        _musterEscorts.Decide("beaumont_1", RideVerdict.Rides);

        Assert.Equal(EscortMove.Keep, _musterEscorts.Decide("beaumont_1", RideVerdict.Rides).Move);
        Assert.Equal(EscortMove.Keep, _musterEscorts.Decide("beaumont_1", RideVerdict.Rides).Move);
    }

    [Fact]
    public void Decide_BreaksOff_WhenAReasonNowKeepsARidingPartyAway_AndSaysWhy()
    {
        _musterEscorts.Decide("beaumont_1", RideVerdict.Rides);

        Assert.Equal(new EscortOrder(EscortMove.BreakOff, RideVerdict.ShortOfFood), _musterEscorts.Decide("beaumont_1", RideVerdict.ShortOfFood));
        Assert.False(_musterEscorts.Holds("beaumont_1"));
        Assert.Equal(RideVerdict.ShortOfFood, _musterEscorts.BrokenOffFor("beaumont_1"));
    }

    [Fact]
    public void Decide_BringsAPartyBack_WhenTheReasonItBrokeOffForIsGone()
    {
        _musterEscorts.Decide("beaumont_1", RideVerdict.Rides);
        _musterEscorts.Decide("beaumont_1", RideVerdict.InArmy);

        Assert.Equal(EscortMove.None, _musterEscorts.Decide("beaumont_1", RideVerdict.Besieging).Move);
        Assert.Equal(RideVerdict.Besieging, _musterEscorts.BrokenOffFor("beaumont_1"));
        Assert.Equal(EscortMove.ComeBack, _musterEscorts.Decide("beaumont_1", RideVerdict.Rides).Move);
        Assert.True(_musterEscorts.Holds("beaumont_1"));
        Assert.Null(_musterEscorts.BrokenOffFor("beaumont_1"));
    }

    [Fact]
    public void Decide_LeavesAPartyNeverFreeToRide_ToTheGame()
    {
        Assert.Equal(EscortMove.None, _musterEscorts.Decide("beaumont_1", RideVerdict.TooFar).Move);
        Assert.False(_musterEscorts.Holds("beaumont_1"));
        Assert.Equal(EscortMove.SetOut, _musterEscorts.Decide("beaumont_1", RideVerdict.Rides).Move);
    }

    [Fact]
    public void Decide_LeavesAPartyInABattleAsItIs_UntilTheBattleIsOver()
    {
        _musterEscorts.Decide("beaumont_1", RideVerdict.Rides);

        Assert.Equal(EscortMove.None, _musterEscorts.Decide("beaumont_1", RideVerdict.InBattle).Move);
        Assert.True(_musterEscorts.Holds("beaumont_1"));
        Assert.Equal(EscortMove.Keep, _musterEscorts.Decide("beaumont_1", RideVerdict.Rides).Move);
    }

    [Fact]
    public void Decide_LetsAPartyGo_WhenItsHouseIsNoLongerCalled()
    {
        _musterEscorts.Decide("beaumont_1", RideVerdict.Rides);

        Assert.Equal(EscortMove.Release, _musterEscorts.Decide("beaumont_1", RideVerdict.NotCalled).Move);
        Assert.False(_musterEscorts.Holds("beaumont_1"));
        Assert.Equal(EscortMove.None, _musterEscorts.Decide("beaumont_1", RideVerdict.NoMuster).Move);
    }

    [Fact]
    public void ReleaseAllBut_LetsGoEveryHeldPartyNoLongerCalled_WhenTheMusterEnds()
    {
        _musterEscorts.Decide("beaumont_1", RideVerdict.Rides);
        _musterEscorts.Decide("clinton_1", RideVerdict.Rides);
        _musterEscorts.Decide("grey_1", RideVerdict.Rides);
        _musterEscorts.Decide("grey_1", RideVerdict.ShortOfMen);

        Assert.Equal(new[] { "beaumont_1" }, _musterEscorts.ReleaseAllBut(new[] { "clinton_1" }));
        Assert.False(_musterEscorts.Holds("beaumont_1"));
        Assert.True(_musterEscorts.Holds("clinton_1"));
        Assert.Null(_musterEscorts.BrokenOffFor("grey_1"));
    }

    [Fact]
    public void Forget_LetsGoOfEveryParty_ForAnotherCampaign()
    {
        _musterEscorts.Decide("beaumont_1", RideVerdict.Rides);
        _musterEscorts.Forget();

        Assert.False(_musterEscorts.Holds("beaumont_1"));
        Assert.Equal(EscortMove.SetOut, _musterEscorts.Decide("beaumont_1", RideVerdict.Rides).Move);
    }
}

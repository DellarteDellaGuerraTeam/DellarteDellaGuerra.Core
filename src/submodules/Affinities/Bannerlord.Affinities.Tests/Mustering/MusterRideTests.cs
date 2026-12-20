using Bannerlord.Affinities.Domain.Mustering;
using Xunit;

namespace Bannerlord.Affinities.Tests.MusteringTests;

public class MusterRideTests
{
    private static readonly RideFacts Free = new(
        HasMuster: true, IsPlayersParty: false, IsCalled: true, AtWarWithLord: false, InArmy: false, Besieging: false,
        DefendingSeat: false, Held: false, LordHasParty: true, LordShutIn: false, RouteDistance: 40f,
        DaysOfFood: 10f, SizeRatio: 0.8f, MinimumSizeRatio: 0.5f);

    private readonly MusterRide _musterRide = new(new MusterRules());

    [Fact]
    public void Judge_SendsACalledPartyToItsLord_WhenNothingHoldsItBack()
    {
        Assert.Equal(RideVerdict.Rides, _musterRide.Judge(Free));
    }

    [Fact]
    public void Judge_LetsAPartyBe_InAnArmyBesiegingDefendingItsSeatOrHeld()
    {
        Assert.Equal(RideVerdict.InArmy, _musterRide.Judge(Free with { InArmy = true }));
        Assert.Equal(RideVerdict.Besieging, _musterRide.Judge(Free with { Besieging = true }));
        Assert.Equal(RideVerdict.DefendingSeat, _musterRide.Judge(Free with { DefendingSeat = true }));
        Assert.Equal(RideVerdict.Held, _musterRide.Judge(Free with { Held = true }));
    }

    [Fact]
    public void Judge_LetsAPartyBe_WhenItsLordLeadsNoPartyOrIsShutInABesiegedPlace()
    {
        Assert.Equal(RideVerdict.LordNotInField, _musterRide.Judge(Free with { LordHasParty = false }));
        Assert.Equal(RideVerdict.LordShutIn, _musterRide.Judge(Free with { LordShutIn = true }));
    }

    [Fact]
    public void Judge_JudgesTheReachOnTheWayThere_AndSendsNobodyWhereThereIsNoWay()
    {
        Assert.Equal(RideVerdict.Rides, _musterRide.Judge(Free with { RouteDistance = 150f }));
        Assert.Equal(RideVerdict.TooFar, _musterRide.Judge(Free with { RouteDistance = 151f }));
        Assert.Equal(RideVerdict.NoRoute, _musterRide.Judge(Free with { RouteDistance = null }));
    }

    [Fact]
    public void Judge_SendsNobodyToALordHisRealmIsAtWarWith()
    {
        Assert.Equal(RideVerdict.AtWarWithLord, _musterRide.Judge(Free with { AtWarWithLord = true }));
    }

    [Fact]
    public void Judge_NeverOrdersThePlayersOwnParty_NorAHouseNotCalled()
    {
        Assert.Equal(RideVerdict.PlayersOwnParty, _musterRide.Judge(Free with { IsPlayersParty = true }));
        Assert.Equal(RideVerdict.NotCalled, _musterRide.Judge(Free with { IsCalled = false }));
        Assert.Equal(RideVerdict.NoMuster, _musterRide.Judge(Free with { HasMuster = false }));
    }

    [Fact]
    public void Judge_SendsAPartyShortOfFoodOrOfMen_ToSeeToItsNeedsFirst()
    {
        Assert.Equal(RideVerdict.ShortOfFood, _musterRide.Judge(Free with { DaysOfFood = 2f }));
        Assert.Equal(RideVerdict.ShortOfMen, _musterRide.Judge(Free with { SizeRatio = 0.4f }));
        Assert.Equal(RideVerdict.Rides, _musterRide.Judge(Free with { DaysOfFood = 3f }));
    }

    [Fact]
    public void Judge_BringsAPartyThatBrokeOffForFoodBack_OnlyWithEightDaysOfFood()
    {
        Assert.Equal(RideVerdict.ShortOfFood, _musterRide.Judge(Free with { DaysOfFood = 5f }, RideVerdict.ShortOfFood));
        Assert.Equal(RideVerdict.Rides, _musterRide.Judge(Free with { DaysOfFood = 8f }, RideVerdict.ShortOfFood));
        Assert.Equal(RideVerdict.Rides, _musterRide.Judge(Free with { DaysOfFood = 5f }, RideVerdict.InArmy));
    }

    [Fact]
    public void Judge_LeavesAPartyInABattleToFightIt()
    {
        Assert.Equal(RideVerdict.InBattle, _musterRide.Judge(Free with { InBattle = true, InArmy = true }));
    }
}

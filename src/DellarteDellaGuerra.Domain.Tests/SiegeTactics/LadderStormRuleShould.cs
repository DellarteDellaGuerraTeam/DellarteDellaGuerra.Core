using DellarteDellaGuerra.Domain.SiegeTactics;

namespace DellarteDellaGuerra.Domain.Tests.SiegeTactics;

public class LadderStormRuleShould
{
    private readonly LadderStormRule _ladderStormRule = new();

    [Fact]
    public void StormOnceALadderIsUpAgainstAnIntactWall()
    {
        Assert.True(_ladderStormRule.ShouldStorm(laneHasGate: false, laneIsBreached: false, outerGateIsOpen: false, laddersUp: 1, secondsUndefended: 0f, shareStillOutside: 0f));
    }

    [Fact]
    public void WaitWhileNoLadderIsUp()
    {
        Assert.False(_ladderStormRule.ShouldStorm(laneHasGate: false, laneIsBreached: false, outerGateIsOpen: false, laddersUp: 0, secondsUndefended: 0f, shareStillOutside: 0f));
    }

    [Fact]
    public void LeaveTheGateLaneToItsGate()
    {
        Assert.False(_ladderStormRule.ShouldStorm(laneHasGate: true, laneIsBreached: false, outerGateIsOpen: false, laddersUp: 2, secondsUndefended: 0f, shareStillOutside: 0f));
    }

    [Fact]
    public void LeaveABreachedLaneToItsBreach()
    {
        Assert.False(_ladderStormRule.ShouldStorm(laneHasGate: false, laneIsBreached: true, outerGateIsOpen: false, laddersUp: 2, secondsUndefended: 0f, shareStillOutside: 0f));
    }

    [Fact]
    public void KeepStormingThroughABriefDipInDefenders()
    {
        Assert.True(_ladderStormRule.ShouldStorm(laneHasGate: false, laneIsBreached: false, outerGateIsOpen: false, laddersUp: 2, secondsUndefended: 4f, shareStillOutside: 0f));
    }

    [Fact]
    public void HandTheLaneBackToVanillaOnceItsDefendersAreGone()
    {
        Assert.False(_ladderStormRule.ShouldStorm(laneHasGate: false, laneIsBreached: false, outerGateIsOpen: false, laddersUp: 2, secondsUndefended: 12f, shareStillOutside: 0f));
    }

    [Fact]
    public void LeaveTheLaneToTheOpenOuterGate()
    {
        Assert.False(_ladderStormRule.ShouldStorm(laneHasGate: false, laneIsBreached: false, outerGateIsOpen: true, laddersUp: 2, secondsUndefended: 0f, shareStillOutside: 0f));
    }

    [Fact]
    public void BarAClimberFromTheOtherLaddersOnly()
    {
        Assert.Equal(new[] { 312, 212 }, _ladderStormRule.LadderFacesToBar(ownLadderFace: 313, ladderFaces: new[] { 313, 312, 212 }, currentFace: 0));
    }

    [Fact]
    public void NotBarAClimberFromTheLadderHeStandsOn()
    {
        Assert.Equal(new[] { 212 }, _ladderStormRule.LadderFacesToBar(ownLadderFace: 313, ladderFaces: new[] { 313, 312, 212 }, currentFace: 312));
    }

    [Fact]
    public void CountTheWallWalkAsInside()
    {
        Assert.True(_ladderStormRule.IsInside(351));
    }

    [Fact]
    public void CountTheGroundBelowTheWallAsOutside()
    {
        Assert.False(_ladderStormRule.IsInside(328));
    }

    [Fact]
    public void CountALadderAsOutside()
    {
        Assert.False(_ladderStormRule.IsInside(52));
    }

    [Fact]
    public void HoldAManToTheLadderWithTheFewestMen()
    {
        Assert.Equal(1, _ladderStormRule.LadderFor(menPerLadder: new[] { 40, 12 }, metresToLadder: new[] { 3f, 20f }));
    }

    [Fact]
    public void HoldAManToTheNearerLadderOnATie()
    {
        Assert.Equal(0, _ladderStormRule.LadderFor(menPerLadder: new[] { 12, 12 }, metresToLadder: new[] { 3f, 20f }));
    }

    [Fact]
    public void FindAClimberStalledAtHisFoot()
    {
        Assert.True(_ladderStormRule.IsStalledAtFoot(secondsMakingForTheWallWalk: 20f, metresAboveFoot: 0f));
    }

    [Fact]
    public void NotFindAClimberUpTheRungsStalled()
    {
        Assert.False(_ladderStormRule.IsStalledAtFoot(secondsMakingForTheWallWalk: 30f, metresAboveFoot: 4f));
    }

    [Fact]
    public void NotFindANewClimberStalled()
    {
        Assert.False(_ladderStormRule.IsStalledAtFoot(secondsMakingForTheWallWalk: 5f, metresAboveFoot: 0f));
    }

    [Fact]
    public void SendAClimberFarFromHisLadderToItsFootFirst()
    {
        Assert.False(_ladderStormRule.ShouldMakeForTheWallWalk(metresToFoot: 9f, metresAboveFoot: 0f, isMakingForTheWallWalk: false, secondsMakingForTheFoot: 0f));
    }

    [Fact]
    public void SendAClimberAtHisLadderFootUpTheWall()
    {
        Assert.True(_ladderStormRule.ShouldMakeForTheWallWalk(metresToFoot: 2f, metresAboveFoot: 0f, isMakingForTheWallWalk: false, secondsMakingForTheFoot: 0f));
    }

    [Fact]
    public void SendAClimberOnTheRungsUpTheWall()
    {
        Assert.True(_ladderStormRule.ShouldMakeForTheWallWalk(metresToFoot: 4f, metresAboveFoot: 3f, isMakingForTheWallWalk: false, secondsMakingForTheFoot: 0f));
    }

    [Fact]
    public void KeepAClimberGoingUpOnceHeHasStarted()
    {
        Assert.True(_ladderStormRule.ShouldMakeForTheWallWalk(metresToFoot: 6f, metresAboveFoot: 0f, isMakingForTheWallWalk: true, secondsMakingForTheFoot: 0f));
    }

    [Fact]
    public void SendAClimberWhoCannotReachHisFootUpTheWall()
    {
        Assert.True(_ladderStormRule.ShouldMakeForTheWallWalk(metresToFoot: 8f, metresAboveFoot: -4f, isMakingForTheWallWalk: false, secondsMakingForTheFoot: 15f));
    }

    [Fact]
    public void FeedALadderItsNearestHandfulOfMen()
    {
        var distances = new[] { 9f, 1f, 30f, 2f, 3f, 4f, 5f, 6f };

        var feeders = _ladderStormRule.PickFeeders(distances, new bool[distances.Length]);

        Assert.Equal(new[] { 1, 3, 4, 5, 6, 7 }, feeders);
    }

    [Fact]
    public void KeepTheMenAlreadyOnTheirWayUpTheLadder()
    {
        var distances = new[] { 9f, 1f, 30f, 2f, 3f, 4f, 5f, 6f };
        var isFeeder = new[] { false, false, true, false, false, false, false, false };

        var feeders = _ladderStormRule.PickFeeders(distances, isFeeder);

        Assert.Equal(new[] { 2, 1, 3, 4, 5, 6 }, feeders);
    }

    [Fact]
    public void TakeAGateOpenForAFewSecondsForADefendersSally()
    {
        Assert.False(_ladderStormRule.IsGateOpenForGood(6f));
    }

    [Fact]
    public void TakeAGateOpenForTenSecondsAsTheWayIn()
    {
        Assert.True(_ladderStormRule.IsGateOpenForGood(10f));
    }

    [Fact]
    public void MarchToTheRanksBeforeAnyLadderIsUp()
    {
        Assert.True(_ladderStormRule.ShouldMarchToRanks(laneHasGate: false, laneIsBreached: false, wayInIsOpen: false,
            laneHasWaitingSpot: true, laddersUp: 0, shareStillOutside: 1f));
    }

    [Fact]
    public void StopMarchingOnceALadderIsUp()
    {
        Assert.False(_ladderStormRule.ShouldMarchToRanks(laneHasGate: false, laneIsBreached: false, wayInIsOpen: false,
            laneHasWaitingSpot: true, laddersUp: 1, shareStillOutside: 1f));
    }

    [Fact]
    public void NotMarchMenBackOnceSomeAreOverTheWall()
    {
        Assert.False(_ladderStormRule.ShouldMarchToRanks(laneHasGate: false, laneIsBreached: false, wayInIsOpen: false,
            laneHasWaitingSpot: true, laddersUp: 0, shareStillOutside: 0.8f));
    }

    [Fact]
    public void NotMarchALaneWithNoWaitingSpot()
    {
        Assert.False(_ladderStormRule.ShouldMarchToRanks(laneHasGate: false, laneIsBreached: false, wayInIsOpen: false,
            laneHasWaitingSpot: false, laddersUp: 0, shareStillOutside: 1f));
    }

    [Fact]
    public void LeaveTheGateLaneToItsGateBeforeTheLaddersRise()
    {
        Assert.False(_ladderStormRule.ShouldMarchToRanks(laneHasGate: true, laneIsBreached: false, wayInIsOpen: false,
            laneHasWaitingSpot: true, laddersUp: 0, shareStillOutside: 1f));
    }

    [Fact]
    public void NotTakeTheOuterGateAsTheWayInWhileTheInnerGateIsShut()
    {
        Assert.False(_ladderStormRule.IsWayInOpen(outerGateIsOpen: true, innerGateIsOpen: false));
    }

    [Fact]
    public void TakeBothGatesOpenAsTheWayIn()
    {
        Assert.True(_ladderStormRule.IsWayInOpen(outerGateIsOpen: true, innerGateIsOpen: true));
    }

    [Fact]
    public void NotTakeAnOpenInnerGateAsTheWayInWhileTheOuterGateIsShut()
    {
        Assert.False(_ladderStormRule.IsWayInOpen(outerGateIsOpen: false, innerGateIsOpen: true));
    }

    [Fact]
    public void SendEveryManWhenFewerThanAHandfulAreLeft()
    {
        Assert.Equal(new[] { 1, 0 }, _ladderStormRule.PickFeeders(new[] { 5f, 2f }, new[] { false, false }));
    }
}

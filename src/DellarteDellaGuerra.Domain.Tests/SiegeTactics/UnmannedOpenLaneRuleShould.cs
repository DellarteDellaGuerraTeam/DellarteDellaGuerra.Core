using DellarteDellaGuerra.Domain.SiegeTactics;

namespace DellarteDellaGuerra.Domain.Tests.SiegeTactics;

public class UnmannedOpenLaneRuleShould
{
    private readonly UnmannedOpenLaneRule _unmannedOpenLaneRule = new();

    [Fact]
    public void SendTheLargestLadderFormationThroughAGateCannonsBroughtDown()
    {
        // Framlingham, 2026-12-07: no ram, gates destroyed, 399 and 398 men on the ladders.
        var lanes = new[]
        {
            new AssaultLane(0, isOpen: true, capacity: 16, assignedUnits: 399),
            new AssaultLane(1, isOpen: true, capacity: 60, assignedUnits: 0),
            new AssaultLane(2, isOpen: true, capacity: 16, assignedUnits: 398),
        };

        AssertReassigned(_unmannedOpenLaneRule.FindReassignment(lanes), fromLane: 0, toLane: 1);
    }

    [Fact]
    public void LeaveTheLanesAloneWhileTheGateIsShut()
    {
        var lanes = new[]
        {
            new AssaultLane(0, isOpen: false, capacity: 16, assignedUnits: 399),
            new AssaultLane(1, isOpen: false, capacity: 0, assignedUnits: 0),
        };

        Assert.Null(_unmannedOpenLaneRule.FindReassignment(lanes));
    }

    [Fact]
    public void LeaveTheLanesAloneWhenTheOpenLaneIsAlreadyManned()
    {
        var lanes = new[]
        {
            new AssaultLane(0, isOpen: true, capacity: 16, assignedUnits: 399),
            new AssaultLane(1, isOpen: true, capacity: 60, assignedUnits: 120),
        };

        Assert.Null(_unmannedOpenLaneRule.FindReassignment(lanes));
    }

    [Fact]
    public void TreatALoneGeneralAsAnUnmannedLane()
    {
        var lanes = new[]
        {
            new AssaultLane(0, isOpen: true, capacity: 60, assignedUnits: 1),
            new AssaultLane(1, isOpen: false, capacity: 16, assignedUnits: 300),
        };

        AssertReassigned(_unmannedOpenLaneRule.FindReassignment(lanes), fromLane: 1, toLane: 0);
    }

    [Fact]
    public void NotStripALaneThatIsAsWideAsTheOpening()
    {
        var lanes = new[]
        {
            new AssaultLane(0, isOpen: true, capacity: 60, assignedUnits: 300),
            new AssaultLane(1, isOpen: true, capacity: 60, assignedUnits: 0),
        };

        Assert.Null(_unmannedOpenLaneRule.FindReassignment(lanes));
    }

    [Fact]
    public void NotSendAHandfulOfMen()
    {
        var lanes = new[]
        {
            new AssaultLane(0, isOpen: true, capacity: 16, assignedUnits: 12),
            new AssaultLane(1, isOpen: true, capacity: 60, assignedUnits: 0),
        };

        Assert.Null(_unmannedOpenLaneRule.FindReassignment(lanes));
    }

    private static void AssertReassigned(LaneReassignment? reassignment, int fromLane, int toLane)
    {
        Assert.NotNull(reassignment);
        Assert.Equal(fromLane, reassignment.Value.FromLane);
        Assert.Equal(toLane, reassignment.Value.ToLane);
    }
}

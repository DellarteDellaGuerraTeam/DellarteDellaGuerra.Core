using System.Linq;
using DellarteDellaGuerra.Domain.Common.Logging.Port;
using DellarteDellaGuerra.Domain.SiegeTactics;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.Integration.SiegeTactics.Mission;

/// <summary>
/// TacticBreachWalls pairs a lane with the melee formation whose median position is nearest to it,
/// then pins that pairing: AssignMeleeFormationsToLanes re-applies every lane's
/// GetLastAssignedFormation before distance-matching whatever is left over. Lane capacity is never
/// an input. BalanceAssaultLanes, which would even the formations out afterwards, transfers through
/// the gated Formation.TransferUnits, so it early-returns for good once a single attacker stands
/// inside the walls (IsConvenientForTransfer == InsideCastleUnitCountIncludingUnpositioned == 0).
///
/// Reinforcements arrive class-routed, so in a foot-heavy DADG army they nearly all land in the one
/// formation the initial pairing happened to weld to a ladder lane. Observed at Lancaster:
/// Infantry grew 58 -> 246 men on a two-ladder lane (capacity 16) while the open gate lane
/// (capacity 60) kept a Cavalry formation that withered 59 -> 2.
///
/// This corrects only that runaway case, and deliberately does nothing else. Reassignment is
/// expensive: AssignToLane calls ResetBehaviorWeights, which drops the formation's agents off any
/// siege machine they are crewing. Two things therefore have to hold or the correction destroys
/// more than it fixes:
///
///   - Size is measured with CountOfUnits, never CountOfUnitsWithoutDetachedOnes. The latter
///     excludes units detached onto a machine, so ranking by it couples the ranking to machine
///     usage that reassignment itself breaks: men grab the ram, the count drops, the formation is
///     demoted, the reassignment detaches them, the count recovers, it is promoted again. That
///     oscillated once a second and left the ram being pushed in one-second bursts.
///   - A swap needs a landslide, not an ordering. Formations sit within ~10 men of each other for
///     most of a siege, which is noise; only a formation several times larger than the one holding
///     the better lane is evidence of the runaway. Hence the ratio, the absolute margin, and the
///     cooldown.
///
/// Writing SetLastAssignedFormation means the vanilla preservation loop carries the corrected
/// pairing forward rather than reverting it next tick. Only AI.Side moves; no units are
/// transferred, so the IsConvenientForTransfer lock does not apply.
///
/// The swap only re-pairs lanes that already hold a formation. A lane that opens later, for
/// instance a gate the cannons bring down when no ram was deployed, never got one. Observed at
/// Framlingham: 399 and 398 men stayed on the ladders while the open gate (capacity 60) stood
/// empty. ManUnmannedOpenLane sends the largest formation of a narrower lane through it.
/// </summary>
public class CapacityWeightedBreachWallsTactic : TacticBreachWalls
{
    private const float RepairCooldown = 30f;
    private const float RunawaySizeRatio = 2f;
    private const int RunawaySizeMargin = 20;

    private readonly ILogger _logger;
    private readonly UnmannedOpenLaneRule _unmannedOpenLaneRule;
    private readonly GateCourtRule _gateCourtRule;
    private readonly LadderStormRule _ladderStormRule;
    private readonly GateOpeningRule _gateOpeningRule;
    private readonly StormTargetRule _stormTargetRule;
    private readonly FlankPartyRule _flankPartyRule;
    private readonly StarvedLadderLaneTopUp _starvedLadderLaneTopUp;
    private readonly RamCrewTopUp _ramCrewTopUp;

    private float _nextRepairTime;

    public CapacityWeightedBreachWallsTactic(Team team, ILogger logger, UnmannedOpenLaneRule unmannedOpenLaneRule,
        GateCourtRule gateCourtRule, LadderStormRule ladderStormRule, StarvedLadderLaneRule starvedLadderLaneRule,
        GateOpeningRule gateOpeningRule, StormTargetRule stormTargetRule, FlankPartyRule flankPartyRule,
        RamCrewRule ramCrewRule)
        : base(team)
    {
        _logger = logger;
        _unmannedOpenLaneRule = unmannedOpenLaneRule;
        _gateCourtRule = gateCourtRule;
        _ladderStormRule = ladderStormRule;
        _gateOpeningRule = gateOpeningRule;
        _stormTargetRule = stormTargetRule;
        _flankPartyRule = flankPartyRule;
        _starvedLadderLaneTopUp = new StarvedLadderLaneTopUp(team, starvedLadderLaneRule, logger);
        _ramCrewTopUp = new RamCrewTopUp(team, ramCrewRule, logger);
    }

    public override void TickOccasionally()
    {
        base.TickOccasionally();
        ReleaseTheLadders();
        RepairRunawayLane();
        _ramCrewTopUp.TopUp();
        ManUnmannedOpenLane();
        TopUpStarvedLadderLane();
        LetCourtFormationsBreakTheInnerGate();
        LetLadderFormationsStorm();
    }

    // Vanilla holds every ladder while a ram is still on its way (BatteringRam.HoldLadders), so the
    // ladders and the ram reach the walls together. DADG's approaches are long and the defenders
    // have cannons: the ladder formations waited 120-200 s under fire for the ram, and at Coventry
    // they lost two thirds of their men before a ladder rose (run 76). Without a ram every ladder
    // was up by 26 s (run 74).
    private void ReleaseTheLadders()
    {
        if (Team.TeamAI is TeamAISiegeComponent siegeAi && !siegeAi.AreLaddersReady)
        {
            siegeAi.SetAreLaddersReady(true);
        }
    }

    // Gives every lane formation BehaviorStormLadders and restores its weight factor, which the lane
    // assignments reset to 0. Its own AI weight stays 0 until a ladder of its lane is up.
    private void LetLadderFormationsStorm()
    {
        foreach (var formation in Team.FormationsIncludingEmpty.Where(f => f.CountOfUnits > 0))
        {
            if (!(formation.AI.GetBehavior<BehaviorAssaultWalls>()?.WeightFactor > 0f))
            {
                continue;
            }

            if (formation.AI.GetBehavior<BehaviorStormLadders>() == null)
            {
                formation.AI.AddAiBehavior(new BehaviorStormLadders(formation, _ladderStormRule, _gateOpeningRule,
                    _stormTargetRule, _flankPartyRule, _logger));
            }

            formation.AI.SetBehaviorWeight<BehaviorStormLadders>(1f);
        }
    }

    // Gives every melee formation BehaviorBreakInnerGate and restores its weight factor, which the
    // lane assignments reset to 0. The behaviour's own AI weight stays 0 unless the formation
    // stands in the court between the gates before a shut inner gate.
    private void LetCourtFormationsBreakTheInnerGate()
    {
        foreach (var formation in Team.FormationsIncludingEmpty.Where(f => f.CountOfUnits > 0 && !f.QuerySystem.IsRangedFormation))
        {
            if (formation.AI.GetBehavior<BehaviorBreakInnerGate>() == null)
            {
                formation.AI.AddAiBehavior(new BehaviorBreakInnerGate(formation, _gateCourtRule, _logger));
            }

            formation.AI.SetBehaviorWeight<BehaviorBreakInnerGate>(1f);
        }
    }

    private void TopUpStarvedLadderLane()
    {
        var now = TaleWorlds.MountAndBlade.Mission.Current.CurrentTime;

        if (now >= _nextRepairTime && _starvedLadderLaneTopUp.TopUp())
        {
            _nextRepairTime = now + RepairCooldown;
        }
    }

    private void ManUnmannedOpenLane()
    {
        var now = TaleWorlds.MountAndBlade.Mission.Current.CurrentTime;

        if (now < _nextRepairTime)
        {
            return;
        }

        var lanes = TeamAISiegeComponent.SiegeLanes?
            .Where(lane => !lane.CalculateIsLaneUnusable())
            .ToList();

        if (lanes == null || lanes.Count < 2)
        {
            return;
        }

        var reassignment = _unmannedOpenLaneRule.FindReassignment(lanes.Select(ToAssaultLane).ToList());

        if (reassignment == null)
        {
            return;
        }

        var donorLane = lanes[reassignment.Value.FromLane];
        var openLane = lanes[reassignment.Value.ToLane];
        var formation = donorLane.GetLastAssignedFormation(Team.TeamIndex);

        // The donor lane forgets the formation first: vanilla's preservation loop walks the lanes in
        // order and would otherwise hand it back to whichever of the two lanes it reaches first.
        donorLane.SetLastAssignedFormation(Team.TeamIndex, null);
        AssignToLane(formation, openLane);
        _nextRepairTime = now + RepairCooldown;

        _logger.Info($"[siege-ai] manned open lane: {formation.FormationIndex}[n={formation.CountOfUnits}] " +
                     $"{donorLane.LaneSide}[cap={donorLane.CalculateLaneCapacity():F0}] -> " +
                     $"{openLane.LaneSide}[cap={openLane.CalculateLaneCapacity():F0}]");
    }

    // A ladder lane also reports IsOpen once its ladders are up; only a gate or a breach is an opening.
    private AssaultLane ToAssaultLane(SiegeLane lane, int index)
    {
        var formation = lane.GetLastAssignedFormation(Team.TeamIndex);
        var isOpening = lane.IsOpen && (lane.HasGate || lane.IsBreach);

        return new AssaultLane(index, isOpening, lane.CalculateLaneCapacity(), formation?.CountOfUnits ?? 0);
    }

    private void RepairRunawayLane()
    {
        if (TaleWorlds.MountAndBlade.Mission.Current.CurrentTime < _nextRepairTime) return;

        var lanes = TeamAISiegeComponent.SiegeLanes;
        if (lanes == null) return;

        // Only lanes vanilla has already committed a live formation to. Re-pairing within that set
        // means DetermineCurrentLanes (private) never has to be reimplemented, and no lane or
        // formation it rejected can be introduced here.
        var assigned = lanes
            .Where(lane => !lane.CalculateIsLaneUnusable())
            .Select(lane => (Lane: lane, Formation: lane.GetLastAssignedFormation(Team.TeamIndex)))
            .Where(pair => pair.Formation != null && pair.Formation.CountOfUnits > 0)
            .ToList();
        if (assigned.Count < 2) return;

        var crowded = assigned.OrderByDescending(pair => pair.Formation.CountOfUnits).First();
        // A gate lane counts only once its gate is open: with a ram, the shut gate lane reported more
        // room than a ladder lane, and the swap sent the infantry block to wait behind the ram while
        // the ladder lanes started with 1-3 men (run 77). RamCrewTopUp crews the ram instead.
        var roomiest = assigned
            .Where(pair => !pair.Lane.HasGate || pair.Lane.IsOpen)
            .OrderByDescending(pair => pair.Lane.CalculateLaneCapacity())
            .FirstOrDefault();
        if (roomiest.Lane == null || crowded.Lane == roomiest.Lane) return;
        if (roomiest.Lane.CalculateLaneCapacity() <= crowded.Lane.CalculateLaneCapacity()) return;

        var crowdedCount = crowded.Formation.CountOfUnits;
        var roomiestCount = roomiest.Formation.CountOfUnits;
        if (crowdedCount < roomiestCount * RunawaySizeRatio) return;
        if (crowdedCount < roomiestCount + RunawaySizeMargin) return;

        AssignToLane(crowded.Formation, roomiest.Lane);
        AssignToLane(roomiest.Formation, crowded.Lane);
        _nextRepairTime = TaleWorlds.MountAndBlade.Mission.Current.CurrentTime + RepairCooldown;

        _logger.Info($"[siege-ai] swapped runaway lane: " +
                     $"{crowded.Formation.FormationIndex}[n={crowdedCount}] " +
                     $"{crowded.Lane.LaneSide}[cap={crowded.Lane.CalculateLaneCapacity():F0}] -> " +
                     $"{roomiest.Lane.LaneSide}[cap={roomiest.Lane.CalculateLaneCapacity():F0}], " +
                     $"{roomiest.Formation.FormationIndex}[n={roomiestCount}] takes its place");
    }

    // Mirrors AssignMeleeFormationsToLanes, so a re-paired formation ends up in exactly the state
    // vanilla would have left it in had it made this pairing itself.
    private void AssignToLane(Formation formation, SiegeLane lane)
    {
        formation.AI.Side = lane.LaneSide;
        formation.AI.ResetBehaviorWeights();
        SetDefaultBehaviorWeights(formation);
        formation.AI.SetBehaviorWeight<BehaviorAssaultWalls>(1f);
        formation.AI.SetBehaviorWeight<BehaviorUseSiegeMachines>(1f);
        formation.AI.SetBehaviorWeight<BehaviorWaitForLadders>(1f);
        lane.SetLastAssignedFormation(Team.TeamIndex, formation);
    }
}

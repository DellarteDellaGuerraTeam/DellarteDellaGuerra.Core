using System.Collections.Generic;
using System.Linq;
using DellarteDellaGuerra.Domain.Common.Logging.Port;
using DellarteDellaGuerra.Domain.SiegeTactics;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.Integration.SiegeTactics.Mission;

/// <summary>
/// Gives an attacking formation the player commands the same ladder split as the AI's storm
/// (LaneLadderSplit) while his order sends it over the wall: to use a ladder, to charge, or to
/// charge, advance or move to a point on the wall walk or inside, told apart by the target's
/// navmesh face as vanilla's ladder queue does. Any other order, or the formation going back to
/// AI control, lifts the split at once. A formation's AI behaviours are not ticked while the player
/// commands it, so the storm cannot do this itself.
///
/// The lane is the one of the ladder the formation was ordered to use; else the formation's own lane
/// from the siege AI; else the lane with the fewest attackers already sent to it, the nearer one on
/// a tie. It is kept while the order holds. By nearest alone, two formations charged from beside the
/// player both took the right ladders and left the left ones idle. A formation is never split or
/// merged: men of several formations queue at the same ladder, as in vanilla.
/// </summary>
public class PlayerLadderOrdersMissionLogic : MissionLogic
{
    private const float TickSeconds = 1f;

    private readonly LadderStormRule _ladderStormRule;
    private readonly ILogger _logger;
    private readonly Dictionary<Formation, LaneLadderSplit> _splits = new();
    private readonly Dictionary<Formation, SiegeLane> _laneOf = new();

    private float _nextTickTime;

    public PlayerLadderOrdersMissionLogic(LadderStormRule ladderStormRule, ILoggerFactory loggerFactory)
    {
        _ladderStormRule = ladderStormRule;
        _logger = loggerFactory.CreateLogger<PlayerLadderOrdersMissionLogic>();
    }

    public override void OnMissionTick(float dt)
    {
        if (Mission.CurrentTime < _nextTickTime || TeamAISiegeComponent.SiegeLanes == null)
        {
            return;
        }

        _nextTickTime = Mission.CurrentTime + TickSeconds;

        foreach (var formation in Mission.Teams
                     .Where(team => team.Side == BattleSideEnum.Attacker && !team.IsPlayerSergeant)
                     .SelectMany(team => team.FormationsIncludingEmpty))
        {
            Steer(formation);
        }
    }

    private void Steer(Formation formation)
    {
        var ladders = formation.CountOfUnits == 0 || formation.IsAIControlled ? null : LaddersOrderedOver(formation);
        var isSplit = _splits.TryGetValue(formation, out var split);

        if (ladders == null)
        {
            _laneOf.Remove(formation);

            if (isSplit)
            {
                split!.ReleaseAll();
                _splits.Remove(formation);
                _logger.Info($"[siege-ai] player ladder split lifted: {formation.FormationIndex}[n={formation.CountOfUnits}]");
            }

            return;
        }

        if (!isSplit)
        {
            split = new LaneLadderSplit(_ladderStormRule);
            _splits[formation] = split;
            _logger.Info($"[siege-ai] player ladder split: {formation.FormationIndex}[n={formation.CountOfUnits}] " +
                         $"order={formation.GetReadonlyMovementOrderReference().OrderEnum} ladders={ladders.Count}");
        }

        split!.Steer(formation, ladders);
    }

    // The lane ladders the formation's order sends it over, or null when it does not.
    private List<SiegeLadder>? LaddersOrderedOver(Formation formation)
    {
        var lanes = TeamAISiegeComponent.SiegeLanes;
        var usedLadder = Ladders(lanes.SelectMany(lane => lane.PrimarySiegeWeapons))
            .FirstOrDefault(ladder => ladder.IsUsedByFormation(formation));

        if (usedLadder != null)
        {
            _laneOf[formation] = lanes.First(lane => lane.PrimarySiegeWeapons.Contains(usedLadder));
            return LaneLadders(_laneOf[formation]);
        }

        if (!IsOrderedOverTheWall(formation))
        {
            return null;
        }

        if (!_laneOf.TryGetValue(formation, out var lane) || !HasRaisedLadder(lane))
        {
            lane = LaneFor(formation, lanes);

            if (lane == null)
            {
                return null;
            }

            _laneOf[formation] = lane;
        }

        return LaneLadders(lane);
    }

    private SiegeLane? LaneFor(Formation formation, IEnumerable<SiegeLane> lanes)
    {
        var open = lanes.Where(HasRaisedLadder).ToList();

        if (open.Count == 0)
        {
            return null;
        }

        var ownLane = open.FirstOrDefault(lane => lane.LaneSide == formation.AI.Side);

        if (ownLane != null)
        {
            return ownLane;
        }

        // The same rule as for a man's ladder: fewest men already sent there, nearer on a tie.
        var position = formation.CachedMedianPosition.AsVec2;
        var menPerLane = open.Select(lane => MenSentTo(lane, formation)).ToList();
        var metresToLane = open
            .Select(lane => LaneLadders(lane).Min(ladder => ladder.GameEntity.GlobalPosition.AsVec2.Distance(position)))
            .ToList();

        return open[_ladderStormRule.LadderFor(menPerLane, metresToLane)];
    }

    // Attackers of other formations already sent to the lane: the siege AI's lane formations and the
    // player's formations split onto it.
    private int MenSentTo(SiegeLane lane, Formation formation)
    {
        var byPlayer = _laneOf.Where(pair => pair.Key != formation && pair.Value == lane).Sum(pair => pair.Key.CountOfUnits);
        var byAi = Mission.Teams
            .Where(team => team.Side == BattleSideEnum.Attacker)
            .SelectMany(team => team.FormationsIncludingEmpty)
            .Where(other => other != formation && other.IsAIControlled && other.AI.Side == lane.LaneSide)
            .Sum(other => other.CountOfUnits);

        return byPlayer + byAi;
    }

    private static bool HasRaisedLadder(SiegeLane lane)
    {
        return LaneLadders(lane).Any(ladder => ladder.HasCompletedAction());
    }

    private bool IsOrderedOverTheWall(Formation formation)
    {
        switch (formation.GetReadonlyMovementOrderReference().OrderEnum)
        {
            case MovementOrder.MovementOrderEnum.Charge:
                return true;
            case MovementOrder.MovementOrderEnum.ChargeToTarget:
            case MovementOrder.MovementOrderEnum.Advance:
            case MovementOrder.MovementOrderEnum.Move:
                var target = formation.CreateNewOrderWorldPosition(WorldPosition.WorldPositionEnforcedCache.NavMeshVec3);
                var face = Mission.Scene.GetPathFaceRecordFromNavMeshFacePointer(target.GetNavMesh());

                return _ladderStormRule.IsInside(face.FaceGroupIndex);
            default:
                return false;
        }
    }

    private static List<SiegeLadder> LaneLadders(SiegeLane lane)
    {
        return Ladders(lane.PrimarySiegeWeapons).ToList();
    }

    private static IEnumerable<SiegeLadder> Ladders(IEnumerable<IPrimarySiegeWeapon> weapons)
    {
        return weapons.OfType<SiegeLadder>().Where(ladder => !ladder.IsDeactivated);
    }
}

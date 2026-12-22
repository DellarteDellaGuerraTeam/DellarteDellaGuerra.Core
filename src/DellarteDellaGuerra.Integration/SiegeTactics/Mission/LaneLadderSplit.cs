using System;
using System.Collections.Generic;
using System.Linq;
using DellarteDellaGuerra.Domain.SiegeTactics;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.Integration.SiegeTactics.Mission;

/// <summary>
/// Holds each man of a formation making for a ladder lane to one of its raised ladders until he is
/// over the wall (see LadderStormRule.LadderFor).
/// - A handful per ladder climb, each sent on his own to its foot, then up to the wall walk at its
///   top (LadderOrders).
/// - A short queue stands still in arcs round its base, each man in his own place, and steps into
///   the place in front once it empties (LadderQueueRule).
/// - The rest stand in ranks at the lane's waiting spot (WaitingRanks) and leave them only to
///   refill the queue. Lanes whose ladders have no wait position queue every man at the foot.
/// - A man over the wall is let go.
///
/// Before any ladder is up, the formation marches its men straight to their waiting places (March):
/// left to vanilla until then, it walked to the ladders in one block and spread out only once the
/// first ladder rose.
///
/// Vanilla's own ladder queue sends two men up at a time at a fifth of their speed: with it,
/// Stokesay's four ladders took 4.2 climbs per report against 8.3 with DADG's climbers. The split is
/// used by the AI's storm and for a player's formation ordered over the wall. Men raising a ladder
/// are left to it.
/// </summary>
public class LaneLadderSplit
{
    private readonly LadderStormRule _ladderStormRule;
    private readonly LadderQueueRule _ladderQueueRule = new();
    private readonly WaitingStanceRule _waitingStanceRule = new();
    private readonly LadderLean _ladderLean = new();
    private readonly BarricadeCover _barricadeCover = new();
    private readonly LadderRaisers _ladderRaisers = new();
    private readonly LadderOrders _ladderOrders;
    private readonly Dictionary<SiegeLadder, LadderApproach> _approaches = new();
    private readonly Dictionary<Agent, SiegeLadder> _ladderOfMan = new();
    private readonly Dictionary<Agent, int> _placeOfMan = new();
    private readonly Dictionary<SiegeLadder, Dictionary<int, Agent>> _manAtPlace = new();
    private readonly HashSet<SiegeLadder> _raised = new();
    private readonly HashSet<Agent> _overTheWall = new();
    private LadderFaceCentres? _ladderFaceCentres;
    private WaitingRanks? _waitingRanks;
    private SiegeLadder? _ranksLadder;

    public LaneLadderSplit(LadderStormRule ladderStormRule)
    {
        _ladderStormRule = ladderStormRule;
        _ladderOrders = new LadderOrders(ladderStormRule, _waitingStanceRule);
    }

    public void Steer(Formation formation, IReadOnlyList<SiegeLadder> ladders)
    {
        var raised = ladders.Where(ladder => ladder.HasCompletedAction()).ToList();

        foreach (var agent in _ladderOfMan.Keys
                     .Where(agent => !agent.IsActive() || agent.Formation != formation || !raised.Contains(_ladderOfMan[agent]))
                     .ToList())
        {
            Release(agent);
        }

        _overTheWall.RemoveWhere(agent => !agent.IsActive());
        ShareOutAnewOnceALadderRises(raised);

        if (raised.Count == 0)
        {
            return;
        }

        foreach (var agent in _ladderRaisers.Free(formation, ladders, TaleWorlds.MountAndBlade.Mission.Current.CurrentTime))
        {
            Release(agent);
        }

        RanksFor(ladders, formation.CountOfUnits);
        var menOfLadder = raised.ToDictionary(ladder => ladder, _ => new List<Agent>());
        formation.ApplyActionOnEachUnit(agent => Hold(agent, raised, menOfLadder));

        var approaches = raised
            .Select(ladder => (Ladder: ladder, Approach: ApproachTo(ladder, ladders)))
            .Where(pair => pair.Approach != null)
            .ToList();
        var wallCap = TaleWorlds.MountAndBlade.Mission.Current.GetMissionBehavior<WallCapMissionLogic>();
        Func<Agent, bool> countsAgainstTheCap = wallCap == null ? _ => true : wallCap.CountsAgainstTheCap;
        var climbing = approaches.Sum(pair => menOfLadder[pair.Ladder]
            .Count(agent => countsAgainstTheCap(agent) &&
                            (_ladderOrders.IsClimbing(agent, pair.Approach!) || pair.Approach!.IsOnTheLadder(agent))));
        var side = approaches.FirstOrDefault().Ladder?.WeaponSide;
        var mayStart = side == null || wallCap == null ? int.MaxValue : wallCap.AttackersWhoMayStartClimbing(side.Value, climbing);

        foreach (var (ladder, approach) in approaches)
        {
            mayStart -= Climb(approach!, menOfLadder[ladder], mayStart, countsAgainstTheCap);
        }
    }

    /// <summary>
    /// Sends each man straight to his waiting place before any of the lane's ladders is up. The men
    /// nearest each ladder are let go to raise it (LadderRaisers): the game never takes a man on a
    /// scripted move to a raising point, and with every man sent to his place no ladder rose at
    /// Coventry in 195 s (run 73). Men taken to raise a ladder are left to it.
    /// </summary>
    public void March(Formation formation, IReadOnlyList<SiegeLadder> ladders, bool laddersAreReleased)
    {
        RanksFor(ladders, formation.CountOfUnits);

        if (_waitingRanks is not { } waitingRanks)
        {
            return;
        }

        waitingRanks.ForgetAllBut(formation);
        var now = TaleWorlds.MountAndBlade.Mission.Current.CurrentTime;

        // Men are freed to raise the ladders only once they are released (LadderHold).
        var raisers = laddersAreReleased ? _ladderRaisers.Free(formation, ladders, now) : new List<Agent>();

        foreach (var agent in raisers)
        {
            waitingRanks.Leave(agent, liftScriptedMove: true);
        }

        formation.ApplyActionOnEachUnit(agent =>
        {
            if (agent.IsUsingGameObject || agent.AIMoveToGameObjectIsEnabled() || agent.IsDetachedFromFormation ||
                _ladderRaisers.IsFree(agent, now))
            {
                waitingRanks.Leave(agent, liftScriptedMove: true);
                return;
            }

            waitingRanks.Stand(agent);
        });
    }

    /// <summary>Where the lane's ranks stand, or null when its ladders have no wait position.</summary>
    public Vec3? RanksFront => _waitingRanks?.Front;

    /// <summary>The share of the formation still outside the wall.</summary>
    public float ShareStillOutside(Formation formation)
    {
        if (formation.CountOfUnits == 0)
        {
            return 0f;
        }

        var outside = 0;
        formation.ApplyActionOnEachUnit(agent => outside += IsOverTheWall(agent) ? 0 : 1);

        return (float)outside / formation.CountOfUnits;
    }

    /// <summary>Men held to each ladder, waiting and climbing, for the log.</summary>
    public string Describe()
    {
        return string.Join(" ", _ladderOfMan
            .GroupBy(pair => pair.Value)
            .Select(group => $"{group.Key.WeaponSide}#{group.Key.OnWallNavMeshId}={group.Count()}" +
                             $"/w{group.Count(pair => _placeOfMan.ContainsKey(pair.Key))}" +
                             $"/c{ClimbersOf(group.Key, isUpTheWall: false)}+{ClimbersOf(group.Key, isUpTheWall: true)}")) +
               $" stalled={_ladderOrders.Stalled}" +
               (_waitingRanks == null
                   ? " ranks=none"
                   : $" ranks={_waitingRanks.Count}@({_waitingRanks.Front.x:F0},{_waitingRanks.Front.y:F0}) cover={_waitingRanks.InCover}/{_waitingRanks.CoverPlaces}") +
               $" raisers=[{_ladderRaisers.Describe()}]";
    }

    // The ladder's climbers making for its foot, or for the wall walk past its top.
    private int ClimbersOf(SiegeLadder ladder, bool isUpTheWall)
    {
        return _ladderOrders.Climbers().Count(climber => climber.Approach.Ladder == ladder && climber.IsUpTheWall == isUpTheWall);
    }

    public void ReleaseAll()
    {
        foreach (var agent in _ladderOfMan.Keys.ToList())
        {
            Release(agent);
        }

        // Men marched to their places before any ladder rose are held by the ranks alone.
        _waitingRanks?.LeaveAll();
    }

    // A man keeps the ladder he was first held to, so the lane's first ladder up took all the men
    // that came before its partner rose: at Stokesay R312 held 2 men to R313's 301. When a ladder
    // rises, the men still waiting are let go and held anew, to the ladder with the fewest men.
    private void ShareOutAnewOnceALadderRises(List<SiegeLadder> raised)
    {
        var aLadderRose = !raised.All(_raised.Contains);
        _raised.Clear();
        _raised.UnionWith(raised);

        if (!aLadderRose)
        {
            return;
        }

        foreach (var agent in _placeOfMan.Keys.ToList())
        {
            Release(agent);
        }

        // The men in the ranks are held anew too, keeping their places: shared out with the queue
        // alone, the second ladder of each lane got 12 men and then idled (run 41).
        foreach (var agent in _ladderOfMan.Keys.Where(agent => _waitingRanks?.Holds(agent) == true).ToList())
        {
            _ladderOfMan.Remove(agent);
        }
    }

    private void Hold(Agent agent, List<SiegeLadder> raised, Dictionary<SiegeLadder, List<Agent>> menOfLadder)
    {
        if (agent.IsUsingGameObject || agent.AIMoveToGameObjectIsEnabled() || agent.IsDetachedFromFormation ||
            _ladderRaisers.IsFree(agent, TaleWorlds.MountAndBlade.Mission.Current.CurrentTime))
        {
            // A man taken to raise a ladder leaves the ranks, or his place there holds him back:
            // Stokesay's R312 stood unraised until t76 with the ranks (run 42).
            _waitingRanks?.Leave(agent, liftScriptedMove: true);
            return;
        }

        if (IsOverTheWall(agent))
        {
            Release(agent);
            return;
        }

        if (!_ladderOfMan.TryGetValue(agent, out var ladder))
        {
            var menPerLadder = raised.Select(each => _ladderOfMan.Values.Count(held => held == each)).ToList();
            var metresToLadder = raised.Select(each => each.GameEntity.GlobalPosition.AsVec2.Distance(agent.Position.AsVec2)).ToList();
            ladder = raised[_ladderStormRule.LadderFor(menPerLadder, metresToLadder)];
            _ladderOfMan[agent] = ladder;
        }

        menOfLadder[ladder].Add(agent);
    }

    // The handful nearest the foot climb; everyone else keeps or takes a waiting place. Of the new
    // climbers, at most mayStart infantry go: the room the wall cap leaves (WallCapMissionLogic);
    // archers are not capped. A man already on the ladder always climbs on, whatever the cap or the
    // handful: sent back to a waiting place, he stopped halfway up and blocked the ladder. Returns
    // how many new capped climbers were sent.
    private int Climb(LadderApproach approach, List<Agent> men, int mayStart, Func<Agent, bool> countsAgainstTheCap)
    {
        var onTheLadder = men.Where(approach.IsOnTheLadder).ToList();
        var pickable = men.Where(agent => !onTheLadder.Contains(agent) && !_ladderOrders.IsStalled(agent)).ToList();
        var picked = _ladderStormRule.PickFeeders(
                pickable.Select(approach.MetresToFoot).ToList(),
                pickable.Select(agent => _ladderOrders.IsClimbing(agent, approach)).ToList())
            .Select(man => pickable[man])
            .ToList();
        var newClimbers = picked.Where(agent => !_ladderOrders.IsClimbing(agent, approach)).ToList();
        var newCapped = newClimbers.Where(countsAgainstTheCap).Take(Math.Max(0, mayStart)).ToList();
        newClimbers = newCapped.Concat(newClimbers.Where(agent => !countsAgainstTheCap(agent))).ToList();
        var climbers = new HashSet<Agent>(picked.Where(agent => _ladderOrders.IsClimbing(agent, approach))
            .Concat(newClimbers)
            .Concat(onTheLadder));

        foreach (var agent in climbers)
        {
            LeavePlace(agent);
            _waitingRanks?.Leave(agent, liftScriptedMove: false);
            _ladderOrders.SendUp(agent, approach);
        }

        var unqueued = men.Where(agent => !climbers.Contains(agent) && !_placeOfMan.ContainsKey(agent))
            .OrderBy(approach.MetresToFoot)
            .ToList();
        var toQueue = _waitingRanks == null ? unqueued.Count : _ladderQueueRule.MenToQueue(_manAtPlace[approach.Ladder].Count);

        foreach (var agent in unqueued.Take(toQueue))
        {
            _waitingRanks?.Leave(agent, liftScriptedMove: false);
            Wait(agent, approach);
        }

        foreach (var agent in unqueued.Skip(toQueue))
        {
            _waitingRanks!.Stand(agent);
        }

        return newCapped.Count;
    }

    // The ranks stand at the lane's ladders' wait position, the front rank square to the way to
    // them, about 4 deep, behind the lane's barricades first. They are laid out again only when the
    // formation is steered to other ladders.
    private void RanksFor(IReadOnlyList<SiegeLadder> ladders, int men)
    {
        var first = ladders.FirstOrDefault();

        if (first == _ranksLadder)
        {
            return;
        }

        foreach (var agent in _ladderOfMan.Keys.Where(agent => _waitingRanks?.Holds(agent) == true).ToList())
        {
            _waitingRanks!.Leave(agent, liftScriptedMove: true);
        }

        _ranksLadder = first;
        _waitingRanks = null;
        var spots = ladders.Where(ladder => ladder.InitialWaitPosition != null).ToList();

        if (spots.Count == 0)
        {
            return;
        }

        var front = spots.Aggregate(Vec3.Zero, (sum, ladder) => sum + ladder.InitialWaitPosition.GlobalPosition) * (1f / spots.Count);
        var laddersCentre = ladders.Aggregate(Vec3.Zero, (sum, ladder) => sum + ladder.GameEntity.GlobalPosition) * (1f / ladders.Count);
        var sceneWidth = spots.Select(ladder => ladder.InitialWaitPosition.GetFirstScriptOfType<TacticalPosition>()?.Width ?? 0f).Max();
        var width = _ladderQueueRule.RankWidth(sceneWidth, men);
        var otherSpots = TaleWorlds.MountAndBlade.Mission.Current.ActiveMissionObjects.OfType<SiegeLadder>()
            .Where(ladder => !ladders.Contains(ladder) && ladder.InitialWaitPosition != null)
            .Select(ladder => ladder.InitialWaitPosition.GlobalPosition.AsVec2)
            .ToList();
        var cover = _barricadeCover.PlacesFor(front.AsVec2, laddersCentre.AsVec2, otherSpots);
        _waitingRanks = new WaitingRanks(_ladderQueueRule, _waitingStanceRule, front, laddersCentre.AsVec2, width, cover);
    }

    private void Wait(Agent agent, LadderApproach approach)
    {
        var manAtPlace = _manAtPlace[approach.Ladder];
        var unusable = new HashSet<int>(manAtPlace.Keys);

        while (true)
        {
            var place = _ladderQueueRule.PlaceFor(approach.Places, unusable, (agent.Position.x, agent.Position.y));

            if (place < 0)
            {
                // No place left: he climbs, as before the queue.
                _ladderOrders.SendUp(agent, approach);
                return;
            }

            if (approach.PlaceOnGround(place) is { } ground)
            {
                manAtPlace[place] = agent;
                _placeOfMan[agent] = place;
                _ladderOrders.SendToWait(agent, approach, place, ground);
                return;
            }

            unusable.Add(place);
        }
    }

    // The emptied place is taken by the nearest man on the next arc out, his by the next one out
    // from him, and so on: each moves about a metre, and the rest of the crowd stands.
    private void LeavePlace(Agent agent)
    {
        if (!_placeOfMan.TryGetValue(agent, out var emptied))
        {
            return;
        }

        _placeOfMan.Remove(agent);
        var ladder = _ladderOfMan[agent];
        var approach = _approaches[ladder];
        var manAtPlace = _manAtPlace[ladder];
        manAtPlace.Remove(emptied);

        var from = _ladderQueueRule.StepInto(approach.Places, manAtPlace.Keys, emptied);

        while (from >= 0)
        {
            var man = manAtPlace[from];
            manAtPlace.Remove(from);
            manAtPlace[emptied] = man;
            _placeOfMan[man] = emptied;
            _ladderOrders.SendToWait(man, approach, emptied, approach.PlaceOnGround(emptied)!.Value);

            emptied = from;
            from = _ladderQueueRule.StepInto(approach.Places, manAtPlace.Keys, emptied);
        }
    }

    private LadderApproach? ApproachTo(SiegeLadder ladder, IReadOnlyList<SiegeLadder> laneLadders)
    {
        if (!_approaches.TryGetValue(ladder, out var approach) && ladder.TargetCastlePosition is WallSegment wall)
        {
            _ladderFaceCentres ??= new LadderFaceCentres(TaleWorlds.MountAndBlade.Mission.Current.Scene);
            approach = new LadderApproach(ladder, wall, laneLadders, _ladderLean, _ladderFaceCentres, _ladderStormRule, _ladderQueueRule);
            _approaches[ladder] = approach;
            _manAtPlace[ladder] = new Dictionary<int, Agent>();
        }

        return approach;
    }

    // Once over, a man is never held again: let go at his ladder's top, he stood on its own landing
    // face, counted as outside, and would have been sent back up it.
    private bool IsOverTheWall(Agent agent)
    {
        if (_overTheWall.Contains(agent))
        {
            return true;
        }

        var isUp = _ladderStormRule.IsInside(agent.GetCurrentNavigationFaceId()) ||
                   _ladderOfMan.TryGetValue(agent, out var ladder) && _approaches.TryGetValue(ladder, out var approach) &&
                   approach.IsAtTheTop(agent);

        if (isUp)
        {
            _overTheWall.Add(agent);
        }

        return isUp;
    }

    private void Release(Agent agent)
    {
        if (_ladderOfMan.ContainsKey(agent))
        {
            LeavePlace(agent);
        }

        _waitingRanks?.Leave(agent, liftScriptedMove: true);

        _ladderOfMan.Remove(agent);
        _ladderOrders.Release(agent);
    }
}

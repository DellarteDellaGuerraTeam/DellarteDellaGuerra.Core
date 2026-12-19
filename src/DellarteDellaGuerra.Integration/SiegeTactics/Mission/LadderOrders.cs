using System.Collections.Generic;
using System.Linq;
using DellarteDellaGuerra.Domain.SiegeTactics;
using TaleWorlds.Engine;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.Integration.SiegeTactics.Mission;

/// <summary>
/// The scripted move each steered man is on: to his ladder's foot, up to the wall walk at its top,
/// or to a waiting place round its base. A move is scripted again only when it changes. Scripted
/// men are left alone by vanilla's ladder queue, which sends two men up at a time at a fifth of
/// their speed.
/// </summary>
public class LadderOrders
{
    // A climber's order, in place of a waiting place.
    private const int ToTheFoot = -2;
    private const int UpTheWall = -1;

    // How long a climber who stalled at his foot stays out of the climbing places.
    private const float StalledSeconds = 30f;

    private readonly LadderStormRule _ladderStormRule;
    private readonly WaitingStanceRule _waitingStanceRule;
    private readonly LadderFaceBars _ladderFaceBars;
    private readonly Dictionary<Agent, (LadderApproach Approach, int Place, float Since)> _orders = new();
    private readonly Dictionary<Agent, float> _stalledUntil = new();

    public LadderOrders(LadderStormRule ladderStormRule, WaitingStanceRule waitingStanceRule)
    {
        _ladderStormRule = ladderStormRule;
        _waitingStanceRule = waitingStanceRule;
        _ladderFaceBars = new LadderFaceBars(ladderStormRule);
    }

    public int Climbing => _orders.Values.Count(order => order.Place < 0);

    public int Waiting => _orders.Values.Count(order => order.Place >= 0);

    public int Stalled => _stalledUntil.Keys.Count(IsStalled);

    public IReadOnlyCollection<Agent> Men => _orders.Keys;

    public IEnumerable<(Agent Agent, LadderApproach Approach, bool IsUpTheWall)> Climbers()
    {
        return _orders.Where(order => order.Value.Place < 0)
            .Select(order => (order.Key, order.Value.Approach, order.Value.Place == UpTheWall));
    }

    /// <summary>Whether the man stalled at a ladder's foot a moment ago and should not climb yet.</summary>
    public bool IsStalled(Agent agent)
    {
        return _stalledUntil.TryGetValue(agent, out var until) && TaleWorlds.MountAndBlade.Mission.Current.CurrentTime < until;
    }

    public bool IsClimbing(Agent agent, LadderApproach approach)
    {
        return _orders.TryGetValue(agent, out var order) && order.Approach == approach && order.Place < 0;
    }

    /// <summary>
    /// Sends a climber to his ladder's foot, then up to the wall walk at its top, barred from the
    /// other ladders. Sent straight to the wall walk, he took whichever ladder of a close pair was
    /// nearer.
    /// </summary>
    public void SendUp(Agent agent, LadderApproach approach)
    {
        _ladderFaceBars.Bar(agent, approach.Ladder);

        // A climber's shield is his own again, as before the queue.
        WaitingShields()?.Lower(agent);

        var now = TaleWorlds.MountAndBlade.Mission.Current.CurrentTime;
        var isOnThisLadder = _orders.TryGetValue(agent, out var order) && order.Approach == approach;
        var secondsMakingForTheFoot = isOnThisLadder && order.Place == ToTheFoot ? now - order.Since : 0f;
        var place = _ladderStormRule.ShouldMakeForTheWallWalk(approach.MetresToFoot(agent), approach.MetresAboveFoot(agent),
            isOnThisLadder && order.Place == UpTheWall, secondsMakingForTheFoot)
            ? UpTheWall
            : ToTheFoot;

        if (isOnThisLadder && order.Place == place)
        {
            GiveUpIfStalled(agent, approach, place, now - order.Since);
            return;
        }

        var target = place == UpTheWall ? approach.ClimbTarget : approach.FootPlace;
        agent.SetScriptedPosition(ref target, addHumanLikeDelay: false);

        // A man vanilla's ladder queue had already sent up keeps its fifth of his speed.
        agent.SetMaximumSpeedLimit(-1f, isMultiplier: false);
        _orders[agent] = (approach, place, now);
    }

    // A climber stalled at the foot gives up his place, so that another man takes it, and waits his
    // turn again.
    private void GiveUpIfStalled(Agent agent, LadderApproach approach, int place, float secondsOnOrder)
    {
        if (place != UpTheWall || !_ladderStormRule.IsStalledAtFoot(secondsOnOrder, approach.MetresAboveFoot(agent)))
        {
            return;
        }

        Release(agent);
        _stalledUntil[agent] = TaleWorlds.MountAndBlade.Mission.Current.CurrentTime + StalledSeconds;
    }

    /// <summary>
    /// Sends a man to his waiting place round his ladder's base, barred from the other ladders like
    /// a climber, so that the place he is sent on to next is still his own ladder's. He faces the
    /// wall there, shield up (WaitingStanceRule).
    /// </summary>
    public void SendToWait(Agent agent, LadderApproach approach, int place, WorldPosition target)
    {
        _ladderFaceBars.Bar(agent, approach.Ladder);

        if (_orders.TryGetValue(agent, out var order) && order.Approach == approach && order.Place == place)
        {
            return;
        }

        agent.SetScriptedPositionAndDirection(ref target, approach.Inward.RotationInRadians, addHumanLikeDelay: false);
        _orders[agent] = (approach, place, TaleWorlds.MountAndBlade.Mission.Current.CurrentTime);

        WaitingShields()?.Raise(agent, _waitingStanceRule.GuardFor(approach.Places[place].Arc));
    }

    public void Release(Agent agent)
    {
        _ladderFaceBars.Lift(agent);
        WaitingShields()?.Lower(agent);

        if (_orders.Remove(agent) && agent.IsActive())
        {
            agent.DisableScriptedMovement();
        }
    }

    public void ReleaseAll()
    {
        foreach (var agent in _orders.Keys.ToList())
        {
            Release(agent);
        }
    }

    private static WaitingShieldsMissionLogic? WaitingShields()
    {
        return TaleWorlds.MountAndBlade.Mission.Current?.GetMissionBehavior<WaitingShieldsMissionLogic>();
    }
}

using System.Collections.Generic;
using System.Linq;
using DellarteDellaGuerra.Domain.SiegeTactics;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.Integration.SiegeTactics.Mission;

/// <summary>
/// Where a ladder lane's infantry held back by the wall cap wait: as the attackers wait for their
/// ladders (WaitingRanks), behind the castle's barricades near the lane's reserve first, then in
/// ranks at the reserve, facing the wall, shield men in front and shields up. Sent to the reserve
/// point itself, every held man of a lane stood in one crowd there.
/// </summary>
public class DefenderReserve
{
    private readonly LadderQueueRule _ladderQueueRule = new();
    private readonly WaitingStanceRule _waitingStanceRule = new();
    private readonly BarricadeCover _barricadeCover = new();
    private readonly Dictionary<FormationAI.BehaviorSide, WaitingRanks> _ranksOfLane = new();

    /// <summary>Sends a held man to his waiting place at the lane's reserve, unless he has one.</summary>
    public void Stand(SiegeLane lane, Agent agent, WorldPosition reserve, Vec3 wall, IReadOnlyList<Vec2> otherReserves, int men)
    {
        if (!_ranksOfLane.TryGetValue(lane.LaneSide, out var ranks))
        {
            var front = reserve.GetGroundVec3();
            var sceneWidth = lane.DefensePoints.FirstOrDefault()?.WaitPosition?.Width ?? 0f;
            var cover = _barricadeCover.PlacesFor(front.AsVec2, wall.AsVec2, otherReserves);
            ranks = new WaitingRanks(_ladderQueueRule, _waitingStanceRule, front, wall.AsVec2, _ladderQueueRule.RankWidth(sceneWidth, men), cover);
            _ranksOfLane[lane.LaneSide] = ranks;
        }

        ranks.Stand(agent);
    }

    /// <summary>Frees the man's waiting place and lifts his scripted move.</summary>
    public void Leave(Agent agent)
    {
        foreach (var ranks in _ranksOfLane.Values)
        {
            ranks.Leave(agent, liftScriptedMove: true);
        }
    }

    public void LeaveAll()
    {
        foreach (var ranks in _ranksOfLane.Values)
        {
            ranks.LeaveAll();
        }
    }

    /// <summary>Men in cover out of its places, and men waiting in all, for the log.</summary>
    public string Describe(FormationAI.BehaviorSide side)
    {
        return _ranksOfLane.TryGetValue(side, out var ranks) ? $"{ranks.InCover}/{ranks.CoverPlaces} of {ranks.Count}" : "none";
    }
}

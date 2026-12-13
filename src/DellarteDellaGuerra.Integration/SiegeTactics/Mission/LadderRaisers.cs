using System.Collections.Generic;
using System.Linq;
using DellarteDellaGuerra.Domain.SiegeTactics;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.Integration.SiegeTactics.Mission;

/// <summary>
/// The lane's men let go to raise a ladder the defenders pushed back (FallenLadderRule): the
/// men nearest the fallen ladder leave their ranks, cover places or queue so that the game can
/// send them to its raising points.
/// </summary>
public class LadderRaisers
{
    // A ladder's raising points; its others are the defenders' push point and the fork pickup.
    private const string AttackerPointTag = "attacker";

    private readonly FallenLadderRule _fallenLadderRule = new();
    private readonly Dictionary<Agent, (SiegeLadder Ladder, float FreedAt)> _freed = new();
    private readonly Dictionary<SiegeLadder, float> _lastFreedAt = new();
    private readonly Dictionary<SiegeLadder, int> _timesFreed = new();

    /// <summary>The men to let go now, for every ladder of the lane that is down.</summary>
    public List<Agent> Free(Formation formation, IReadOnlyList<SiegeLadder> ladders, float now)
    {
        var men = new List<Agent>();
        formation.ApplyActionOnEachUnit(agent => men.Add(agent));
        var letGo = new List<Agent>();

        foreach (var ladder in ladders.Where(IsDown))
        {
            var sinceLastFreed = _lastFreedAt.TryGetValue(ladder, out var lastFreedAt) ? now - lastFreedAt : float.MaxValue;
            var raisingPointsBusy = ladder.StandingPoints.Count(point => point.GameEntity.HasTag(AttackerPointTag) && (point.HasUser || point.HasAIMovingTo));
            var count = _fallenLadderRule.MenToFree(true, raisingPointsBusy, sinceLastFreed);

            if (count == 0)
            {
                continue;
            }

            var foot = ladder.GameEntity.GlobalPosition;
            var nearest = men
                .Where(agent => agent.IsActive() && !_freed.ContainsKey(agent) && !letGo.Contains(agent) && !agent.IsUsingGameObject)
                .OrderBy(agent => agent.Position.DistanceSquared(foot))
                .Take(count);

            foreach (var agent in nearest)
            {
                _freed[agent] = (ladder, now);
                letGo.Add(agent);
            }

            _lastFreedAt[ladder] = now;
            _timesFreed[ladder] = _timesFreed.TryGetValue(ladder, out var times) ? times + 1 : 1;
        }

        return letGo;
    }

    /// <summary>Whether a man let go to raise a ladder is still left to the game.</summary>
    public bool IsFree(Agent agent, float now)
    {
        if (!_freed.TryGetValue(agent, out var freed))
        {
            return false;
        }

        if (_fallenLadderRule.StaysFree(IsDown(freed.Ladder), now - freed.FreedAt))
        {
            return true;
        }

        _freed.Remove(agent);
        return false;
    }

    /// <summary>Men let go to raise each fallen ladder and how many times men were let go, for the log.</summary>
    public string Describe()
    {
        return string.Join(",", _lastFreedAt.Keys.Select(ladder =>
            $"{ladder.WeaponSide}#{ladder.OnWallNavMeshId}:{_freed.Values.Count(freed => freed.Ladder == ladder)}x{_timesFreed[ladder]}"));
    }

    private static bool IsDown(SiegeLadder ladder)
    {
        return ladder.State == SiegeLadder.LadderState.OnLand;
    }
}

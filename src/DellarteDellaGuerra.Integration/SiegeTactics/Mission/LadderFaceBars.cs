using System.Collections.Generic;
using System.Linq;
using DellarteDellaGuerra.Domain.SiegeTactics;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.Integration.SiegeTactics.Mission;

/// <summary>
/// Bars a climber from the other ladders' navmesh faces (see LadderStormRule.LadderFacesToBar), so
/// that his path to the wall walk runs up his own ladder, and lifts the bar when he is done.
/// </summary>
public class LadderFaceBars
{
    private readonly LadderStormRule _ladderStormRule;
    private readonly Dictionary<Agent, (SiegeLadder Ladder, IReadOnlyList<int> Faces)> _bars = new();

    private List<int>? _ladderFaces;

    public LadderFaceBars(LadderStormRule ladderStormRule)
    {
        _ladderStormRule = ladderStormRule;
    }

    public void Bar(Agent agent, SiegeLadder ladder)
    {
        if (_bars.TryGetValue(agent, out var bar) && bar.Ladder == ladder)
        {
            return;
        }

        Lift(agent);

        _ladderFaces ??= TaleWorlds.MountAndBlade.Mission.Current.ActiveMissionObjects.OfType<SiegeLadder>()
            .Select(each => each.OnWallNavMeshId)
            .Where(face => face > 0)
            .ToList();

        var faces = _ladderStormRule.LadderFacesToBar(ladder.OnWallNavMeshId, _ladderFaces, agent.GetCurrentNavigationFaceId());

        foreach (var face in faces)
        {
            agent.SetAgentExcludeStateForFaceGroupId(face, true);
        }

        _bars[agent] = (ladder, faces);
    }

    public void Lift(Agent agent)
    {
        if (!_bars.TryGetValue(agent, out var bar))
        {
            return;
        }

        _bars.Remove(agent);

        if (!agent.IsActive())
        {
            return;
        }

        foreach (var face in bar.Faces)
        {
            agent.SetAgentExcludeStateForFaceGroupId(face, false);
        }
    }
}

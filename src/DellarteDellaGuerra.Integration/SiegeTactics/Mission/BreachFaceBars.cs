using System.Collections.Generic;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.Integration.SiegeTactics.Mission;

/// <summary>
/// Bars a man held to his own breach from the other breaches' rubble faces (see
/// BreachHoldRule.BreachFacesToBar), and lifts the bar when he is let go.
/// </summary>
public class BreachFaceBars
{
    private readonly Dictionary<Agent, IReadOnlyList<int>> _barredFacesOfMan = new();

    public void Bar(Agent agent, IReadOnlyList<int> faces)
    {
        Lift(agent);

        foreach (var face in faces)
        {
            agent.SetAgentExcludeStateForFaceGroupId(face, true);
        }

        _barredFacesOfMan[agent] = faces;
    }

    public void Lift(Agent agent)
    {
        if (!_barredFacesOfMan.TryGetValue(agent, out var faces))
        {
            return;
        }

        _barredFacesOfMan.Remove(agent);

        if (!agent.IsActive())
        {
            return;
        }

        foreach (var face in faces)
        {
            agent.SetAgentExcludeStateForFaceGroupId(face, false);
        }
    }
}

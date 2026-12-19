using System.Collections.Generic;
using System.Linq;
using DellarteDellaGuerra.Domain.SiegeTactics;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.Integration.SiegeTactics.Mission;

/// <summary>
/// Keeps the shields of attackers waiting to storm the wall raised, the way vanilla's shield wall
/// raises them (Agent.EnforceShieldUsage, as ArrangementOrder.OnApply calls it), for as long as they
/// wait in a barricade's cover, the ranks or a ladder's queue, and gives each man back vanilla's own
/// shield use the moment he stops waiting.
///
/// Every half second vanilla sets each AI man's shield back to what his formation's arrangement wants
/// (Agent.TickAsAI, UpdateFormationOrders), which for the storming formation's loose order is no
/// shield at all. KeepRaised raises the waiting men's shields again straight after the agents' tick
/// (see SubModule.AfterAsyncTickTick), so they never drop.
/// </summary>
public class WaitingShieldsMissionLogic : MissionLogic
{
    private readonly Dictionary<Agent, Agent.UsageDirection> _guardOfMan = new();

    /// <summary>Raises a waiting man's shield, if he carries one.</summary>
    public void Raise(Agent agent, ShieldGuard shieldGuard)
    {
        if (!agent.IsActive() || !agent.IsAIControlled || !agent.HasShieldCached)
        {
            return;
        }

        var direction = shieldGuard == ShieldGuard.Front ? Agent.UsageDirection.DefendDown : Agent.UsageDirection.DefendUp;

        if (_guardOfMan.TryGetValue(agent, out var held) && held == direction)
        {
            return;
        }

        _guardOfMan[agent] = direction;
        agent.EnforceShieldUsage(direction);
    }

    /// <summary>Gives a man who stops waiting back the shield use vanilla's formation gives him.</summary>
    public void Lower(Agent agent)
    {
        if (!_guardOfMan.Remove(agent) || !agent.IsActive())
        {
            return;
        }

        GiveBackVanillaShieldUse(agent);
    }

    /// <summary>Raises the waiting men's shields again after vanilla's tick has set them back.</summary>
    public void KeepRaised()
    {
        var gone = _guardOfMan.Keys.Where(agent => !agent.IsActive() || !agent.IsAIControlled || agent.IsRetreating()).ToList();

        foreach (var agent in gone)
        {
            Lower(agent);
        }

        foreach (var pair in _guardOfMan)
        {
            pair.Key.EnforceShieldUsage(pair.Value);
        }
    }

    public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
    {
        _guardOfMan.Remove(affectedAgent);
    }

    // What Agent.TickAsAI would set: the formation arrangement's shield use, none outside a formation,
    // in a rout or under a player's hands.
    private static void GiveBackVanillaShieldUse(Agent agent)
    {
        if (agent.Formation == null || agent.IsRetreating() || !agent.IsAIControlled)
        {
            agent.EnforceShieldUsage(Agent.UsageDirection.None);
            return;
        }

        agent.UpdateFormationOrders();
    }
}

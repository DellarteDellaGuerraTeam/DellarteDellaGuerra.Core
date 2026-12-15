using System.Collections.Generic;
using System.Linq;
using DellarteDellaGuerra.Domain.Common.Logging.Port;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.Integration.SiegeTactics.Mission;

/// <summary>
/// One storming formation's men walking to a gate's lever, whoever sent them: the openers or the
/// gate's own AI. At Dartmouth and Lancaster the openers were sent, and for up to 109 s nobody
/// reached the lever nor was anybody else sent (run 101): a man walking to it holds it. One who walks
/// longer than WalkSeconds goes back to his formation, the way vanilla frees a slot
/// (UsableMachine.AddAgentAtSlotIndex), and is never sent again.
/// </summary>
public class GateWalkers
{
    private const float WalkSeconds = 30f;

    private readonly ILogger _logger;
    private readonly Dictionary<CastleGate, (Agent Agent, float Start)> _walking = new();
    private readonly HashSet<Agent> _gaveUp = new();

    public GateWalkers(ILogger logger)
    {
        _logger = logger;
    }

    public int GaveUpCount => _gaveUp.Count;

    public bool HasGivenUp(Agent agent)
    {
        return _gaveUp.Contains(agent);
    }

    public void Tick(Formation formation, CastleGate? gate)
    {
        if (gate == null)
        {
            return;
        }

        var lever = gate.StandingPoints.FirstOrDefault(point => point.HasAIMovingTo);
        var walker = lever?.MovingAgent;
        LogEnded(gate, walker);

        if (lever == null || walker == null || walker.Formation != formation || gate.IsGateOpen || gate.IsDestroyed)
        {
            _walking.Remove(gate);
            return;
        }

        var now = TaleWorlds.MountAndBlade.Mission.Current.CurrentTime;

        if (!_walking.TryGetValue(gate, out var walking) || walking.Agent != walker)
        {
            _walking[gate] = (walker, now);
            Log("walking", gate, walker, $"d={walker.Position.Distance(lever.GameEntity.GlobalPosition):F1}");
            return;
        }

        if (now - walking.Start < WalkSeconds)
        {
            return;
        }

        Log("gave up", gate, walker, $"after={now - walking.Start:F0}s face={walker.GetCurrentNavigationFaceId()}");
        ((IDetachment)gate).RemoveAgent(walker);
        walker.Formation?.AttachUnit(walker);
        _gaveUp.Add(walker);
        _walking.Remove(gate);
    }

    // Lancaster's and Dartmouth's walks ended within 1.5-15 s while the formation still held the gate
    // and the men fought on (run 101 RR8-RR9): this says what state such a man was left in.
    private void LogEnded(CastleGate gate, Agent? walker)
    {
        if (!_walking.TryGetValue(gate, out var walking) || walking.Agent == walker || !walking.Agent.IsActive())
        {
            return;
        }

        var man = walking.Agent;
        var now = TaleWorlds.MountAndBlade.Mission.Current.CurrentTime;
        Log("walk ended", gate, man, $"after={now - walking.Start:F1}s next={walker?.Index.ToString() ?? "-"} " +
                                     $"detached={man.IsDetachedFromFormation} onGate={man.Detachment == gate} " +
                                     $"moving={man.AIMoveToGameObjectIsEnabled()} using={man.IsUsingGameObject} " +
                                     $"gateOpen={gate.IsGateOpen}");
    }

    private void Log(string what, CastleGate gate, Agent walker, string detail)
    {
        var at = walker.Position;
        _logger.Info($"[siege-ai] gate opener {what}: {walker.Formation?.FormationIndex} " +
                     $"gate={(gate.GameEntity.HasTag(CastleGate.InnerGateTag) ? "inner" : "outer")} " +
                     $"agent={walker.Index} at=({at.x:F1},{at.y:F1},{at.z:F1}) {detail}");
    }
}

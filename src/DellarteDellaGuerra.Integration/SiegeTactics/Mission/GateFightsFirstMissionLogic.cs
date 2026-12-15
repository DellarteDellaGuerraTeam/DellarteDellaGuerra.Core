using System.Linq;
using DellarteDellaGuerra.Domain.Common.Logging.Port;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.Integration.SiegeTactics.Mission;

/// <summary>
/// No AI opens or shuts a siege gate while an enemy stands at it: that side must first kill the
/// enemies there. It is vanilla's own switch (UsableMachine.EnemyRangeToStopUsing: the closest enemy
/// within range of the gate, from 2 m below to 4 m above it), which CastleGate leaves off. Without
/// it the defenders shut a gate an attacker had just opened past the opener himself: Clun's inner
/// gate opened and shut 4 times before the ram broke in (run 101). Men up on the gatehouse or the
/// wall walk above do not count.
/// </summary>
public class GateFightsFirstMissionLogic : MissionLogic
{
    private const float EnemyRange = 5f;

    private readonly ILogger _logger;

    public GateFightsFirstMissionLogic(ILoggerFactory loggerFactory)
    {
        _logger = loggerFactory.CreateLogger<GateFightsFirstMissionLogic>();
    }

    public override void OnDeploymentFinished()
    {
        base.OnDeploymentFinished();

        if (Mission.MissionTeamAIType != TaleWorlds.MountAndBlade.Mission.MissionTeamAITypeEnum.Siege)
        {
            return;
        }

        var gates = Mission.ActiveMissionObjects.OfType<CastleGate>().ToList();
        gates.ForEach(gate => gate.SetEnemyRangeToStopUsing(EnemyRange));
        _logger.Info($"[siege-ai] gates fight first: {gates.Count} gates, enemy range {EnemyRange} m");
    }
}

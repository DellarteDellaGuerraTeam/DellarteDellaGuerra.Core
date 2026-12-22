using DellarteDellaGuerra.Domain.Common.Logging.Port;
using DellarteDellaGuerra.Domain.SiegeTactics;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.Integration.SiegeTactics.Mission;

/// <summary>
/// Gives the siege defenders BreachDefenceTactic in place of vanilla's TacticDefendCastle, the way
/// CapacityWeightedAssaultMissionLogic swaps the attackers' tactic: before any team AI tick, so
/// the first decision picks ours.
/// </summary>
public class BreachDefenceMissionLogic : MissionLogic
{
    private readonly BreachDefenceRule _breachDefenceRule;
    private readonly ILogger _logger;

    public BreachDefenceMissionLogic(BreachDefenceRule breachDefenceRule, ILoggerFactory loggerFactory)
    {
        _breachDefenceRule = breachDefenceRule;
        _logger = loggerFactory.CreateLogger<BreachDefenceMissionLogic>();
    }

    public override void AfterStart()
    {
        base.AfterStart();

        var defenders = Mission.DefenderTeam;

        if (defenders?.TeamAI is not TeamAISiegeComponent)
        {
            return;
        }

        defenders.RemoveTacticOption(typeof(TacticDefendCastle));
        defenders.AddTacticOption(new BreachDefenceTactic(defenders, _breachDefenceRule));
        _logger.Info("[siege-ai] breach defenders hold their breach: no charge out while the attackers are outside");
    }
}

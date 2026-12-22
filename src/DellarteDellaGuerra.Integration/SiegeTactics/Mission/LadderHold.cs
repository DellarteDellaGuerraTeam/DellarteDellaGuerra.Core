using System.Linq;
using DellarteDellaGuerra.Domain.Common.Logging.Port;
using DellarteDellaGuerra.Domain.SiegeTactics;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.Integration.SiegeTactics.Mission;

/// <summary>
/// Holds the attackers' ladders while a ram is on its way to the gate (LadderHoldRule), through the
/// siege AI's AreLaddersReady flag: vanilla's BehaviorWaitForLadders keeps a ladder lane's formation
/// at its wait position, off the ladders, until it is set. Vanilla sets the flag on every tick, but
/// only from the rams of the lanes it has formations on; the rams are read here directly, and the
/// flag is set after vanilla's own.
/// </summary>
public class LadderHold
{
    private readonly Team _team;
    private readonly LadderHoldRule _ladderHoldRule;
    private readonly ILogger _logger;

    private bool _areReleased;

    public LadderHold(Team team, LadderHoldRule ladderHoldRule, ILogger logger)
    {
        _team = team;
        _ladderHoldRule = ladderHoldRule;
        _logger = logger;
    }

    public void Tick()
    {
        if (_team.TeamAI is not TeamAISiegeComponent siegeAi || TeamAISiegeComponent.SiegeLanes == null)
        {
            return;
        }

        var rams = TaleWorlds.MountAndBlade.Mission.Current.ActiveMissionObjects.FindAllWithType<BatteringRam>().ToList();
        var ramsOnTheirWay = rams.Count(ram => !ram.IsDestroyed && !ram.IsDisabled && !ram.IsDeactivated && !ram.HasArrivedAtTarget);
        var isALadderOrdered = siegeAi.Ladders.Any(ladder => !ladder.IsDeactivated &&
            (ladder.HasCompletedAction() || ladder.UserFormations.Any(formation => !formation.IsAIControlled)));
        var breaches = TeamAISiegeComponent.SiegeLanes.Count(lane => lane.IsBreach);
        var wereReleased = _areReleased;
        _areReleased = _ladderHoldRule.AreLaddersReleased(wereReleased, ramsOnTheirWay, isALadderOrdered, breaches);

        if (_areReleased && !wereReleased)
        {
            _logger.Info($"[siege-ai] ladders released: rams on their way={ramsOnTheirWay} " +
                         $"ladder ordered={isALadderOrdered} breaches={breaches} rams=[" +
                         string.Join(",", rams.Select(ram => $"arrived={ram.HasArrivedAtTarget} destroyed={ram.IsDestroyed} " +
                                                             $"disabled={ram.IsDisabled} deactivated={ram.IsDeactivated}")) + "]");
        }

        siegeAi.SetAreLaddersReady(_areReleased);
    }
}

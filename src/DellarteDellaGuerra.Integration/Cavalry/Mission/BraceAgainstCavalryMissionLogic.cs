using System.Collections.Generic;
using DellarteDellaGuerra.Domain.Cavalry;
using DellarteDellaGuerra.Domain.Common.Logging.Port;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.Integration.Cavalry.Mission;

/// <summary>
/// Halts AI infantry to receive a cavalry charge, so its pikes and spears brace. Native agents brace only
/// while their line stands still, and nothing in vanilla stops the line: BehaviorTacticalCharge's brace
/// is reset the tick it is set, and low-tactics sides only ever run BehaviorCharge. With the line held,
/// a playtest went from no braced hits in 12 battles to 51 in one, most of them making horses rear.
///
/// <see cref="InfantryBrace"/> decides when to hold. Holding takes the formation off AI control for the
/// moment, since every behaviour reissues its own order each tick, and hands it back afterwards. A
/// formation the player has given an order in between is left with the player. Only field-battle team
/// AIs are touched.
/// </summary>
public class BraceAgainstCavalryMissionLogic : MissionLogic
{
    private const float CheckSeconds = 0.25f;

    private readonly ILogger _logger;
    private readonly Dictionary<Formation, InfantryBrace> _braces = new();

    private float _nextCheck;

    public BraceAgainstCavalryMissionLogic(ILoggerFactory loggerFactory)
    {
        _logger = loggerFactory.CreateLogger<BraceAgainstCavalryMissionLogic>();
    }

    public override void OnMissionTick(float dt)
    {
        var time = Mission.CurrentTime;

        if (time < _nextCheck)
        {
            return;
        }

        _nextCheck = time + CheckSeconds;

        foreach (var team in Mission.Teams)
        {
            if (team.TeamAI is not TeamAIGeneral)
            {
                continue;
            }

            foreach (var formation in team.FormationsIncludingEmpty)
            {
                Check(formation, time);
            }
        }
    }

    private void Check(Formation formation, float time)
    {
        _braces.TryGetValue(formation, out var brace);
        var holding = brace?.IsHolding == true;
        var mayHold = formation.CountOfUnits > 0 && formation.IsAIControlled &&
                      formation.QuerySystem.IsInfantryFormation;

        if (!holding && !mayHold)
        {
            return;
        }

        if (brace == null)
        {
            brace = new InfantryBrace();
            _braces[formation] = brace;
        }

        var cavalry = formation.CachedClosestEnemyFormation;
        var situation = SituationAgainst(formation, cavalry, time);

        if (brace.Advance(situation) == holding)
        {
            return;
        }

        if (brace.IsHolding)
        {
            Hold(formation, cavalry!);
        }
        else
        {
            Release(formation);
        }

        _logger.Info($"[brace t={time:F1}] {formation.Team.Side} {formation.FormationIndex} n={formation.CountOfUnits} " +
                     $"{(brace.IsHolding ? "Hold" : "Release")} bracers={Bracers(formation)} " +
                     $"dist={situation.DistanceToCavalry:F0} cavalrySpeed={situation.CavalrySpeed:F1} " +
                     $"heading={situation.Heading:F2}");
    }

    // Anything but an enemy cavalry formation reads as a charge from nowhere, which lets a hold go.
    private static BraceSituation SituationAgainst(Formation formation, FormationQuerySystem? cavalry, float time)
    {
        if (cavalry == null || !cavalry.IsCavalryFormation)
        {
            return new BraceSituation(time, float.MaxValue, 0f, 0f);
        }

        var position = formation.CachedMedianPosition.AsVec2;
        var cavalryPosition = cavalry.Formation.CachedMedianPosition.AsVec2;
        var velocity = cavalry.Formation.CachedCurrentVelocity;
        var speed = velocity.Length;
        var heading = speed > 0f ? velocity.Normalized().DotProduct((position - cavalryPosition).Normalized()) : 0f;

        return new BraceSituation(time, position.Distance(cavalryPosition), speed, heading);
    }

    private static void Hold(Formation formation, FormationQuerySystem cavalry)
    {
        var toCavalry = cavalry.Formation.CachedMedianPosition.AsVec2 - formation.CachedMedianPosition.AsVec2;

        formation.SetControlledByAI(false);
        formation.SetMovementOrder(MovementOrder.MovementOrderStop);
        formation.SetFacingOrder(FacingOrder.FacingOrderLookAtDirection(toCavalry.Normalized()));
    }

    // A player order replaces the Stop; such a formation now belongs to the player and stays theirs.
    private static void Release(Formation formation)
    {
        if (formation.IsAIControlled ||
            formation.GetReadonlyMovementOrderReference().OrderEnum != MovementOrder.MovementOrderEnum.Stop)
        {
            return;
        }

        formation.SetControlledByAI(true);
    }

    private static int Bracers(Formation formation)
    {
        var bracers = 0;

        formation.ApplyActionOnEachUnit(agent =>
        {
            if (agent.CanPerformBraceCached)
            {
                bracers++;
            }
        });

        return bracers;
    }
}

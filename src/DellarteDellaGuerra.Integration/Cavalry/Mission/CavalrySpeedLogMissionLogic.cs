using System.Collections.Generic;
using System.Linq;
using DellarteDellaGuerra.Domain.Common.Logging.Port;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.Integration.Cavalry.Mission;

/// <summary>
/// Diagnostic for why charging horses look slow. Once the riders are mounted it logs the battle's speed
/// penalties and one row per horse item: the stats the agent model gave the horses, and the engine's
/// resulting top speed. Every two seconds it then compares each cavalry formation's real speed with that
/// top speed, alongside the speed cap the formation puts on its riders.
///
/// Vanilla's horse speed penalties:
/// - night: x0.9 on outdoor horses;
/// - rain in the scene: x0.9;
/// - wet terrain on the campaign map at the player's party: -25% speed and x0.75 dash;
/// - no harness: -10%.
/// Dash acceleration falls from 1 to 0.1 as half the horse's weight plus its harness goes from 200 to
/// 300 kg.
/// </summary>
public class CavalrySpeedLogMissionLogic : MissionLogic
{
    private const float SampleSeconds = 2f;
    private const float SettleSeconds = 3f;
    private const float AtTopSpeed = 0.9f;

    private readonly ILogger _logger;

    private float? _firstRiderTime;
    private bool _horsesLogged;
    private float _nextSample;

    public CavalrySpeedLogMissionLogic(ILoggerFactory loggerFactory)
    {
        _logger = loggerFactory.CreateLogger<CavalrySpeedLogMissionLogic>();
    }

    public override void OnMissionTick(float dt)
    {
        base.OnMissionTick(dt);

        var time = Mission.CurrentTime;

        if (!_horsesLogged)
        {
            TryLogHorses(time);
            return;
        }

        if (time < _nextSample)
        {
            return;
        }

        _nextSample = time + SampleSeconds;
        foreach (var formation in Mission.Teams.SelectMany(team => team.FormationsIncludingEmpty))
        {
            if (formation.CountOfUnits > 0 && formation.QuerySystem.IsCavalryFormation)
            {
                LogFormationSpeed(formation, time);
            }
        }
    }

    // Mounts are built before their riders, so the stats are read a few seconds after the first rider
    // appears, once the agent model has recomputed them with the rider's skill.
    private void TryLogHorses(float time)
    {
        var mounts = Mission.Agents.Where(agent => agent.IsMount && agent.IsActive() && agent.RiderAgent != null)
            .ToList();

        if (mounts.Count == 0)
        {
            return;
        }

        _firstRiderTime ??= time;

        if (time - _firstRiderTime.Value < SettleSeconds)
        {
            return;
        }

        _horsesLogged = true;
        _logger.Info($"[cavalry-speed] env {Environment()}");

        foreach (var horse in mounts.GroupBy(mount => mount.SpawnEquipment[EquipmentIndex.Horse].Item?.StringId ?? "?"))
        {
            _logger.Info($"[cavalry-speed] horse {horse.Key} n={horse.Count()} " +
                         $"riding={horse.Average(m => m.RiderAgent.Character?.GetSkillValue(DefaultSkills.Riding) ?? 0):F0} " +
                         $"mountSpeed={Mean(horse, DrivenProperty.MountSpeed):F2} " +
                         $"maneuver={Mean(horse, DrivenProperty.MountManeuver):F1} " +
                         $"dash={Mean(horse, DrivenProperty.MountDashAccelerationMultiplier):F2} " +
                         $"topSpeedReach={Mean(horse, DrivenProperty.TopSpeedReachDuration):F2} " +
                         $"charge={Mean(horse, DrivenProperty.MountChargeDamage):F3} " +
                         $"topSpeed={horse.Average(m => m.GetMaximumForwardUnlimitedSpeed()):F2} " +
                         $"harness={horse.Count(m => !m.SpawnEquipment[EquipmentIndex.HorseHarness].IsEmpty)}");
        }
    }

    private void LogFormationSpeed(Formation formation, float time)
    {
        var speeds = new List<float>();
        var tops = new List<float>();
        var limits = new List<float>();

        formation.ApplyActionOnEachUnit(agent =>
        {
            var mount = agent.MountAgent;

            if (mount == null || !mount.IsActive())
            {
                return;
            }

            speeds.Add(mount.Velocity.AsVec2.Length);
            tops.Add(mount.GetMaximumForwardUnlimitedSpeed());
            limits.Add(mount.GetMaximumSpeedLimit());
        });

        if (speeds.Count == 0)
        {
            return;
        }

        var sorted = speeds.OrderBy(speed => speed).ToList();
        var atTop = speeds.Where((speed, i) => tops[i] > 0f && speed >= AtTopSpeed * tops[i]).Count();
        var enemy = formation.CachedClosestEnemyFormation;
        var distance = enemy == null
            ? -1f
            : formation.CachedAveragePosition.Distance(enemy.Formation.CachedMedianPosition.AsVec2);

        _logger.Info($"[cavalry-speed t={time:F1}] {formation.Team.Side} {formation.FormationIndex} " +
                     $"riders={speeds.Count} speed mean={speeds.Average():F1} median={sorted[sorted.Count / 2]:F1} " +
                     $"p90={sorted[(int)(sorted.Count * 0.9f)]:F1} top={tops.Average():F1} " +
                     $"atTop={atTop}/{speeds.Count} limit={limits.Average():F2} " +
                     $"order={formation.GetReadonlyMovementOrderReference().OrderEnum} " +
                     $"behavior={formation.AI.ActiveBehavior?.GetType().Name ?? "none"} " +
                     $"aiControlled={formation.IsAIControlled} dist={distance:F0}");
    }

    private string Environment()
    {
        var rain = Mission.Scene.GetRainDensity();
        var indoor = Mission.Scene.IsAtmosphereIndoor;

        if (Campaign.Current == null)
        {
            return $"rain={rain:F2} indoor={indoor} campaign=none";
        }

        var party = MobileParty.MainParty.Position.ToVec2();
        var terrain = Campaign.Current.Models.MapWeatherModel.GetWeatherEffectOnTerrainForPosition(party);

        return $"rain={rain:F2} indoor={indoor} night={TaleWorlds.CampaignSystem.CampaignTime.Now.IsNightTime} wetTerrain={terrain}";
    }

    private static float Mean(IEnumerable<Agent> mounts, DrivenProperty property) =>
        mounts.Average(mount => mount.GetAgentDrivenPropertyValue(property));
}

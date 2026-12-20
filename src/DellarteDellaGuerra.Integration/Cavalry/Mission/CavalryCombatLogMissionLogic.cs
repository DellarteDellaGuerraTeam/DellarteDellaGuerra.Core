using System.Collections.Generic;
using DellarteDellaGuerra.Domain.Combat;
using DellarteDellaGuerra.Domain.Common.Logging.Port;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.Integration.Cavalry.Mission;

/// <summary>
/// Diagnostic for cavalry. Logs every blow a horseman deals and every blow a rider or horse takes,
/// horse charges included (the combat-balance log skips those). At mission end it writes one table
/// grouped by who struck, how, and what they hit, then the riders each side fielded and lost.
/// The [cavalry-ai] phase lines share the same t= clock, so hits can be matched to charge cycles.
/// </summary>
public class CavalryCombatLogMissionLogic : MissionLogic
{
    private readonly ILogger _logger;
    private readonly CombatBalanceTally _hits = new();
    private readonly Dictionary<string, int> _ridersFielded = new();
    private readonly Dictionary<string, int> _ridersLost = new();
    private int _horsesLost;

    public CavalryCombatLogMissionLogic(ILoggerFactory loggerFactory)
    {
        _logger = loggerFactory.CreateLogger<CavalryCombatLogMissionLogic>();
    }

    public override void OnAgentBuild(Agent agent, Banner banner)
    {
        base.OnAgentBuild(agent, banner);

        if (agent.IsHuman && agent.HasMount)
        {
            Count(_ridersFielded, SideOf(agent));
        }
    }

    public override void OnAgentHit(Agent affectedAgent, Agent affectorAgent, in MissionWeapon affectorWeapon,
        in Blow blow, in AttackCollisionData attackCollisionData)
    {
        base.OnAgentHit(affectedAgent, affectorAgent, in affectorWeapon, in blow, in attackCollisionData);

        if (affectedAgent == null || affectorAgent == null)
        {
            return;
        }

        if (attackCollisionData.CollisionResult != CombatCollisionResult.StrikeAgent || attackCollisionData.IsFallDamage)
        {
            return;
        }

        var attacker = affectorAgent.IsMount ? affectorAgent.RiderAgent ?? affectorAgent : affectorAgent;
        var mounted = attacker.HasMount || affectorAgent.IsMount;
        var victim = VictimOf(affectedAgent);

        if (!mounted && victim == "Foot")
        {
            return;
        }

        var weapon = affectorWeapon.IsEmpty ? "unarmed" : affectorWeapon.Item.StringId;
        var weaponClass = affectorWeapon.IsEmpty ? "Unarmed" : affectorWeapon.CurrentUsageItem.WeaponClass.ToString();
        var action = ActionOf(attacker, in blow, in attackCollisionData);
        var killed = affectedAgent.Health < 1f;
        var armour = affectedAgent.GetBaseArmorEffectivenessForBodyPart(blow.VictimBodyPart);
        var speed = (attacker.MountAgent ?? attacker).Velocity.AsVec2.Length;
        var group = $"{(mounted ? "Mounted" : "Foot")} {weaponClass} {action} -> {victim}";

        _hits.Add(group, blow.InflictedDamage + (int)blow.AbsorbedByArmor, armour, blow.InflictedDamage, killed);
        _logger.Debug($"[cavalry-hit t={Mission.CurrentTime:F1}] {group} {weapon} " +
                      $"damage={blow.InflictedDamage} absorbed={blow.AbsorbedByArmor:F0} mag={blow.BaseMagnitude:F0} " +
                      $"hp={affectedAgent.Health:F0} armour={armour:F0} " +
                      $"speed={speed:F1} bonus={blow.MovementSpeedDamageModifier:F2} " +
                      $"flags={blow.BlowFlag} by={attacker.Index} on={affectedAgent.Index}");
    }

    public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState,
        KillingBlow blow)
    {
        base.OnAgentRemoved(affectedAgent, affectorAgent, agentState, blow);

        if (agentState != AgentState.Killed && agentState != AgentState.Unconscious)
        {
            return;
        }

        if (affectedAgent.IsMount)
        {
            _horsesLost++;
        }
        else if (affectedAgent.IsHuman && affectedAgent.HasMount)
        {
            Count(_ridersLost, SideOf(affectedAgent));
        }
    }

    protected override void OnEndMission()
    {
        base.OnEndMission();

        foreach (var row in _hits.Report())
        {
            _logger.Info($"[cavalry-hit summary] {row}");
        }

        foreach (var side in _ridersFielded.Keys)
        {
            _ridersLost.TryGetValue(side, out var lost);
            _logger.Info($"[cavalry-hit summary] {side} riders fielded={_ridersFielded[side]} lost mounted={lost}");
        }

        _logger.Info($"[cavalry-hit summary] horses lost={_horsesLost}");
    }

    private static string VictimOf(Agent agent)
    {
        if (agent.IsMount)
        {
            return "Horse";
        }

        return agent.HasMount ? "Rider" : "Foot";
    }

    private static string ActionOf(Agent attacker, in Blow blow, in AttackCollisionData attackCollisionData)
    {
        if (attackCollisionData.IsHorseCharge)
        {
            return "charge";
        }

        if (blow.IsMissile)
        {
            return "missile";
        }

        if (attacker.IsHuman && attacker.IsActive() && attacker.IsDoingPassiveAttack)
        {
            return "couched";
        }

        return blow.StrikeType == StrikeType.Thrust ? "thrust" : "swing";
    }

    private static string SideOf(Agent agent) => agent.Team?.Side.ToString() ?? "None";

    private static void Count(Dictionary<string, int> counts, string side)
    {
        counts.TryGetValue(side, out var count);
        counts[side] = count + 1;
    }
}

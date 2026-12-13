using System.Collections.Generic;
using DellarteDellaGuerra.Domain.PrisonBreak.Guards;
using DellarteDellaGuerra.PrisonBreak.Noise;
using SandBox;
using SandBox.Missions.AgentBehaviors;
using SandBox.Objects;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.PrisonBreak.Guards
{
    /// <summary>
    /// What a prison break guard notices: what it sees itself (the player, the prisoner once on the player's side,
    /// corpses), the footsteps of an enemy close by, and being hit. Since 1.3 a guard's alarm also rises from seeing
    /// an alarmed guard, from yells and from combat noise, so one fight pulled in every guard nearby.
    /// <list type="bullet">
    /// <item>Vanilla's per-tick alarm check (footsteps, alarmed guards, corpses) is switched off with the guard's
    /// own <c>DoNotCheckForAlarmFactorIncrease</c>. This logic feeds sight back in with vanilla's
    /// <c>GetVisualFactor</c> (view cone, distance, crouching, indoor lighting, <see cref="PrisonBreakGuardSight"/>)
    /// and footsteps with vanilla's formula (<see cref="PrisonBreakFootstepHearing"/>), and moves the guard on as
    /// vanilla does (<see cref="PrisonBreakGuardAlarm"/>): one that keeps seeing an enemy becomes alarmed, one that
    /// only hears an enemy turns to look, one that keeps seeing a corpse starts searching and then ignores that
    /// corpse. A guard wary of a corpse walks over and searches around it (<see cref="PrisonBreakCorpseSearchOrders"/>).</item>
    /// <item>Yells and combat noise are muffled (<see cref="PrisonBreakNoiseMuffler"/>).</item>
    /// </list>
    /// Vanilla still lowers the alarm over time and calms a guard down.
    /// </summary>
    public sealed class PrisonBreakGuardSenses : MissionLogic
    {
        private const float TouchingDistanceSquared = 1f;

        private readonly PrisonBreakFootstepHearing _prisonBreakFootstepHearing;
        private readonly PrisonBreakCorpseSearchOrders _prisonBreakCorpseSearchOrders;
        private readonly PrisonBreakGuardSight _prisonBreakGuardSight;
        private readonly PrisonBreakGuardAlarm _prisonBreakGuardAlarm;
        private readonly PrisonBreakNoiseMuffler _prisonBreakNoiseMuffler;
        private readonly HashSet<Agent> _sightOnlyGuards = new HashSet<Agent>();
        private readonly Dictionary<Agent, HashSet<Agent>> _corpsesIgnoredByGuard = new Dictionary<Agent, HashSet<Agent>>();
        private MBList<GameEntity> _indoorLightingAreas = new MBList<GameEntity>();

        public PrisonBreakGuardSenses(PrisonBreakFootstepHearing prisonBreakFootstepHearing,
            PrisonBreakCorpseSearchOrders prisonBreakCorpseSearchOrders, PrisonBreakGuardSight prisonBreakGuardSight,
            PrisonBreakGuardAlarm prisonBreakGuardAlarm, PrisonBreakNoiseMuffler prisonBreakNoiseMuffler)
        {
            _prisonBreakFootstepHearing = prisonBreakFootstepHearing;
            _prisonBreakCorpseSearchOrders = prisonBreakCorpseSearchOrders;
            _prisonBreakGuardSight = prisonBreakGuardSight;
            _prisonBreakGuardAlarm = prisonBreakGuardAlarm;
            _prisonBreakNoiseMuffler = prisonBreakNoiseMuffler;
        }

        public override void AfterStart()
        {
            List<GameEntity> lightingAreas = new List<GameEntity>();
            Mission.Scene.GetAllEntitiesWithScriptComponent<StealthIndoorLightingArea>(ref lightingAreas);
            _indoorLightingAreas = new MBList<GameEntity>(lightingAreas);

            _prisonBreakNoiseMuffler.ReportIfUnavailable();
        }

        public override void OnMissionTick(float dt)
        {
            Team? guardTeam = Mission.PlayerEnemyTeam;

            if (guardTeam == null || !Mission.AllowAiTicking)
            {
                return;
            }

            foreach (Agent guard in guardTeam.ActiveAgents)
            {
                AlarmedBehaviorGroup? alarmedBehaviorGroup = AlarmedBehaviorGroupOf(guard);

                if (alarmedBehaviorGroup == null || !guard.IsAIControlled)
                {
                    continue;
                }

                if (_sightOnlyGuards.Add(guard))
                {
                    alarmedBehaviorGroup.DoNotCheckForAlarmFactorIncrease = true;
                    _prisonBreakNoiseMuffler.Muffle(Mission, alarmedBehaviorGroup);
                }

                if (!guard.IsAlarmed())
                {
                    LookAround(guard, alarmedBehaviorGroup, dt);
                }
            }
        }

        // A guard that is hit fights back, whether it saw the attacker or not.
        public override void OnAgentHit(Agent affectedAgent, Agent affectorAgent, in MissionWeapon affectorWeapon, in Blow blow,
            in AttackCollisionData attackCollisionData)
        {
            if (affectorAgent == null || !_sightOnlyGuards.Contains(affectedAgent) || !affectedAgent.IsActive() ||
                !affectedAgent.IsEnemyOf(affectorAgent))
            {
                return;
            }

            AlarmedBehaviorGroupOf(affectedAgent)?.AddAlarmFactor(_prisonBreakGuardAlarm.AlarmedLevel, affectorAgent.GetWorldPosition());
            affectedAgent.SetAlarmState(Agent.AIStateFlag.Alarmed);
        }

        // The sight and footstep part of vanilla's AlarmedBehaviorGroup.UpdateAgentAlarmState, for enemies and corpses.
        private void LookAround(Agent guard, AlarmedBehaviorGroup alarmedBehaviorGroup, float dt)
        {
            Vec3 lookDirection = _prisonBreakGuardSight.LookDirection(guard);
            float difficulty = Campaign.Current.Models.DifficultyModel.GetStealthDifficultyMultiplier();
            HashSet<Agent> ignoredCorpses = IgnoredCorpsesOf(guard);
            bool seesEnemy = false;
            bool touchesEnemy = false;
            Agent? seenCorpse = null;

            foreach (Agent target in Mission.AllAgents)
            {
                if (!_prisonBreakGuardSight.IsWorthLookingAt(guard, target, ignoredCorpses))
                {
                    continue;
                }

                bool hasVisualOnCorpse = false;
                bool hasVisualOnEnemy = false;
                float visualFactor = alarmedBehaviorGroup.GetVisualFactor(lookDirection, target, _indoorLightingAreas,
                    ref hasVisualOnCorpse, ref hasVisualOnEnemy);
                float seen = hasVisualOnEnemy || hasVisualOnCorpse ? visualFactor : 0f;
                float heard = target.IsActive() ? _prisonBreakFootstepHearing.Loudness(guard, target) : 0f;

                if (seen + heard <= 0f)
                {
                    continue;
                }

                seesEnemy |= hasVisualOnEnemy;
                seenCorpse ??= hasVisualOnCorpse ? target : null;
                touchesEnemy |= hasVisualOnEnemy && target.Position.DistanceSquared(guard.Position) < TouchingDistanceSquared;
                alarmedBehaviorGroup.AddAlarmFactor(_prisonBreakGuardAlarm.Increase(seen, heard, dt, difficulty),
                    target.GetWorldPosition());

                // A guard already searching has seen this body: it stops counting it, as in vanilla.
                if (hasVisualOnCorpse && guard.IsPatrollingCautious())
                {
                    ignoredCorpses.Add(target);
                }
            }

            MoveOn(guard, new GuardGlance(seesEnemy, touchesEnemy, seenCorpse != null, guard.IsCautious(),
                alarmedBehaviorGroup.AlarmFactor));

            // A guard wary of a body goes over to it and searches around it, rather than stare at it.
            if (seenCorpse != null && (guard.IsCautious() || guard.IsPatrollingCautious()))
            {
                _prisonBreakCorpseSearchOrders.SendToBody(guard, seenCorpse);
            }
        }

        private void MoveOn(Agent guard, GuardGlance glance)
        {
            switch (_prisonBreakGuardAlarm.Next(glance))
            {
                case GuardAlarmStep.Alarmed:
                    guard.SetAlarmState(Agent.AIStateFlag.Alarmed);
                    break;
                case GuardAlarmStep.Searching:
                    guard.SetAlarmState(Agent.AIStateFlag.PatrollingCautious);
                    break;
            }
        }

        private HashSet<Agent> IgnoredCorpsesOf(Agent guard)
        {
            if (!_corpsesIgnoredByGuard.TryGetValue(guard, out HashSet<Agent> ignoredCorpses))
            {
                ignoredCorpses = new HashSet<Agent>();
                _corpsesIgnoredByGuard[guard] = ignoredCorpses;
            }

            return ignoredCorpses;
        }

        private static AlarmedBehaviorGroup? AlarmedBehaviorGroupOf(Agent agent) =>
            agent.GetComponent<CampaignAgentComponent>()?.AgentNavigator?.GetBehaviorGroup<AlarmedBehaviorGroup>();
    }
}

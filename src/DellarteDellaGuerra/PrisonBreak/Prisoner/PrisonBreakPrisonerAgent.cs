using System.Linq;
using DellarteDellaGuerra.Domain.Common.Logging.Port;
using SandBox;
using SandBox.Missions.AgentBehaviors;
using SandBox.Objects.Usables;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.PrisonBreak.Prisoner
{
    /// <summary>
    /// What the prison break does to the prisoner's agent: unarmed, in civilian clothes, they follow the player or
    /// wait crouched where they are (seated before being freed, where the scene gives them a seat), and fight beside
    /// the player (<see cref="PrisonBreakWeaponFetch"/> arms them).
    /// </summary>
    public sealed class PrisonBreakPrisonerAgent
    {
        private const string PrisonerSpawnTag = "sp_prison_break_prisoner";
        private const string PrisonerSeatTag = "sp_prison_break_prisoner_seat";
        private const string SoldierActionSetSuffix = "_warrior";

        private readonly ILogger _logger;

        public PrisonBreakPrisonerAgent(ILoggerFactory loggerFactory)
        {
            _logger = loggerFactory.CreateLogger<PrisonBreakPrisonerAgent>();
        }

        public void Prepare(Agent prisonerAgent, CharacterObject prisonerCharacter)
        {
            // The stealth mission mode makes ExpandedTemplate hand a hero their battle gear, though vanilla spawns the
            // prisoner in civilian clothes; a prisoner has no weapon. Copied, so the hero's civilian set keeps its own.
            Equipment civilianEquipment = prisonerCharacter.HeroObject.CivilianEquipment.Clone();
            for (EquipmentIndex slot = EquipmentIndex.WeaponItemBeginSlot; slot < EquipmentIndex.NumAllWeaponSlots; slot++)
            {
                civilianEquipment[slot] = EquipmentElement.Invalid;
            }

            prisonerAgent.UpdateSpawnEquipmentAndRefreshVisuals(civilianEquipment);
            for (EquipmentIndex slot = EquipmentIndex.WeaponItemBeginSlot; slot < EquipmentIndex.NumAllWeaponSlots; slot++)
            {
                if (!prisonerAgent.Equipment[slot].IsEmpty)
                {
                    prisonerAgent.RemoveEquippedWeapon(slot);
                }
            }

            prisonerAgent.Health = prisonerAgent.HealthLimit;
            prisonerAgent.Defensiveness = 2f;

            AgentNavigator agentNavigator = prisonerAgent.GetComponent<CampaignAgentComponent>().AgentNavigator;
            agentNavigator.RemoveBehaviorGroup<AlarmedBehaviorGroup>();
            agentNavigator.SpecialTargetTag = PrisonerSpawnTag;
            DailyBehaviorGroup dailyBehaviorGroup = agentNavigator.GetBehaviorGroup<DailyBehaviorGroup>();
            dailyBehaviorGroup.RemoveBehavior<WalkingBehavior>();
            dailyBehaviorGroup.AddBehavior<FollowAgentBehavior>();
            dailyBehaviorGroup.SetScriptedBehavior<FollowAgentBehavior>();
            if (prisonerAgent.HumanAIComponent == null)
            {
                prisonerAgent.AddComponent(new HumanAIComponent(prisonerAgent));
            }
        }

        /// <summary>
        /// Vanilla spawns the prisoner with the guards' action set, whose stance has the arms crossed; a freed
        /// prisoner moves like a soldier.
        /// </summary>
        public void UseSoldierAnimations(Agent prisonerAgent)
        {
            AnimationSystemData animationSystemData = prisonerAgent.Monster.FillAnimationSystemData(
                MBGlobals.GetActionSetWithSuffix(prisonerAgent.Monster, prisonerAgent.IsFemale, SoldierActionSetSuffix),
                prisonerAgent.Character.GetStepSize(), false);
            prisonerAgent.SetActionSet(ref animationSystemData);
        }

        /// <summary>
        /// Stops following or waiting and lets the agent's own combat AI take on the enemies around, as vanilla's
        /// alarmed behaviour does.
        /// </summary>
        public void JoinFight(Agent prisonerAgent)
        {
            prisonerAgent.GetComponent<CampaignAgentComponent>().AgentNavigator.GetBehaviorGroup<DailyBehaviorGroup>()
                .GetBehavior<FollowAgentBehavior>().SetTargetAgent(null);
            prisonerAgent.SetCrouchMode(false);
            prisonerAgent.DisableScriptedMovement();
            prisonerAgent.ClearTargetFrame();
            prisonerAgent.SetWatchState(Agent.WatchState.Alarmed);
        }

        /// <summary>
        /// Where the scene gives the prisoner a seat (the spawn point also tagged <c>sp_prison_break_prisoner_seat</c>,
        /// whose animation point sits), they wait sitting on it rather than crouched, until given an order.
        /// </summary>
        /// <remarks>
        /// The prisoner is spawned on the seat, so they use its point directly. Going through
        /// <c>AgentNavigator.SetTarget</c> crashes: the machine's detachment reads <c>agent.Team.Side</c>, and the
        /// prisoner has no team.
        /// </remarks>
        public void SitDown(Agent prisonerAgent)
        {
            UsablePlace? seat = prisonerAgent.Mission.Scene.FindEntityWithTag(PrisonerSeatTag)?.GetFirstScriptOfType<UsablePlace>();
            StandingPoint? seatPoint = seat?.StandingPoints.FirstOrDefault(point => !point.IsDeactivated && !point.HasUser);
            if (seatPoint == null)
            {
                _logger.Info("Prison break seat: none usable in the scene, the prisoner crouches");
                return;
            }

            prisonerAgent.SetCrouchMode(false);
            prisonerAgent.UseGameObject(seatPoint);
        }

        public void SetFollowing(Agent prisonerAgent, bool follow)
        {
            MBTextManager.SetTextVariable("IS_PRISONER_FOLLOWING", follow ? 1 : 0);
            AgentNavigator agentNavigator = prisonerAgent.GetComponent<CampaignAgentComponent>().AgentNavigator;
            FollowAgentBehavior followAgentBehavior = agentNavigator.GetBehaviorGroup<DailyBehaviorGroup>().GetBehavior<FollowAgentBehavior>();

            // A seated prisoner gets up first.
            if (prisonerAgent.CurrentlyUsedGameObject != null)
            {
                prisonerAgent.StopUsingGameObject();
            }

            if (follow)
            {
                prisonerAgent.SetCrouchMode(false);
                followAgentBehavior.SetTargetAgent(Agent.Main);
                prisonerAgent.SetAgentFlags(prisonerAgent.GetAgentFlags() & ~AgentFlag.CanGetAlarmed);
            }
            else
            {
                followAgentBehavior.SetTargetAgent(null);
                prisonerAgent.SetCrouchMode(true);
            }

            prisonerAgent.SetAlarmState(Agent.AIStateFlag.None);
            prisonerAgent.SetWatchState(Agent.WatchState.Patrolling);
        }
    }
}

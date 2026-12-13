using SandBox;
using SandBox.Missions.AgentBehaviors;
using SandBox.Missions.MissionLogics;
using SandBox.Objects;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.PrisonBreak.Guards
{
    /// <summary>
    /// Vanilla queues stealth guards for the prison break, and their patrol behaviour throws on a dungeon
    /// without patrol points. As each one spawns, before the game first ticks it, this turns it into a
    /// 1.2.12 guard: one that stands guard and fights without calming down. A guard spawned on a scene patrol
    /// area (a <c>DynamicPatrolAreaParent</c> whose point carries the spawn tag) keeps patrolling it instead.
    /// </summary>
    /// <remarks>
    /// Swapping the guards in <c>LocationCharactersAreReadyToSpawnEvent</c> does not work: that event
    /// runs its newest listener first, so vanilla adds its guards after any mission logic has run.
    /// </remarks>
    public sealed class PrisonBreakStandGuardConverter : MissionLogic
    {
        public override void OnBehaviorInitialize()
        {
            base.OnBehaviorInitialize();
            Game.Current.EventManager.RegisterEvent<LocationCharacterAgentSpawnedMissionEvent>(OnLocationCharacterAgentSpawned);
        }

        protected override void OnEndMission()
        {
            Game.Current.EventManager.UnregisterEvent<LocationCharacterAgentSpawnedMissionEvent>(OnLocationCharacterAgentSpawned);
        }

        private void OnLocationCharacterAgentSpawned(LocationCharacterAgentSpawnedMissionEvent spawnedEvent)
        {
            AgentNavigator? agentNavigator = spawnedEvent.Agent.GetComponent<CampaignAgentComponent>()?.AgentNavigator;
            DailyBehaviorGroup? dailyBehaviorGroup = agentNavigator?.GetBehaviorGroup<DailyBehaviorGroup>();

            if (agentNavigator == null || dailyBehaviorGroup?.GetBehavior<PatrolAgentBehavior>() == null)
            {
                return;
            }

            // A guard spawned on a point of a scene patrol area walks it, as vanilla's stealth guards do.
            WeakGameEntity patrolArea = spawnedEvent.SpawnedOnGameEntity.IsValid ? spawnedEvent.SpawnedOnGameEntity.Parent : default;
            if (patrolArea.IsValid && patrolArea.HasScriptOfType<DynamicPatrolAreaParent>())
            {
                dailyBehaviorGroup.GetBehavior<PatrolAgentBehavior>().SetDynamicPatrolArea(GameEntity.CreateFromWeakEntity(patrolArea));
            }
            else
            {
                dailyBehaviorGroup.RemoveBehavior<PatrolAgentBehavior>();
                dailyBehaviorGroup.AddBehavior<StandGuardBehavior>();
            }

            AlarmedBehaviorGroup alarmedBehaviorGroup = agentNavigator.GetBehaviorGroup<AlarmedBehaviorGroup>();
            alarmedBehaviorGroup.RemoveBehavior<CautiousBehavior>();
            alarmedBehaviorGroup.DisableCalmDown = true;
        }
    }
}

using System.Collections.Generic;
using System.Linq;
using DellarteDellaGuerra.Domain.PrisonBreak.Noise;
using DellarteDellaGuerra.PrisonBreak.Guards;
using SandBox;
using SandBox.Missions.AgentBehaviors;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.PrisonBreak.Noise
{
    /// <summary>
    /// Lets prison break guards hear a stone, or another missile, that the player or the prisoner throws, so the
    /// player can lure a guard away. <see cref="PrisonBreakGuardSenses"/> unsubscribes the guards from every noise
    /// to silence yells and combat clangs; this hands back only the thrown ones, with vanilla's range and strength
    /// (<see cref="ThrownNoise"/>), but only to the two nearest guards in earshot. A guard that hears one turns cautious
    /// and goes to look.
    /// </summary>
    public sealed class PrisonBreakThrownNoiseListener : MissionLogic
    {
        private readonly ThrownNoise _thrownNoise;

        public PrisonBreakThrownNoiseListener(ThrownNoise thrownNoise)
        {
            _thrownNoise = thrownNoise;
        }

        public override void OnBehaviorInitialize()
        {
            Mission.OnAddSoundAlarmFactorToAgents += OnNoise;
        }

        protected override void OnEndMission()
        {
            Mission.OnAddSoundAlarmFactorToAgents -= OnNoise;
        }

        private void OnNoise(Agent alarmCreatorAgent, in Vec3 soundPosition, float soundLevelSquareRoot)
        {
            Team? guardTeam = Mission.PlayerEnemyTeam;
            if (alarmCreatorAgent == null || guardTeam == null || !_thrownNoise.IsThrown(soundLevelSquareRoot))
            {
                return;
            }

            List<Agent> guards = guardTeam.ActiveAgents
                .Where(guard => guard.IsAIControlled && !guard.IsAlarmed() &&
                                guard.GetAgentFlags().HasAnyFlag(AgentFlag.CanGetAlarmed) && guard.IsEnemyOf(alarmCreatorAgent))
                .ToList();
            Vec3 noisePosition = soundPosition;
            List<float> distancesSquared = guards.Select(guard => noisePosition.DistanceSquared(Ears(guard))).ToList();

            // Only the nearest guards in earshot hear it, so one stone lures a pair, never the whole room.
            foreach (int index in _thrownNoise.Listeners(soundLevelSquareRoot, distancesSquared))
            {
                float alarmFactor = _thrownNoise.AlarmFactor(soundLevelSquareRoot, distancesSquared[index]);
                guards[index].GetComponent<CampaignAgentComponent>()?.AgentNavigator?.GetBehaviorGroup<AlarmedBehaviorGroup>()
                    ?.AddAlarmFactor(alarmFactor, new WorldPosition(Mission.Scene, soundPosition));
            }
        }

        private static Vec3 Ears(Agent guard) => guard.Position + new Vec3(0f, 0f, guard.GetEyeGlobalHeight());
    }
}
